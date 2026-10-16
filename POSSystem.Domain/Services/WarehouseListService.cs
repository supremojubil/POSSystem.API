using BaseProject.Infrastructure;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using POSSystem.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Services {
    public class WarehouseListService : IWarehouseListService {
        private readonly IWarehouseListRepo _repo;

        public WarehouseListService(IWarehouseListRepo repo) {
            _repo = repo;
        }

        public async Task<Tblwarehouselist> AddToTheDatabase(WarehouseListDTO entity) {
            return await _repo.AddToTheDatabase(entity);
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            await _repo.Delete(id, cancelInfo);
        }

        public async Task<List<Tblwarehouselist>> GetAllAsync() {
            return await _repo.GetAllAsync();
        }

        public async Task<Tblwarehouselist> GetByIdAsync(string id) {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Tblwarehouselist> UpdateTheDatabase(WarehouseListDTO entity) {
            throw new NotImplementedException();
        }
    }
}
