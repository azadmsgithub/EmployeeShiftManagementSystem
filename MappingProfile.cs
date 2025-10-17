public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Employee, EmployeeDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(e => $"{e.FirstName} {e.LastName}"));

        CreateMap<CreateEmployeeDto, Employee>();
        CreateMap<Shift, ShiftDto>();
        CreateMap<CreateShiftDto, Shift>();
    }
}
