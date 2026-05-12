using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Contracts.Warehouse
{
    public class WarehouseProfile : Profile
    {
        public WarehouseProfile()
        {
            CreateMap<WarehouseEntity, WarehouseDto>().ReverseMap();
            CreateMap<CreateWarehouseRequest, WarehouseEntity>();
            CreateMap<UpdateWarehouseRequest, WarehouseEntity>();
        }
    }
}
