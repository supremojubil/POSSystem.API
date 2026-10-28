using AutoMapper;
using BaseProject.BaseClass;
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
    public class SupplierRepo : BaseRepo<PosDbContext>, ISupplierRepo {
        private readonly IMapper _mapper;
        public SupplierRepo(PosDbContext ts, IMapper mapper) : base(ts) {
            _mapper = mapper;
        }

        public async Task<Tblsupplierlist> AddToTheDatabase(SupplierDTO entity) {
            var tbl = new Tblsupplierlist();
            var tbls = _ts.Tblsupplierlist.Where(c => c.SupplierName == entity.SupplierName && c.Status == BaseConstants.ACTIVE_STATUS);
            if (tbls != null) {
                throw new ArgumentException("Supplier name already exist!");
            }
            _mapper.Map(entity, tbl);
            _ts.Tblsupplierlist.Add(tbl);
            await _ts.SaveChangesAsync();
            return tbl;

        }

        public async Task Delete(long id, CancellationInfo cancelInfo = null) {
            var tbl = await GetByIdAsync(id);
            var tbls = _ts.Tblreceive.Where(c => c.SupplierCode ==  tbl.SupplierCode && c.Status == BaseConstants.ACTIVE_STATUS).FirstOrDefaultAsync();
            if (tbls != null) {
                throw new ArgumentException("The supplier is already being used in a transaction.");
            }
            _ts.Tblsupplierlist.Remove(tbl);
            await _ts.SaveChangesAsync();
        }

        public async Task<List<Tblsupplierlist>> GetAllAsync() {
            return await _ts.Tblsupplierlist.ToListAsync();
        }

        public async Task<Tblsupplierlist> GetByIdAsync(long id) {
            return await _ts.Tblsupplierlist.FirstOrDefaultAsync(c => c.SupplierCode == id);
        }

        public async Task<List<Tblsupplierlist>> Search(string searchQuery = "", bool bAll = false) {
            var query = _ts.Tblsupplierlist.AsQueryable();
            if (!string.IsNullOrEmpty(searchQuery)) {
                query = query.Where(c => c.SupplierName.Contains(searchQuery) || c.Address.Contains(searchQuery));
            }
            if (!bAll) {
                query = query.Where(c => c.Status == BaseConstants.ACTIVE_STATUS);
            }
            return await query.OrderBy(c => c.SupplierName).ToListAsync();
        }

        public async Task<Tblsupplierlist> UpdateTheDatabase(SupplierDTO entity) {
            var tbl = await GetByIdAsync(entity.SupplierCode);
            var tbls = await _ts.Tblsupplierlist.Where(c => c.SupplierName == entity.SupplierName && c.SupplierCode != entity.SupplierCode).FirstOrDefaultAsync();
            if (tbls != null) {
                throw new ArgumentException("Supplier name already exist.");
            }
            _mapper.Map(entity, tbl);
            await _ts.SaveChangesAsync();
            return tbl;
        }
    }
}
