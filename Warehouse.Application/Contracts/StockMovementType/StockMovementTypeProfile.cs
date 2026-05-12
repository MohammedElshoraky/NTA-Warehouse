using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovementType
{
    public class StockMovementTypeProfile : Profile
    {
        public StockMovementTypeProfile()
        {
            CreateMap<warehouse.Domain.Entities.StockMovementType, StockMovementTypeDto>()
                .ForMember(dest => dest.MovementsCount,
                    opt => opt.MapFrom(src => src.StockMovements.Count))
                .ForMember(dest => dest.DirectionName,
                    opt => opt.MapFrom(src => GetDirectionName(src.Direction)))
                .ReverseMap();

            CreateMap<CreateStockMovementTypeRequest, warehouse.Domain.Entities.StockMovementType>();

            CreateMap<UpdateStockMovementTypeRequest, warehouse.Domain.Entities.StockMovementType>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }

        private static string GetDirectionName(byte direction)
        {
            return direction switch
            {
                1 => "دخول",
                2 => "خروج",
                3 => "تحويل بين مخازن",
                4 => "تعديل",
                _ => "غير معروف"
            };
        }
    }
}
