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
public class FacturacionController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly INotificationService _notifications;
    private readonly ILogger<FacturacionController> _logger;

    public FacturacionController(
        IUnitOfWork uow,
        IMapper mapper,
        INotificationService notifications,
        ILogger<FacturacionController> logger)
    {
        _uow           = uow;
        _mapper        = mapper;
        _notifications = notifications;
        _logger        = logger;
    }

    // ── INDEX ──────────────────────────────────────────────────────────────────

    public async Task<IActionResult> Index(string? buscar, string? estado, string? sortOrder, int? page)
    {
        ViewData["FiltroActual"] = buscar;
        ViewData["EstadoActual"] = estado;
        ViewData["SortOrder"]    = sortOrder;
        ViewData["NumSortParm"]  = string.IsNullOrEmpty(sortOrder) ? "num_desc" : "";
        ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
        ViewBag.EstadosSelect    = EstadoSelectList(estado);

        IQueryable<Factura> query = _uow.Facturas.Query()
            .Include(f => f.Paciente)
            .Include(f => f.Pagos);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var term = buscar.Trim().ToLower();
            query = query.Where(f =>
                f.NumeroFactura.ToLower().Contains(term) ||
                f.Paciente.Nombre.ToLower().Contains(term) ||
                f.Paciente.Apellido.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(estado) && Enum.TryParse<EstadoFactura>(estado, out var e))
            query = query.Where(f => f.Estado == e);

        query = sortOrder switch
        {
            "num_desc"  => query.OrderByDescending(f => f.NumeroFactura),
            "Date"      => query.OrderBy(f => f.FechaEmision),
            "date_desc" => query.OrderByDescending(f => f.FechaEmision),
            _           => query.OrderBy(f => f.NumeroFactura)
        };

        var facturas = await query.ToListAsync();
        var dtos     = _mapper.Map<List<FacturaListDto>>(facturas);
        var paged    = dtos.ToPagedList(page ?? 1, 10);

        return View(paged);
    }

    // ── DETAIL ─────────────────────────────────────────────────────────────────

    public async Task<IActionResult> Detail(int id)
    {
        var factura = await _uow.Facturas.Query()
            .Include(f => f.Paciente)
            .Include(f => f.Citas).ThenInclude(c => c.Servicio)
            .Include(f => f.Pagos)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (factura is null) return NotFound();

        return View(_mapper.Map<FacturaDetailDto>(factura));
    }

    // ── CREATE ─────────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Create(int? pacienteId)
    {
        await PopulatePacientesAsync();

        var dto = new FacturaFormDto { PacienteId = pacienteId ?? 0 };

        if (pacienteId.HasValue)
            await PopulateCitasPendientesAsync(pacienteId.Value);

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FacturaFormDto dto)
    {
        if (!ModelState.IsValid)
        {
            await PopulatePacientesAsync();
            await PopulateCitasPendientesAsync(dto.PacienteId);
            return View(dto);
        }

        // Collect citas and calculate subtotal
        var citas = new List<Cita>();
        if (dto.CitaIds.Any())
        {
            citas = await _uow.Citas.Query()
                .Include(c => c.Servicio)
                .Where(c => dto.CitaIds.Contains(c.Id) && c.FacturaId == null)
                .ToListAsync();
        }

        decimal subtotal = citas.Sum(c => c.Servicio.Precio);
        decimal impuesto = subtotal * (dto.PorcentajeImpuesto / 100m);
        decimal total    = subtotal + impuesto;

        var numero = $"F-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(100, 999)}";

        var factura = new Factura
        {
            NumeroFactura      = numero,
            PacienteId         = dto.PacienteId,
            FechaEmision       = DateTime.UtcNow,
            Subtotal           = subtotal,
            PorcentajeImpuesto = dto.PorcentajeImpuesto,
            Total              = total,
            Estado             = EstadoFactura.Pendiente
        };

        await _uow.Facturas.AddAsync(factura);
        await _uow.SaveChangesAsync();

        // Link citas to invoice
        foreach (var cita in citas)
        {
            cita.FacturaId = factura.Id;
            _uow.Citas.Update(cita);
        }
        await _uow.SaveChangesAsync();

        // Send invoice email
        try
        {
            var full = await _uow.Facturas.Query()
                .Include(f => f.Paciente)
                .Include(f => f.Pagos)
                .FirstOrDefaultAsync(f => f.Id == factura.Id);
            if (full is not null)
                await _notifications.SendInvoiceAsync(full);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo enviar email de factura {Id}.", factura.Id);
        }

        TempData["Mensaje"] = $"Factura {numero} creada exitosamente.";
        return RedirectToAction(nameof(Detail), new { id = factura.Id });
    }

    // ── API: calcular total desde JS ───────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> CalcularTotal(int[] citaIds, decimal impuesto)
    {
        decimal subtotal = 0;
        if (citaIds.Any())
        {
            var idsList = citaIds.ToList();
            var citasSeleccionadas = await _uow.Citas.Query()
                .Include(c => c.Servicio)
                .Where(c => idsList.Contains(c.Id))
                .ToListAsync();
            subtotal = citasSeleccionadas.Sum(c => c.Servicio.Precio);
        }

        var impuestoAmt = subtotal * (impuesto / 100m);
        return Json(new
        {
            subtotal    = subtotal,
            impuesto    = impuestoAmt,
            total       = subtotal + impuestoAmt
        });
    }

    // ── PAGOS ──────────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> RegistrarPago(int facturaId)
    {
        var factura = await _uow.Facturas.Query()
            .Include(f => f.Pagos)
            .FirstOrDefaultAsync(f => f.Id == facturaId);

        if (factura is null) return NotFound();

        if (factura.Estado == EstadoFactura.Pagada)
        {
            TempData["Error"] = "Esta factura ya está completamente pagada.";
            return RedirectToAction(nameof(Detail), new { id = facturaId });
        }

        var saldo = factura.Total - factura.Pagos.Sum(p => p.Monto);

        return View(new PagoFormDto
        {
            FacturaId      = facturaId,
            NumeroFactura  = factura.NumeroFactura,
            SaldoPendiente = saldo,
            Monto          = saldo,
            MetodoPago     = MetodoPago.Efectivo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarPago(PagoFormDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var factura = await _uow.Facturas.Query()
            .Include(f => f.Paciente)
            .Include(f => f.Pagos)
            .FirstOrDefaultAsync(f => f.Id == dto.FacturaId);

        if (factura is null) return NotFound();

        var saldo = factura.Total - factura.Pagos.Sum(p => p.Monto);
        if (dto.Monto > saldo)
        {
            ModelState.AddModelError("Monto", $"El monto no puede superar el saldo pendiente de S/{saldo:N2}.");
            return View(dto);
        }

        var pago = new Pago
        {
            FacturaId    = dto.FacturaId,
            Monto        = dto.Monto,
            FechaPago    = DateTime.UtcNow,
            MetodoPago   = dto.MetodoPago,
            Referencia   = dto.Referencia,
            Observaciones = dto.Observaciones
        };

        await _uow.Pagos.AddAsync(pago);

        // Update invoice status
        var nuevoSaldo = saldo - dto.Monto;
        factura.Estado = nuevoSaldo <= 0
            ? EstadoFactura.Pagada
            : EstadoFactura.ParcialmentePagada;
        _uow.Facturas.Update(factura);

        await _uow.SaveChangesAsync();

        // Send receipt
        try
        {
            var fullPago = await _uow.Pagos.Query()
                .Include(p => p.Factura).ThenInclude(f => f.Paciente)
                .FirstOrDefaultAsync(p => p.Id == pago.Id);
            if (fullPago is not null)
                await _notifications.SendPaymentReceiptAsync(fullPago);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo enviar recibo de pago {Id}.", pago.Id);
        }

        TempData["Mensaje"] = $"Pago de S/{dto.Monto:N2} registrado exitosamente.";
        return RedirectToAction(nameof(Detail), new { id = dto.FacturaId });
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private async Task PopulatePacientesAsync()
    {
        var pacientes = await _uow.Pacientes.Query()
            .Where(p => p.Activo)
            .OrderBy(p => p.Apellido)
            .Select(p => new { p.Id, Nombre = $"{p.Apellido}, {p.Nombre}" })
            .ToListAsync();

        ViewBag.PacientesSelect = new SelectList(pacientes, "Id", "Nombre");
    }

    private async Task PopulateCitasPendientesAsync(int pacienteId)
    {
        var citas = await _uow.Citas.Query()
            .Include(c => c.Servicio)
            .Where(c => c.PacienteId == pacienteId &&
                        c.FacturaId  == null        &&
                        c.Estado     == EstadoCita.Completada)
            .OrderByDescending(c => c.FechaHora)
            .ToListAsync();

        ViewBag.CitasPendientes = _mapper.Map<List<CitaListDto>>(citas);
    }

    private static SelectList EstadoSelectList(string? selectedValue)
    {
        var items = new[] { new { Value = "", Text = "Todos los estados" } }
            .Concat(Enum.GetValues<EstadoFactura>()
                .Select(e => new { Value = e.ToString(), Text = e.ToString() }));
        return new SelectList(items, "Value", "Text", selectedValue);
    }
}
