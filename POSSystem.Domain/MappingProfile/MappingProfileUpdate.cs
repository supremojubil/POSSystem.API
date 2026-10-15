using AutoMapper;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.MappingProfile {
    public class MappingProfileUpdate : Profile {
        public MappingProfileUpdate() {
            CreateMap<Tbluser, UserDTOPassword>().ReverseMap();
            CreateMap<Tblproductcategory, ProductCategoryDTO>().ReverseMap();
        }
    }

}
