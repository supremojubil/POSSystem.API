using BaseProject.Infrastructure;
using BaseProject.EFCore.Repository;
using POSSystem.Domain.Data;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POSSystem.Domain.MappingProfile;
using Microsoft.EntityFrameworkCore;

namespace POSSystem.Domain.Repositories {
    public class UserRepo : BaseRepo<PosDbContext>, IUserRepo {
        public UserRepo(PosDbContext ts) : base(ts) {

        }

        public async Task<Tbluser> AddToTheDatabase(UserDTO entity) {
            var tbl = new Tbluser();
            var con = MappingProfileAdd.GetConfig();
            con.CreateMapper().Map(entity, tbl);
            _ts.Tbluser.Add(tbl);
            await _ts.SaveChangesAsync();
            return tbl;
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            var tbl = await GetByIdAsync(id);
            if (tbl == null) {
                return;
            }
            _ts.Tbluser.Remove(tbl);
            await _ts.SaveChangesAsync();
        }

        public async Task<List<Tbluser>> GetAllAsync() {
            return await _ts.Tbluser.ToListAsync();
        }

        public async Task<Tbluser> GetByIdAsync(string id) {
            return await _ts.Tbluser.FirstOrDefaultAsync(c => c.Username == id);
        }

        public async Task<List<Tbluser>> SearchUser(string searchQuery) {
            var query = _ts.Tbluser.AsQueryable();

            if (!string.IsNullOrEmpty(searchQuery)) {
                query = query.Where(c => c.Username.Contains(searchQuery));
            }

            return await query.ToListAsync();
        }

        public async Task<bool> UpdatePassword(UserDTOPassword item) {
            var tbl = await GetByIdAsync(item.UserName);
            if (tbl == null) {
                return false;
            }
            var con = MappingProfileUpdate.GetConfig();
            con.CreateMapper().Map(item, tbl);
            await _ts.SaveChangesAsync();
            return true;
        }

        public async Task<Tbluser> UpdateTheDatabase(UserDTO entity) {
            throw new NotImplementedException();
        }
    }
}
