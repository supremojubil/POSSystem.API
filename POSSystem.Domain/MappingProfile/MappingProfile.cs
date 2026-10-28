using AutoMapper;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.MappingProfile {
    public class MappingProfile  : Profile {
        public MappingProfile() {
            CreateMap<Tbluser, UserDTO>().ReverseMap();
            CreateMap<Tblproductcategory, ProductCategoryDTO>().ReverseMap();
            CreateMap<Tblunitofmeasure, UnitOfMeasureDTO>().ReverseMap();
            CreateMap<Tblwarehouselist, WarehouseListDTO>().ReverseMap();
            CreateMap<Tblproductlist, ProductDTO>().ReverseMap();
            CreateMap<Tblwarehouseitemdetail, WarehouseItemDetailDTO>().ReverseMap();
            CreateMap<Tblcustomer, CustomerDTO>().ReverseMap();
            CreateMap<Tblsupplierlist, SupplierDTO>().ReverseMap();
        
        }
    }
}
