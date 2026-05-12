using AutoMapper;
using Warehouse.Application.Contracts.User;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<warehouse.Domain.Entities.User, UserDto>()
            .ReverseMap();

        CreateMap<CreateUserRequest, warehouse.Domain.Entities.User>()
            .ForMember(dest => dest.CreatedAt,
                opt => opt.MapFrom(src => src.CreatedAt ?? DateTime.Now))
            .ForMember(dest => dest.Activation,
                opt => opt.MapFrom(src => src.Activation))
            .ForMember(dest => dest.Password, opt => opt.Ignore()) // مهم جدًا
            .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.LastLoginAt, opt => opt.Ignore());

        CreateMap<UpdateUserRequest, warehouse.Domain.Entities.User>()
            .ForMember(dest => dest.UpdatedAt,
                opt => opt.MapFrom(src => src.UpdatedAt ?? DateTime.Now))
            .ForAllMembers(opts =>
                opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}