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
    public class ProductCategtoryService : IProductCategoryService {
        private readonly IProductCategoryRepo _repo;
        public ProductCategtoryService(IProductCategoryRepo repo ) {
            _repo = repo;
        }

        public async Task<Tblproductcategory> AddToTheDatabase(ProductCategoryDTO entity) {
            return await _repo.AddToTheDatabase(entity);
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            await _repo.Delete(id, cancelInfo);
        }

        public async Task<List<Tblproductcategory>> GetAllAsync() {
            return await _repo.GetAllAsync();
        }

        public async Task<Tblproductcategory> GetByIdAsync(string id) {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Tblproductcategory> UpdateTheDatabase(ProductCategoryDTO entity) {
            return await _repo.UpdateTheDatabase(entity);
        }
    }
}
