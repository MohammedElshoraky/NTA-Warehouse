using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.FloorNumber
{
    public class FloorNumberProfile : Profile
    {
        public FloorNumberProfile()
        {
            // استخدام الـ Full Name مع الـ namespace الكامل
            CreateMap<warehouse.Domain.Entities.FloorNumber, FloorNumberDto>()
                .ReverseMap();

            CreateMap<CreateFloorNumberRequest, warehouse.Domain.Entities.FloorNumber>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt ?? DateTime.Now))
                .ForMember(dest => dest.Activation, opt => opt.MapFrom(src => src.Activation))
                .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<UpdateFloorNumberRequest, warehouse.Domain.Entities.FloorNumber>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt ?? DateTime.Now))
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
