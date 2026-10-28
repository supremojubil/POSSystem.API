using BaseProject.Repository;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public interface ISupplierRepo : IRepositoryAsync<Tblsupplierlist, SupplierDTO, long> {
        Task<List<Tblsupplierlist>> Search(string searchQuery = "", bool bAll = false);
    }
}
