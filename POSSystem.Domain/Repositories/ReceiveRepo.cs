using AutoMapper;
using BaseProject.BaseClass;
using BaseProject.EFCore.DBHandler;
using BaseProject.EFCore.Repository;
using BaseProject.Infrastructure;
using Microsoft.EntityFrameworkCore;
using POSSystem.Domain.Data;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using POSSystem.Domain.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public class ReceiveRepo : BaseRepo<PosDbContext>, IReceiveRepo {
        private readonly IMapper _mapper;
        string transType = CompanyConstants.PurchaseType.Purchases.ToString();
        //
        public ReceiveRepo(PosDbContext ts, IMapper mapper) : base(ts) {
            _mapper = mapper;
        }

        private async Task<string> GetTransNo() {
            var count = await _ts.Tblreceive.CountAsync(c => c.TransType == transType) + 1;
            return $"PO-{count}";
        }

        public async Task<Tblreceive> AddToTheDatabase(ReceiveDTO entity) {
            entity.TransNo = await GetTransNo();
            var tbl = new Tblreceive();
            _mapper.Map(entity, tbl);
            tbl.DateReference = MySqlDbHandler8.GetServerDate(_ts);
            tbl.Status = BaseConstants.ACTIVE_STATUS;
            _ts.Tblreceive.Add(tbl);
            return tbl;
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            var tbl = await GetByIdAsync(id);

        }

        public async Task<List<Tblreceive>> GetAllAsync() {
            return await _ts.Tblreceive.Where(c => c.TransType == transType).ToListAsync();
        }

        public async Task<Tblreceive> GetByIdAsync(string id) {
            return await _ts.Tblreceive.FirstOrDefaultAsync(c => c.TransNo == id && c.TransType == transType);
        }

        public async Task<List<Tblreceive>> Search(string searchQuery = "", DateTime? dateFrom = null, DateTime? dateTo = null, bool bAll = false) {
            var query = _ts.Tblreceive.Where(c => c.TransType == transType).AsQueryable();
            if (!string.IsNullOrEmpty(searchQuery)) {
                query = query.Where(c => c.TransNo.Contains(searchQuery) || c.SupplierName.Contains(searchQuery) || c.InvNo.Contains(searchQuery));
            }
            if (dateFrom != null && dateTo != null) {
                var from = dateFrom.Value.Date;
                var to = dateTo.Value.Date.AddDays(1);
                query = query.Where(c => c.DateReference < to && c.DateReference >= from);
            }
            if (!bAll) {
                query = query.Where(c => c.Status == BaseConstants.ACTIVE_STATUS);
            }
            return await query.ToListAsync();
        }

        public async Task<Tblreceive> UpdateTheDatabase(ReceiveDTO entity) {
            throw new NotImplementedException();
        }
    }
}
