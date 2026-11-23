using BaseProject.Repository;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Services {
    public interface IReceiveService : IRepositoryAsync<Tblreceive, ReceiveDTO, string> {
        Task<List<Tblreceive>> Search(string searchQuery = "", DateTime? dateFrom = null, DateTime? dateTo = null, bool bAll = false);
    }
}
