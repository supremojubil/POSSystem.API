using BaseProject.Infrastructure;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using POSSystem.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Services {
    public class ProductService : IProductService {
        private readonly IProductRepo _repo;

        public ProductService(IProductRepo repo) {
            _repo = repo;
        }

        public async Task<Tblproductlist> AddToTheDatabase(ProductDTO entity) {
            return await _repo.AddToTheDatabase(entity);
        }

        public async Task Delete(long id, CancellationInfo cancelInfo = null) {
            await _repo.Delete(id , cancelInfo);
        }

        public async Task<List<Tblproductlist>> GetAllAsync() {
            return await _repo.GetAllAsync();
        }

        public async Task<Tblproductlist> GetByIdAsync(long id) {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<List<Tblproductlist>> SearchProduct(string searchQuery, bool bAll = false) {
            return await _repo.SearchProduct(searchQuery, bAll);
        }

        public async Task<Tblproductlist> UpdateTheDatabase(ProductDTO entity) {
            return await _repo.UpdateTheDatabase(entity);
        }
    }
}
