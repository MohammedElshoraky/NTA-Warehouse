using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.ItemCategory
{
    public class ItemCategoryProfile : Profile
    {
        public ItemCategoryProfile()
        {
            CreateMap<warehouse.Domain.Entities.ItemCategory, ItemCategoryDto>()
                .ForMember(dest => dest.ItemsCount,
                    opt => opt.MapFrom(src => src.Items.Count));

            CreateMap<CreateItemCategoryRequest, warehouse.Domain.Entities.ItemCategory>();

            CreateMap<UpdateItemCategoryRequest, warehouse.Domain.Entities.ItemCategory>()
                .ForAllMembers(opts =>
                    opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }

}
