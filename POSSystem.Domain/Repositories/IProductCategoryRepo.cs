using BaseProject.Repository;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public interface IProductCategoryRepo : IRepositoryAsync<Tblproductcategory, ProductCategoryDTO, string> {

    }
}
