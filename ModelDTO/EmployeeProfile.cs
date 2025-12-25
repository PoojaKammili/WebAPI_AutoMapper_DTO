using AutoMapper;
using WebAPI_AutoMapper_DTO.Models;


namespace WebAPI_AutoMapper_DTO.ModelDTO
{
    public class EmployeeProfile:Profile
    {
        public EmployeeProfile()
        {
            CreateMap<Employee,EmployeeDTO>();
            CreateMap<EmployeeDTO,Employee>();
            // CreateMap<Employee,EmployeeDTO>().ReverseMap();
        }

    }
}
