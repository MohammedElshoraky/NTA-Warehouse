using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Place
{
    public class PlaceProfile : Profile
    {
        public PlaceProfile()
        {
            CreateMap<warehouse.Domain.Entities.Place, PlaceDto>()
                .ReverseMap();

            CreateMap<CreatePlaceRequest, warehouse.Domain.Entities.Place>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt ?? DateTime.Now))
                .ForMember(dest => dest.Activation, opt => opt.MapFrom(src => src.Activation))
                .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Building, opt => opt.Ignore())
                .ForMember(dest => dest.PlaceType, opt => opt.Ignore())
                .ForMember(dest => dest.FloorNumber, opt => opt.Ignore())
                .ForMember(dest => dest.Wing, opt => opt.Ignore());

            CreateMap<UpdatePlaceRequest, warehouse.Domain.Entities.Place>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt ?? DateTime.Now))
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
