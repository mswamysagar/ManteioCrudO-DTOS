using AutoMapper;
using ManteioCrudOper.DTO.DepartmentDto;
using ManteioCrudOper.DTO.EmployeeDto;
using ManteioCrudOper.Models;

namespace ManteioCrudOper.Mappings
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            //Department
            CreateMap<DepartmentModel, DepartmentReadDto>();
            CreateMap<DepartmentCreateDto, DepartmentModel>()

            .ForMember(dest => dest.Created_At, opt => opt.Ignore());
            CreateMap<DepartmentUpdateDto, DepartmentModel>()
                .ForMember(dest => dest.DeptId, opt => opt.Ignore())
                .ForMember(dest => dest.Created_At, opt => opt.Ignore());


            //Employee

            CreateMap<EmployeeModel, EmployeeReadDtos>();
            CreateMap<EmployeeCreateDtos, EmployeeModel>();

            CreateMap<EmployeeUpdateDtos, EmployeeModel>()
                .ForMember(dest => dest.EmployeeId, opt => opt.Ignore());
                

        }
    }
}
