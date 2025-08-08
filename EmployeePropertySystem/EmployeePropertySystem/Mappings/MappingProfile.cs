using AutoMapper;
using EmployeePropertySystem.DTOs;
using EmployeePropertySystem.Models;

public class MappingProfile : Profile
{
        public MappingProfile()
        {
            // Mapping from Model to Display DTO
            CreateMap<Employee, EmployeeDTO>()
                .ForMember(dest => dest.Properties, opt => opt.MapFrom(src =>
                    src.PropertyValues.Select(pv => new EmployeePropertyValueDisplayDTO
                    {
                        PropertyId = pv.PropertyId,
                        PropertyName = pv.Property.Name,
                        Value = pv.Value
                    }).ToList()
                ));

            // Mapping from Create DTO to Model
            CreateMap<CreateEmployeeDTO, Employee>();
            CreateMap<EmployeePropertyValueDTO, EmployeePropertyValue>();
        }
    }

