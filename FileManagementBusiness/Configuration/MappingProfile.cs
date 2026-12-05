using System.Collections.Generic;
using AutoMapper;
using FileManagementBusiness;
using FileManagementData;

namespace FileManagementBusiness;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Response, ResponseViewModel>().ReverseMap();
        CreateMap<User, UserViewModel>().ReverseMap();
        CreateMap<commonUserModel, UserViewModel>().ReverseMap();


    }
}