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
    public class ProductRepo : BaseRepo<PosDbContext>, IProductRepo {
        private readonly IMapper _mapper;
        public ProductRepo(PosDbContext ts, IMapper mapper) : base(ts) {
            _mapper = mapper;
        }

        public async Task<Tblproductlist> AddToTheDatabase(ProductDTO entity) {
            var temp = await _ts.Tblproductlist.Where(c => c.Description == entity.Description).FirstOrDefaultAsync();
            if (temp != null) {
                throw new ArgumentException("The item is already exist.");
            }
            var tbl = new Tblproductlist();
            _mapper.Map(entity, tbl);
            _ts.Tblproductlist.Add(tbl);
            await _ts.SaveChangesAsync();
            var tblw = await _ts.Tblwarehouselist.ToListAsync();
            foreach (var item in tblw) {
                Tblwarehouseitemdetail tblwid = new Tblwarehouseitemdetail {
                    WarehouseCode = item.WarehouseCode,
                    ProductCode = tbl.ProductCode,
                    Qty = 0,
                    AveCost = 0,
                    RetailPrice = tbl.RetailPrice,
                    UnitOfMeasure = tbl.UnitOfMeasure,
                    Description = tbl.Description,
                };
                _ts.Tblwarehouseitemdetail.Add(tblwid);
            }
            await _ts.SaveChangesAsync();
            return tbl;
        }

        public async Task Delete(long id, CancellationInfo cancelInfo = null) {
            var tbl = await GetByIdAsync(id);
            var tblsd = await _ts.Tblsaledetail.Where(c => c.ProductCode == tbl.ProductCode).FirstOrDefaultAsync();
            if (tblsd != null) {
                var tbls = await _ts.Tblsale.Where(c => c.TransNo == tblsd.TransNo && c.Status == BaseConstants.ACTIVE_STATUS).FirstOrDefaultAsync();
                throw new ArgumentException("Product is already in used.", "Warning");
            }
            var tblwid = await _ts.Tblwarehouseitemdetail.Where(c => c.ProductCode == tbl.ProductCode).ToListAsync();
            foreach (var item in tblwid) {
                if (item.Qty != 0) {
                    throw new ArgumentException("Cannot delete this product because it still has stock in a warehouse.", "Warning");
                }
            }
            // Remove warehouse records only when all quantities are zero.
            foreach (var tblwDelete in tblwid) {
                _ts.Tblwarehouseitemdetail.Remove(tblwDelete);
            }
            tbl.Status = BaseConstants.INACTIVE_STATUS;
            tbl.CancelRemarks = cancelInfo.Remarks;
            tbl.CancelledBy = cancelInfo.Username;
            tbl.DateCancelled = DateTime.Now;
            await _ts.SaveChangesAsync();
        }

        public async Task<List<Tblproductlist>> GetAllAsync() {
            return await _ts.Tblproductlist.ToListAsync();
        }

        public async Task<Tblproductlist> GetByIdAsync(long id) {
            return await _ts.Tblproductlist.FirstOrDefaultAsync(c => c.ProductCode == id);
        }

        public async Task<List<Tblproductlist>> SearchProduct(string searchQuery, bool bAll = false) {
            var query = _ts.Tblproductlist.AsQueryable();
            if (!string.IsNullOrEmpty(searchQuery)) {
                query = query.Where(c => c.Description.Contains(searchQuery) || c.ProductCategory.Contains(searchQuery) || c.UnitOfMeasure.Contains(searchQuery));
            }
            if (!bAll) {
                query = query.Where(c => c.Status == BaseConstants.ACTIVE_STATUS);
            }
            return await query.OrderBy(c => c.Description).ToListAsync();
        }

        public async Task<Tblproductlist> UpdateTheDatabase(ProductDTO entity) {
            var tbl = await GetByIdAsync(entity.ProductCode);
            var tblp = await _ts.Tblproductlist.Where(c => c.Description == entity.Description && c.ProductCode != entity.ProductCode).FirstOrDefaultAsync();
            if (tblp != null) {
                throw new ArgumentException("The product description is already exist");
            }
            _mapper.Map(entity, tbl);
            await _ts.SaveChangesAsync();
            var tblwid = _ts.Tblwarehouseitemdetail.Where(c => c.ProductCode == entity.ProductCode);
            foreach(var item in tblwid) {
                item.Description = entity.Description;
                item.RetailPrice = entity.RetailPrice;
                item.UnitOfMeasure = entity.UnitOfMeasure;
            }
            await _ts.SaveChangesAsync();
            return tbl;
        }
    }
}
