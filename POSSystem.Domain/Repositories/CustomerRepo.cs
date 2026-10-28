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
    public class CustomerRepo : BaseRepo<PosDbContext>, ICustomerRepo {
        private readonly IMapper _mapper;
        public CustomerRepo(PosDbContext ts, IMapper mapper) : base(ts) {
            _mapper = mapper;
        }

        public async Task<Tblcustomer> AddToTheDatabase(CustomerDTO entity) {
            var tbl = new Tblcustomer();
            var tblc = _ts.Tblcustomer.Where(c => c.CustomerName == entity.CustomerName && c.Status == BaseConstants.ACTIVE_STATUS);
            if (tblc != null) {
                throw new ArgumentException("Customer Name already exist!");
            }
            _mapper.Map(entity, tbl);
            _ts.Tblcustomer.Add(tbl);
            await _ts.SaveChangesAsync();
            return tbl;
        }

        public async Task Delete(long id, CancellationInfo cancelInfo = null) {
            var tbls = _ts.Tblsale.Where(c => c.CustomerCode == id && c.Status == BaseConstants.ACTIVE_STATUS).FirstOrDefaultAsync();
            if (tbls != null) {
                throw new ArgumentException("The customer is already being used in a transaction");
            }
            var tbl = await GetByIdAsync(id);
            _ts.Tblcustomer.Remove(tbl);
            await _ts.SaveChangesAsync();
        }

        public async Task<List<Tblcustomer>> GetAllAsync() {
            return await _ts.Tblcustomer.ToListAsync();
        }

        public async Task<Tblcustomer> GetByIdAsync(long id) {
            return await _ts.Tblcustomer.FirstOrDefaultAsync(c => c.CustomerCode == id);
        }

        public async Task<List<Tblcustomer>> Search(string searchQuery = "", bool bAll = false) {
            var query = _ts.Tblcustomer.AsQueryable();
            if (!string.IsNullOrEmpty(searchQuery)) {
                query = query.Where(c => c.CustomerName.Contains(searchQuery) || c.CustomerAddress.Contains(searchQuery));
            }
            if (!bAll) {
                query = query.Where(c => c.Status == BaseConstants.ACTIVE_STATUS);
            }
            return await query
                .OrderBy(c => c.CustomerName)
                .ToListAsync();
        }

        public async Task<Tblcustomer> UpdateTheDatabase(CustomerDTO entity) {
            var tbl = await GetByIdAsync(entity.CustomerCode);
            var tblc = await _ts.Tblcustomer.Where(c => c.CustomerName == entity.CustomerName && c.CustomerCode != entity.CustomerCode).FirstOrDefaultAsync();
            if (tblc != null) {
                throw new ArgumentException("The customer is already exist");
            }
            _mapper.Map(entity, tbl);
            await _ts.SaveChangesAsync();
            return tbl;
        }
    }
}
