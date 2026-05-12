using AutoMapper;

namespace Warehouse.Application.Contracts.Unit
{
    public class UnitProfile : Profile
    {
        public UnitProfile()
        {
            CreateMap<warehouse.Domain.Entities.Unit, UnitDto>()
                .ForMember(dest => dest.ItemsCount,
                    opt => opt.MapFrom(src => src.Items.Count));

            CreateMap<CreateUnitRequest, warehouse.Domain.Entities.Unit>();

            CreateMap<UpdateUnitRequest, warehouse.Domain.Entities.Unit>()
                .ForAllMembers(opts =>
                    opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
