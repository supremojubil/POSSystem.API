using BaseProject.Repository;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public interface ICustomerRepo : IRepositoryAsync<Tblcustomer, CustomerDTO, long> {
        Task<List<Tblcustomer>> Search(string searchQuery = "", bool bAll = false);
    }
}
