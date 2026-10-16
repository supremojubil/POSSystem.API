using AutoMapper;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.MappingProfile {
    public class MappingProfileAdd : Profile {
        public MappingProfileAdd() {
            CreateMap<Tbluser, UserDTO>().ReverseMap();

            CreateMap<Tblproductcategory, ProductCategoryDTO>().ReverseMap();

            CreateMap<Tblunitofmeasure, UnitOfMeasureDTO>().ReverseMap();

            CreateMap<Tblwarehouselist, WarehouseListDTO>().ReverseMap();

            CreateMap<Tblproductlist, ProductDTO>()
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.DateUpdated, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.AveCost, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.DateUpdated, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.AveCost, opt => opt.Ignore());

            CreateMap<Tblwarehouseitemdetail, WarehouseItemDetailDTO>().ReverseMap();    
        }
    }
}
