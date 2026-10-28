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
    public class CustomerService : ICustomerService {
        private readonly ICustomerRepo _repo;

        public CustomerService(ICustomerRepo repo) {
            _repo = repo;
        }

        public async Task<Tblcustomer> AddToTheDatabase(CustomerDTO entity) {
            return await _repo.AddToTheDatabase(entity);
        }

        public async Task Delete(long id, CancellationInfo cancelInfo = null) {
            await _repo.Delete(id, cancelInfo);
        }

        public async Task<List<Tblcustomer>> GetAllAsync() {
            return await _repo.GetAllAsync();
        }

        public async Task<Tblcustomer> GetByIdAsync(long id) {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<List<Tblcustomer>> Search(string searchQuery = "", bool bAll = false) {
            return await _repo.Search(searchQuery, bAll);
        }

        public async Task<Tblcustomer> UpdateTheDatabase(CustomerDTO entity) {
            return await _repo.UpdateTheDatabase(entity);
        }
    }
}
