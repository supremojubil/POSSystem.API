using BaseProject.Repository;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Services {
    public interface IProductService : IRepositoryAsync<Tblproductlist, ProductDTO, long> {
        Task<List<Tblproductlist>> SearchProduct(string searchQuery, bool bAll = false);
    }
}
