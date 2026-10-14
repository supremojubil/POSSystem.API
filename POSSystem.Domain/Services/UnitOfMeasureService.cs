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
    public class UnitOfMeasureService : IUnitOfMeasureService {
        private readonly IUnitOfMeasureRepo _repo;

        public UnitOfMeasureService(IUnitOfMeasureRepo repo) {
            _repo = repo;
        }

        public async Task<Tblunitofmeasure> AddToTheDatabase(UnitOfMeasureDTO entity) {
            return await _repo.AddToTheDatabase(entity);
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            await _repo.Delete(id, cancelInfo);
        }

        public async Task<List<Tblunitofmeasure>> GetAllAsync() {
            return await _repo.GetAllAsync();
        }

        public async Task<Tblunitofmeasure> GetByIdAsync(string id) {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Tblunitofmeasure> UpdateTheDatabase(UnitOfMeasureDTO entity) {
            return await _repo.UpdateTheDatabase(entity);
        }
    }
}
