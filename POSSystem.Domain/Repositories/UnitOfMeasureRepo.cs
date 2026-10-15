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
    public class UnitOfMeasureRepo : BaseRepo<PosDbContext>, IUnitOfMeasureRepo {
        private readonly IMapper _mapper;
        public UnitOfMeasureRepo(PosDbContext ts, IMapper mapper) : base(ts) {
            _mapper = mapper;
        }

        public async Task<Tblunitofmeasure> AddToTheDatabase(UnitOfMeasureDTO entity) {
            var tbl = new Tblunitofmeasure();
            _mapper.Map(entity, tbl);
            _ts.Tblunitofmeasure.Add(tbl);
            await _ts.SaveChangesAsync();
            return tbl;
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            var tbl = await GetByIdAsync(id);
            var temp = _ts.Tblproductlist.Where(c => c.UnitOfMeasure == id && c.Status == BaseConstants.ACTIVE_STATUS).FirstOrDefaultAsync();
            if (temp != null) {
                throw new ArgumentException("Unit of measure is already used.");
            }
            _ts.Tblunitofmeasure.Remove(tbl);
            await _ts.SaveChangesAsync();
        }

        public async Task<List<Tblunitofmeasure>> GetAllAsync() {
            return await _ts.Tblunitofmeasure.ToListAsync();
        }

        public async Task<Tblunitofmeasure> GetByIdAsync(string id) {
            return await _ts.Tblunitofmeasure.FirstOrDefaultAsync(c => c.UnitOfMeasure == id);
        }

        public async Task<Tblunitofmeasure> UpdateTheDatabase(UnitOfMeasureDTO entity) {
            throw new NotImplementedException();
        }
    }
}
