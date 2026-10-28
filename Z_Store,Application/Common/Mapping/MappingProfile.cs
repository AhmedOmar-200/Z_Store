using AutoMapper;
using Z_Store.Core.Common.Entities;
using Z_Store_Application.Common.DTOs.BaseDTO;

namespace Z_Store_Application.Common.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<BaseEntity,BaseDTO>().ReverseMap();
        }
    }
}
