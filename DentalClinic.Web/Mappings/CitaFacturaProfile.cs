using AutoMapper;
using DentalClinic.Domain.Entities;
using DentalClinic.Web.DTOs;

namespace DentalClinic.Web.Mappings;

public class CitaProfile : Profile
{
    public CitaProfile()
    {
        CreateMap<Cita, CitaListDto>()
            .ForMember(d => d.NombrePaciente,  opt => opt.MapFrom(s => $"{s.Paciente.Nombre} {s.Paciente.Apellido}"))
            .ForMember(d => d.NombreServicio,  opt => opt.MapFrom(s => s.Servicio.Nombre))
            .ForMember(d => d.DuracionMinutos, opt => opt.MapFrom(s => s.Servicio.DuracionMinutos))
            .ForMember(d => d.PrecioServicio,  opt => opt.MapFrom(s => s.Servicio.Precio));

        CreateMap<Cita, CitaFormDto>().ReverseMap();
    }
}

public class FacturaProfile : Profile
{
    public FacturaProfile()
    {
        CreateMap<Factura, FacturaListDto>()
            .ForMember(d => d.NombrePaciente, opt => opt.MapFrom(s => $"{s.Paciente.Nombre} {s.Paciente.Apellido}"))
            .ForMember(d => d.TotalPagos,     opt => opt.MapFrom(s => s.Pagos.Count))
            .ForMember(d => d.MontoPagado,    opt => opt.MapFrom(s => s.Pagos.Sum(p => p.Monto)));

        CreateMap<Factura, FacturaDetailDto>()
            .IncludeBase<Factura, FacturaListDto>()
            .ForMember(d => d.Citas, opt => opt.MapFrom(s => s.Citas))
            .ForMember(d => d.Pagos, opt => opt.MapFrom(s => s.Pagos));

        CreateMap<Pago, PagoListDto>();
    }
}
