using AutoMapper;
using TSVNET.Dtos;
using TSVNET.Models;

namespace TSVNET.Configs
{
    public class ModelMappingProfile: Profile
    {

        public ModelMappingProfile()
        {
            CreateMap<UserRequestDto, User>().ReverseMap();
        }

    }
}
