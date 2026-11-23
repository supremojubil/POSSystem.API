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
    public class WarehouseItemService : IWarehouseItemService {
        private readonly IWarehouseItemDetailRepo _repo;

        public WarehouseItemService(IWarehouseItemDetailRepo repo) {
            _repo = repo;
        }

        public async Task<Tblwarehouseitemdetail> AddToTheDatabase(WarehouseItemDetailDTO entity) {
            throw new NotImplementedException();
        }

        public async Task Delete(long id, CancellationInfo cancelInfo = null) {
            throw new NotImplementedException();
        }

        public async Task<List<Tblwarehouseitemdetail>> GetAllAsync() {
            return await _repo.GetAllAsync();
        }

        public async Task<Tblwarehouseitemdetail> GetByIdAsync(long id) {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<List<Tblwarehouseitemdetail>> GetByProduct(long productCode) {
            return await _repo.GetByProduct(productCode);
        }

        public async Task<List<Tblwarehouseitemdetail>> GetByWarehouse(string warehouseCode) {
            return await _repo.GetByWarehouse(warehouseCode);
        }

        public async Task<Tblwarehouseitemdetail> GetWarehouseAndProduct(long productCode, string warehouseCode) {
            return await _repo.GetWarehouseAndProduct(productCode, warehouseCode);
        }

        public async Task<Tblwarehouseitemdetail> UpdateTheDatabase(WarehouseItemDetailDTO entity) {
            throw new NotImplementedException();
        }
    }
}
