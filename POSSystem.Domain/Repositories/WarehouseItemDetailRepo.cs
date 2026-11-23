using AutoMapper;
using BaseProject.EFCore.Repository;
using BaseProject.Infrastructure;
using Microsoft.EntityFrameworkCore;
using POSSystem.Domain.Data;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public class WarehouseItemDetailRepo : BaseRepo<PosDbContext>, IWarehouseItemDetailRepo {
        private readonly IMapper _mapper;
        public WarehouseItemDetailRepo(PosDbContext ts, IMapper mapper) : base(ts) {
            _mapper = mapper;
        }

        public async Task<Tblwarehouseitemdetail> AddToTheDatabase(WarehouseItemDetailDTO entity) {
            throw new NotImplementedException();
        }

        public async Task Delete(long id, CancellationInfo cancelInfo = null) {
            throw new NotImplementedException();
        }

        public async Task<List<Tblwarehouseitemdetail>> GetAllAsync() {
            return await _ts.Tblwarehouseitemdetail.ToListAsync();
        }

        public async Task<Tblwarehouseitemdetail> GetByIdAsync(long id) {
            return await _ts.Tblwarehouseitemdetail.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Tblwarehouseitemdetail>> GetByProduct(long productCode) {
            return await _ts.Tblwarehouseitemdetail.Where(c => c.ProductCode ==  productCode).ToListAsync();
        }

        public async Task<List<Tblwarehouseitemdetail>> GetByWarehouse(string warehouseCode) {
            return await _ts.Tblwarehouseitemdetail.Where(c => c.WarehouseCode == warehouseCode).ToListAsync();
        }

        public async Task<Tblwarehouseitemdetail> GetWarehouseAndProduct(long productCode, string warehouseCode) {
            return await _ts.Tblwarehouseitemdetail.FirstOrDefaultAsync(c => c.ProductCode == productCode && c.WarehouseCode == warehouseCode);
        }

        public async Task<Tblwarehouseitemdetail> UpdateTheDatabase(WarehouseItemDetailDTO entity) {
            throw new NotImplementedException();
        }
    }
}
