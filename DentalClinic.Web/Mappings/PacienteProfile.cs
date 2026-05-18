using AutoMapper;
using DentalClinic.Domain.Entities;
using DentalClinic.Web.DTOs;

namespace DentalClinic.Web.Mappings;

public class PacienteProfile : Profile
{
    public PacienteProfile()
    {
        // Entity → List DTO
        CreateMap<Paciente, PacienteListDto>()
            .ForMember(d => d.TotalCitas, opt => opt.MapFrom(s => s.Citas.Count));

        // Entity ↔ Form DTO (bidirectional)
        CreateMap<Paciente, PacienteFormDto>().ReverseMap();
    }
}
