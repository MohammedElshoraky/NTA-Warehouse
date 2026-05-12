using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Wing
{
    public class WingProfile : Profile
    {
        public WingProfile()
        {
            CreateMap<warehouse.Domain.Entities.Wing, WingDto>()
                .ReverseMap();

            CreateMap<CreateWingRequest, warehouse.Domain.Entities.Wing>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt ?? DateTime.Now))
                .ForMember(dest => dest.Activation, opt => opt.MapFrom(src => src.Activation))
                .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<UpdateWingRequest, warehouse.Domain.Entities.Wing>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt ?? DateTime.Now))
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
