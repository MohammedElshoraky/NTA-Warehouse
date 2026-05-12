using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Item
{
    public class ItemProfile : Profile
    {
        public ItemProfile()
        {
            CreateMap<warehouse.Domain.Entities.Item, ItemDto>()
                .ReverseMap();

            CreateMap<CreateItemRequest, warehouse.Domain.Entities.Item>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt ?? DateTime.Now));

            CreateMap<UpdateItemRequest, warehouse.Domain.Entities.Item>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
