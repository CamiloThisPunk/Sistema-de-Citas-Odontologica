using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DentalClinic.Domain.Interfaces;
using DentalClinic.Web.DTOs;
using AutoMapper;

namespace DentalClinic.Web.ViewComponents;

public class CalendarioCitasViewComponent : ViewComponent
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CalendarioCitasViewComponent(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        // Obtener citas de los próximos 7 días
        var hoy = DateTime.Today;
        var proximaSemana = hoy.AddDays(7);

        var citas = await _uow.Citas.Query()
            .Include(c => c.Paciente)
            .Include(c => c.Servicio)
            .Where(c => c.FechaHora.Date >= hoy && c.FechaHora.Date <= proximaSemana)
            .OrderBy(c => c.FechaHora)
            .ToListAsync();

        var dtos = _mapper.Map<List<CitaListDto>>(citas);

        return View(dtos);
    }
}
