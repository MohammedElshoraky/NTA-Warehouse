using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Contracts.PlaceType
{
    public class PlaceTypeProfile : Profile
    {
        public PlaceTypeProfile()
        {
            CreateMap<warehouse.Domain.Entities.PlaceType, PlaceTypeDto>()
                .ReverseMap();

            CreateMap<CreatePlaceTypeRequest,  warehouse.Domain.Entities.PlaceType >()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt ?? DateTime.Now))
                .ForMember(dest => dest.Activation, opt => opt.MapFrom(src => src.Activation))
                .ForMember(dest => dest.DeletedAt, opt => opt.Ignore());

            CreateMap<UpdatePlaceTypeRequest, warehouse.Domain.Entities.PlaceType>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt ?? DateTime.Now))
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
