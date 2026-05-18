using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;
using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Enums;
using DentalClinic.Domain.Interfaces;
using DentalClinic.Web.DTOs;

namespace DentalClinic.Web.Controllers;

[Authorize]
public class CitasController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly INotificationService _notifications;
    private readonly ILogger<CitasController> _logger;

    public CitasController(
        IUnitOfWork uow,
        IMapper mapper,
        INotificationService notifications,
        ILogger<CitasController> logger)
    {
        _uow           = uow;
        _mapper        = mapper;
        _notifications = notifications;
        _logger        = logger;
    }

    // ── INDEX ──────────────────────────────────────────────────────────────────

    public async Task<IActionResult> Index(string? buscar, string? estado, int? page)
    {
        ViewData["FiltroActual"] = buscar;
        ViewData["EstadoActual"] = estado;
        ViewBag.EstadosSelect = EstadoSelectList(estado);

        IQueryable<Cita> query = _uow.Citas.Query()
            .Include(c => c.Paciente)
            .Include(c => c.Servicio);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var term = buscar.Trim().ToLower();
            query = query.Where(c =>
                c.Paciente.Nombre.ToLower().Contains(term) ||
                c.Paciente.Apellido.ToLower().Contains(term) ||
                c.Servicio.Nombre.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(estado) && Enum.TryParse<EstadoCita>(estado, out var estadoEnum))
            query = query.Where(c => c.Estado == estadoEnum);

        var citas = await query.OrderByDescending(c => c.FechaHora).ToListAsync();
        var dtos  = _mapper.Map<List<CitaListDto>>(citas);
        var paged = dtos.ToPagedList(page ?? 1, 10);

        return View(paged);
    }

    // ── CREATE ─────────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateSelectListsAsync();
        return View(new CitaFormDto { FechaHora = DateTime.Today.AddHours(9) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CitaFormDto dto)
    {
        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync();
            return View(dto);
        }

        // ── Conflict check: no overlapping appointments for same patient ──
        var servicio = await _uow.Servicios.GetByIdAsync(dto.ServicioId);
        if (servicio is null) { ModelState.AddModelError("ServicioId", "Servicio no encontrado."); goto invalid; }

        var fin = dto.FechaHora.AddMinutes(servicio.DuracionMinutos);
        var citasPaciente = await _uow.Citas.Query()
            .Include(c => c.Servicio)
            .Where(c => c.PacienteId == dto.PacienteId && 
                        c.Estado != EstadoCita.Cancelada && 
                        c.Estado != EstadoCita.Completada && 
                        c.Id != dto.Id &&
                        c.FechaHora < fin)
            .ToListAsync();

        bool conflicto = citasPaciente.Any(c => 
            c.FechaHora.AddMinutes(c.Servicio.DuracionMinutos) > dto.FechaHora);

        if (conflicto)
        {
            ModelState.AddModelError("FechaHora",
                "El paciente ya tiene una cita programada que se cruza con este horario.");
            goto invalid;
        }

        var cita = _mapper.Map<Cita>(dto);
        cita.Estado = EstadoCita.Programada;
        await _uow.Citas.AddAsync(cita);
        await _uow.SaveChangesAsync();

        // Reload with nav props for notification
        await SendConfirmationSafeAsync(cita.Id);

        TempData["Mensaje"] = "Cita agendada exitosamente.";
        return RedirectToAction(nameof(Index));

        invalid:
        await PopulateSelectListsAsync();
        return View(dto);
    }

    // ── EDIT ───────────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var cita = await _uow.Citas.GetByIdAsync(id);
        if (cita is null) return NotFound();

        await PopulateSelectListsAsync();
        return View(_mapper.Map<CitaFormDto>(cita));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CitaFormDto dto)
    {
        if (id != dto.Id) return BadRequest();
        if (!ModelState.IsValid) { await PopulateSelectListsAsync(); return View(dto); }

        var servicio = await _uow.Servicios.GetByIdAsync(dto.ServicioId);
        if (servicio is null) { ModelState.AddModelError("ServicioId", "Servicio no encontrado."); goto invalid; }

        var fin = dto.FechaHora.AddMinutes(servicio.DuracionMinutos);
        var citasPaciente = await _uow.Citas.Query()
            .Include(c => c.Servicio)
            .Where(c => c.PacienteId == dto.PacienteId && 
                        c.Estado != EstadoCita.Cancelada && 
                        c.Estado != EstadoCita.Completada && 
                        c.Id != dto.Id &&
                        c.FechaHora < fin)
            .ToListAsync();

        bool conflicto = citasPaciente.Any(c => 
            c.FechaHora.AddMinutes(c.Servicio.DuracionMinutos) > dto.FechaHora);

        if (conflicto)
        {
            ModelState.AddModelError("FechaHora",
                "El paciente ya tiene una cita programada que se cruza con este horario.");
            goto invalid;
        }

        var cita = await _uow.Citas.GetByIdAsync(id);
        if (cita is null) return NotFound();

        _mapper.Map(dto, cita);
        _uow.Citas.Update(cita);
        await _uow.SaveChangesAsync();

        TempData["Mensaje"] = "Cita actualizada exitosamente.";
        return RedirectToAction(nameof(Index));

        invalid:
        await PopulateSelectListsAsync();
        return View(dto);
    }

    // ── CONFIRMAR ──────────────────────────────────────────────────────────────

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmar(int id)
    {
        var cita = await _uow.Citas.GetByIdAsync(id);
        if (cita is null) return NotFound();

        if (cita.Estado != EstadoCita.Programada)
        {
            TempData["Error"] = "Solo se pueden confirmar citas en estado Programada.";
            return RedirectToAction(nameof(Index));
        }

        cita.Estado = EstadoCita.Confirmada;
        _uow.Citas.Update(cita);
        await _uow.SaveChangesAsync();

        await SendConfirmationSafeAsync(id);

        TempData["Mensaje"] = "Cita confirmada y notificación enviada al paciente.";
        return RedirectToAction(nameof(Index));
    }

    // ── CANCELAR ───────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Cancelar(int id)
    {
        var cita = await _uow.Citas.GetByIdAsync(id);
        if (cita is null) return NotFound();
        return View(new CitaCancelDto { Id = id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(CitaCancelDto dto)
    {
        var cita = await _uow.Citas.GetByIdAsync(dto.Id);
        if (cita is null) return NotFound();

        if (cita.Estado == EstadoCita.Cancelada)
        {
            TempData["Error"] = "La cita ya está cancelada.";
            return RedirectToAction(nameof(Index));
        }

        cita.Estado = EstadoCita.Cancelada;
        _uow.Citas.Update(cita);
        await _uow.SaveChangesAsync();

        // Load navigation for email
        try
        {
            var full = await _uow.Citas.Query()
                .Include(c => c.Paciente)
                .Include(c => c.Servicio)
                .FirstOrDefaultAsync(c => c.Id == dto.Id);
            if (full is not null)
                await _notifications.SendAppointmentCancellationAsync(full, dto.Motivo);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo enviar email de cancelación para cita {Id}.", dto.Id);
        }

        TempData["Mensaje"] = "Cita cancelada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    // ── API: verificar disponibilidad (llamado desde JS) ──────────────────────

    [HttpGet]
    public async Task<IActionResult> VerificarDisponibilidad(int pacienteId, DateTime fechaHora, int servicioId, int? citaId = null)
    {
        var servicio = await _uow.Servicios.GetByIdAsync(servicioId);
        if (servicio is null) return Json(new { disponible = false, mensaje = "Servicio no encontrado." });

        var fin = fechaHora.AddMinutes(servicio.DuracionMinutos);
        var citasPaciente = await _uow.Citas.Query()
            .Include(c => c.Servicio)
            .Where(c => c.PacienteId == pacienteId && 
                        c.Estado != EstadoCita.Cancelada && 
                        c.Estado != EstadoCita.Completada && 
                        c.Id != citaId &&
                        c.FechaHora < fin)
            .ToListAsync();

        bool conflicto = citasPaciente.Any(c => 
            c.FechaHora.AddMinutes(c.Servicio.DuracionMinutos) > fechaHora);

        return Json(new
        {
            disponible = !conflicto,
            mensaje    = conflicto
                ? "El paciente ya tiene una cita en ese horario."
                : $"Horario disponible. Finaliza a las {fin:HH:mm}.",
            horaFin    = fin.ToString("HH:mm")
        });
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private async Task PopulateSelectListsAsync()
    {
        var pacientes = await _uow.Pacientes.Query()
            .Where(p => p.Activo)
            .OrderBy(p => p.Apellido)
            .Select(p => new { p.Id, Nombre = $"{p.Apellido}, {p.Nombre}" })
            .ToListAsync();

        var servicios = await _uow.Servicios.Query()
            .Where(s => s.Activo)
            .OrderBy(s => s.Nombre)
            .Select(s => new { s.Id, s.Nombre, s.Precio, s.DuracionMinutos })
            .ToListAsync();

        ViewBag.PacientesSelect = new SelectList(pacientes, "Id", "Nombre");
        ViewBag.ServiciosSelect = new SelectList(servicios, "Id", "Nombre");
        // Pass service data as JSON for JS duration/price lookup
        ViewBag.ServiciosJson   = System.Text.Json.JsonSerializer.Serialize(
            servicios.Select(s => new { s.Id, s.Nombre, s.Precio, s.DuracionMinutos }));
    }

    private static SelectList EstadoSelectList(string? selectedValue)
    {
        var items = new[]
        {
            new { Value = "", Text = "Todos los estados" }
        }.Concat(Enum.GetValues<EstadoCita>()
            .Select(e => new { Value = e.ToString(), Text = e.ToString() }));
        return new SelectList(items, "Value", "Text", selectedValue);
    }

    private async Task SendConfirmationSafeAsync(int citaId)
    {
        try
        {
            var full = await _uow.Citas.Query()
                .Include(c => c.Paciente)
                .Include(c => c.Servicio)
                .FirstOrDefaultAsync(c => c.Id == citaId);
            if (full is not null)
                await _notifications.SendAppointmentConfirmationAsync(full);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo enviar email de confirmación para cita {Id}.", citaId);
        }
    }
}
