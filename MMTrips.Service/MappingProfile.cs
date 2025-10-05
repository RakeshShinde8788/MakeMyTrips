using AutoMapper;
using MMTrips.Core;
using MMTrips.Model;

namespace MMTrips.Service
{
    public class MappingProfile : Profile
    {
      public MappingProfile()
        {
            CreateMap<AspNetUser, RegisterViewModel>().ReverseMap();
            CreateMap<AspNetUser, UserModel>().ReverseMap();
            CreateMap<RoleViewModel, AspNetRole>().ReverseMap();

        }

    }
}
