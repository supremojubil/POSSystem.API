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
    public class WarehouseListRepo : BaseRepo<PosDbContext>, IWarehouseListRepo {
        private readonly IMapper _mapper;
        public WarehouseListRepo(PosDbContext ts, IMapper mapper) : base(ts) {
            _mapper = mapper;
        }

        public async Task<Tblwarehouselist> AddToTheDatabase(WarehouseListDTO entity) {
            var tbl = new Tblwarehouselist();
            _mapper.Map(entity, tbl);
            _ts.Tblwarehouselist.Add(tbl);
            await _ts.SaveChangesAsync();
            return tbl;
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            var tbl = await GetByIdAsync(id);
            var tblwid = await _ts.Tblwarehouseitemdetail.Where(c => c.WarehouseCode == tbl.WarehouseCode).ToListAsync();
            if (tblwid.Count > 0) {
                throw new ArgumentException("Warehouse is already in used.", "Warning");
            }
            _ts.Tblwarehouselist.Remove(tbl);
            await _ts.SaveChangesAsync();
        }

        public async Task<List<Tblwarehouselist>> GetAllAsync() {
            return await _ts.Tblwarehouselist.ToListAsync();
        }

        public async Task<Tblwarehouselist> GetByIdAsync(string id) {
            return await _ts.Tblwarehouselist.FirstOrDefaultAsync(c => c.WarehouseCode == id);
        }

        public async Task<Tblwarehouselist> UpdateTheDatabase(WarehouseListDTO entity) {
            throw new NotImplementedException();
        }
    }
}
