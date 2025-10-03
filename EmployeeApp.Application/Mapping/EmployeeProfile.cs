using AutoMapper;
using EmployeeApp.Application.Dtos;
using EmployeeApp.Application.Dtos.Employees;
using EmployeeApp.Domain;

namespace EmployeeApp.Application.Mapping;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<CreateEmployeeDto, Employee>()
            .ForMember(dest => dest.Passport, opt => opt.MapFrom(src => new Passport
            {
                Type = src.Passport.Type,
                Number = src.Passport.Number
            }));
        
        CreateMap<UpdateEmployeeDto, Employee>()
            .ForMember(dest => dest.Passport, opt => opt.MapFrom((src, dest) => 
            {
                if (src.Passport != null)
                {
                    return new Passport 
                    { 
                        Type = src.Passport.Type, 
                        Number = src.Passport.Number 
                    };
                }
                return dest.Passport; 
            }))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        
        CreateMap<Employee, EmployeeResponseDto>();
        CreateMap<EmployeeResponseDto, Employee>();
        CreateMap<Department, DepartmentDto>();
        CreateMap<DepartmentDto, Department>();
        CreateMap<Passport, PassportDto>();
    }
}