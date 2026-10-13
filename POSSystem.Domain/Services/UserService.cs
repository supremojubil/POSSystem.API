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
    public class UserService : IUserService {
        private readonly IUserRepo _repo;

        public UserService(IUserRepo repo) {
            _repo = repo;
        }

        public async Task<Tbluser> AddToTheDatabase(UserDTO entity) {
            return await _repo.AddToTheDatabase(entity);
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            await _repo.Delete(id, cancelInfo);
        }

        public async Task<List<Tbluser>> GetAllAsync() {
            return await _repo.GetAllAsync();
        }

        public async Task<Tbluser> GetByIdAsync(string id) {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<List<Tbluser>> SearchUser(string searchQuery) {
            return await _repo.SearchUser(searchQuery);
        }

        public async Task<bool> UpdatePassword(UserDTOPassword item) {
            return await _repo.UpdatePassword(item);
        }

        public async Task<Tbluser> UpdateTheDatabase(UserDTO entity) {
            return await _repo.UpdateTheDatabase(entity);
        }
    }
}
