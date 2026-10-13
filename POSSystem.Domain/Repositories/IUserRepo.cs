using BaseProject.Repository;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public interface IUserRepo : IRepositoryAsync<Tbluser, UserDTO, string> {
        Task<bool> UpdatePassword(UserDTOPassword item);
        Task<List<Tbluser>> SearchUser(string searchQuery);
    }
}
