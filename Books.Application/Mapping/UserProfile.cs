using AutoMapper;
using Books.Application.DTOs;
using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserCreateDto, UserEntity>();
            CreateMap<UserEntity, UserViewDto>();
        }
    }
}
