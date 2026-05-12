using AutoMapper;
using System;
using System.Linq;
using Warehouse.Application.Contracts.StockMovement;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Contracts.StockMovement
{
    public class StockMovementProfile : Profile
    {
        public StockMovementProfile()
        {
            // =========================
            // StockMovement -> DTO
            // =========================
            CreateMap<warehouse.Domain.Entities.StockMovement, StockMovementDto>()
                .ForMember(dest => dest.MovementTypeName,
                    opt => opt.MapFrom(src =>
                        src.MovementType != null
                            ? src.MovementType.Name
                            : "غير معروف"))

                .ForMember(dest => dest.MovementTypeDirection,
                    opt => opt.MapFrom(src =>
                        src.MovementType != null
                            ? src.MovementType.Direction
                            : (byte)0))

                .ForMember(dest => dest.FromWarehouseName,
                    opt => opt.MapFrom(src =>
                        src.FromWarehouse != null
                            ? src.FromWarehouse.Name
                            : null))

                .ForMember(dest => dest.ToWarehouseName,
                    opt => opt.MapFrom(src =>
                        src.ToWarehouse != null
                            ? src.ToWarehouse.Name
                            : null))

                // أهم سطر لحل مشكلة Lines الفاضية
                .ForMember(dest => dest.Lines,
                    opt => opt.MapFrom(src => src.StockMovementLines))

                .ForMember(dest => dest.TotalQuantity,
                    opt => opt.MapFrom(src =>
                        src.StockMovementLines != null
                            ? src.StockMovementLines.Sum(l => l.Quantity)
                            : 0))

                .ForMember(dest => dest.TotalCost,
                    opt => opt.MapFrom(src =>
                        src.StockMovementLines != null
                            ? src.StockMovementLines.Sum(l =>
                                l.Quantity * (l.UnitCost ?? 0))
                            : 0));

            // =========================
            // StockMovementLine -> DTO
            // =========================
            CreateMap<StockMovementLine, StockMovementLineDto>()
                .ForMember(dest => dest.ItemCode,
                    opt => opt.MapFrom(src =>
                        src.Item != null
                            ? src.Item.Code
                            : string.Empty))

                .ForMember(dest => dest.ItemName,
                    opt => opt.MapFrom(src =>
                        src.Item != null
                            ? src.Item.Name
                            : string.Empty))

                .ForMember(dest => dest.UnitName,
                    opt => opt.MapFrom(src =>
                        src.Unit != null
                            ? src.Unit.Name
                            : string.Empty))

                .ForMember(dest => dest.TotalCost,
                    opt => opt.MapFrom(src =>
                        src.Quantity * (src.UnitCost ?? 0)));

            // =========================
            // Create Request -> Entity
            // =========================
            CreateMap<CreateStockMovementRequest, warehouse.Domain.Entities.StockMovement>()
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.MapFrom(src =>
                        src.CreatedAt ?? DateTime.Now))

                .ForMember(dest => dest.StockMovementLines,
                    opt => opt.Ignore());

            // =========================
            // Update Request -> Entity
            // =========================
            CreateMap<UpdateStockMovementRequest, warehouse.Domain.Entities.StockMovement>()
                .ForAllMembers(opts =>
                    opts.Condition((src, dest, srcMember) =>
                        srcMember != null));

            // =========================
            // Line Request -> Entity
            // =========================
            CreateMap<StockMovementLineRequest, StockMovementLine>();

            // =========================
            // Details DTO
            // =========================
            CreateMap<warehouse.Domain.Entities.StockMovement, StockMovementDetailsDto>()
                .IncludeBase<warehouse.Domain.Entities.StockMovement, StockMovementDto>()
                .ForMember(dest => dest.IsPostable,
                    opt => opt.Ignore())
                .ForMember(dest => dest.IsUnpostable,
                    opt => opt.Ignore())
                .ForMember(dest => dest.LastModifiedAt,
                    opt => opt.Ignore())
                .ForMember(dest => dest.LineDetails,
                    opt => opt.Ignore());

            // =========================
            // Summary DTO
            // =========================
            CreateMap<warehouse.Domain.Entities.StockMovement, StockMovementSummaryDto>()
                .ForMember(dest => dest.MovementTypeName,
                    opt => opt.MapFrom(src =>
                        src.MovementType != null
                            ? src.MovementType.Name
                            : "غير معروف"))

                .ForMember(dest => dest.FromWarehouseName,
                    opt => opt.MapFrom(src =>
                        src.FromWarehouse != null
                            ? src.FromWarehouse.Name
                            : null))

                .ForMember(dest => dest.ToWarehouseName,
                    opt => opt.MapFrom(src =>
                        src.ToWarehouse != null
                            ? src.ToWarehouse.Name
                            : null))

                .ForMember(dest => dest.TotalLines,
                    opt => opt.MapFrom(src =>
                        src.StockMovementLines.Count))

                .ForMember(dest => dest.TotalQuantity,
                    opt => opt.MapFrom(src =>
                        src.StockMovementLines.Sum(l => l.Quantity)))

                .ForMember(dest => dest.TotalCost,
                    opt => opt.MapFrom(src =>
                        src.StockMovementLines.Sum(l =>
                            l.Quantity * (l.UnitCost ?? 0))))

                .ForMember(dest => dest.ItemsCount,
                    opt => opt.MapFrom(src =>
                        src.StockMovementLines
                            .Select(l => l.ItemId)
                            .Distinct()
                            .Count()));

            // =========================
            // Supporting Detail DTOs
            // =========================
            CreateMap<WarehouseEntity, WarehouseDetails>();

            CreateMap<warehouse.Domain.Entities.StockMovementType, MovementTypeDetails>()
                .ForMember(dest => dest.DirectionName,
                    opt => opt.MapFrom(src =>
                        GetDirectionName(src.Direction)));

            CreateMap<warehouse.Domain.Entities.Item, ItemDetails>();

            CreateMap<warehouse.Domain.Entities.Unit, UnitDetails>();

            // =========================
            // Recent Movements DTO
            // =========================
            CreateMap<warehouse.Domain.Entities.StockMovement, RecentMovementDto>()
                .ForMember(dest => dest.MovementTypeName,
                    opt => opt.MapFrom(src =>
                        src.MovementType != null
                            ? src.MovementType.Name
                            : "غير معروف"))

                .ForMember(dest => dest.FromWarehouseName,
                    opt => opt.MapFrom(src =>
                        src.FromWarehouse != null
                            ? src.FromWarehouse.Name
                            : null))

                .ForMember(dest => dest.ToWarehouseName,
                    opt => opt.MapFrom(src =>
                        src.ToWarehouse != null
                            ? src.ToWarehouse.Name
                            : null))

                .ForMember(dest => dest.LinesCount,
                    opt => opt.MapFrom(src =>
                        src.StockMovementLines.Count))

                .ForMember(dest => dest.TotalQuantity,
                    opt => opt.MapFrom(src =>
                        src.StockMovementLines.Sum(l => l.Quantity)))

                .ForMember(dest => dest.TimeAgo,
                    opt => opt.MapFrom(src =>
                        DateTime.Now - src.CreatedAt));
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