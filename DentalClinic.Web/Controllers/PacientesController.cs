using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using X.PagedList.Extensions;
using DentalClinic.Domain.Interfaces;
using DentalClinic.Domain.Entities;
using DentalClinic.Web.DTOs;

namespace DentalClinic.Web.Controllers;

[Authorize]
public class PacientesController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public PacientesController(IUnitOfWork uow, IMapper mapper)
    {
        _uow    = uow;
        _mapper = mapper;
    }

    // ── INDEX (filtro + paginado) ──────────────────────────────────────────────

    public async Task<IActionResult> Index(string? buscar, string? sortOrder, int? page)
    {
        const int pageSize = 8;
        int pageNumber = page ?? 1;

        ViewData["FiltroActual"] = buscar;
        ViewData["SortOrder"] = sortOrder;
        ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";

        IQueryable<Paciente> query = _uow.Pacientes.Query()
            .Include(p => p.Citas);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var term = buscar.Trim().ToLower();
            query = query.Where(p =>
                p.Nombre.ToLower().Contains(term) ||
                p.Apellido.ToLower().Contains(term) ||
                (p.Email != null && p.Email.ToLower().Contains(term)) ||
                (p.Telefono != null && p.Telefono.Contains(term)));
        }

        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(p => p.Nombre).ThenByDescending(p => p.Apellido),
            "Date"      => query.OrderBy(p => p.FechaRegistro),
            "date_desc" => query.OrderByDescending(p => p.FechaRegistro),
            _           => query.OrderBy(p => p.Nombre).ThenBy(p => p.Apellido)
        };

        var pacientes = await query.ToListAsync();

        var dtos = _mapper.Map<List<PacienteListDto>>(pacientes);
        var pagedList = dtos.ToPagedList(pageNumber, pageSize);

        return View(pagedList);
    }

    // ── CREATE ─────────────────────────────────────────────────────────────────

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PacienteFormDto { FechaNacimiento = DateTime.Today.AddYears(-25) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PacienteFormDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var paciente = _mapper.Map<Paciente>(dto);
        paciente.FechaRegistro = DateTime.UtcNow;

        await _uow.Pacientes.AddAsync(paciente);
        await _uow.SaveChangesAsync();

        TempData["Mensaje"] = "Paciente registrado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    // ── EDIT ───────────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var paciente = await _uow.Pacientes.GetByIdAsync(id);
        if (paciente is null)
            return NotFound();

        var dto = _mapper.Map<PacienteFormDto>(paciente);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PacienteFormDto dto)
    {
        if (id != dto.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(dto);

        var paciente = await _uow.Pacientes.GetByIdAsync(id);
        if (paciente is null)
            return NotFound();

        // Map DTO fields onto the tracked entity
        _mapper.Map(dto, paciente);
        _uow.Pacientes.Update(paciente);
        await _uow.SaveChangesAsync();

        TempData["Mensaje"] = "Paciente actualizado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    // ── DELETE ─────────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var paciente = await _uow.Pacientes.GetByIdAsync(id);
        if (paciente is null)
            return NotFound();

        var dto = _mapper.Map<PacienteListDto>(paciente);
        return View(dto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var paciente = await _uow.Pacientes.GetByIdAsync(id);
        if (paciente is null)
            return NotFound();

        _uow.Pacientes.Remove(paciente);
        await _uow.SaveChangesAsync();

        TempData["Mensaje"] = "Paciente eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}
