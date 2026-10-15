using AutoMapper;
using BaseProject.BaseClass;
using BaseProject.EFCore.Repository;
using BaseProject.Infrastructure;
using POSSystem.Domain.Data;
using POSSystem.Domain.Entities;
using POSSystem.Domain.MappingProfile;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public class ProductCategoryRepo : BaseRepo<PosDbContext>, IProductCategoryRepo {
        private readonly IMapper _mapper;
        public ProductCategoryRepo(PosDbContext ts, IMapper mapper) : base(ts) {
            _mapper = mapper;
        }

        public async Task<Tblproductcategory> AddToTheDatabase(ProductCategoryDTO entity) {
            var tbl = new Tblproductcategory();
            var temp = await GetByIdAsync(entity.ProductCategory);
            //if (temp != null) {
            //    throw new ArgumentException("Category already exist.");
            //}
            _mapper.Map(entity, tbl);
            _ts.Tblproductcategory.Add(tbl);
            await _ts.SaveChangesAsync();
            return tbl;
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            var tbl = await GetByIdAsync(id);
            var result = await _ts.Tblproductlist.Where(c => c.ProductCategory == id && c.Status == BaseConstants.ACTIVE_STATUS).FirstOrDefaultAsync();
            if (result != null) {
                throw new ArgumentException("The category is already used.");
            }
            _ts.Tblproductcategory.Remove(tbl);
            await _ts.SaveChangesAsync();
        }

        public async Task<List<Tblproductcategory>> GetAllAsync() {
            return await _ts.Tblproductcategory.ToListAsync();
        }

        public async Task<Tblproductcategory> GetByIdAsync(string id) {
            return await _ts.Tblproductcategory.FirstOrDefaultAsync(c => c.ProductCategory == id);
        }

        public async Task<Tblproductcategory> UpdateTheDatabase(ProductCategoryDTO entity) {
            throw new NotImplementedException();
        }
    }
}
