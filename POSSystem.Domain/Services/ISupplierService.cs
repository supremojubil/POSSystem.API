using BaseProject.Repository;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Services {
    public interface ISupplierService : IRepositoryAsync<Tblsupplierlist, SupplierDTO, long> {
        Task<List<Tblsupplierlist>> Search(string searchQuery = "", bool bAll = false);
    }
}
