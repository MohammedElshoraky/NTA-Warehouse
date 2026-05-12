using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Building
{
    public class BuildingProfile : Profile
    {
        public BuildingProfile()
        {
            CreateMap<warehouse.Domain.Entities.Building, BuildingDto>()
                .ReverseMap();

            CreateMap<CreateBuildingRequest, warehouse.Domain.Entities.Building>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt ?? DateTime.Now))
                .ForMember(dest => dest.Activation, opt => opt.MapFrom(src => src.Activation))
                .ForMember(dest => dest.DeletedAt, opt => opt.Ignore());

            CreateMap<UpdateBuildingRequest, warehouse.Domain.Entities.Building>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt ?? DateTime.Now))
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
