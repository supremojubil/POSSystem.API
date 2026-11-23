using BaseProject.Repository;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public interface IWarehouseItemDetailRepo : IRepositoryAsync<Tblwarehouseitemdetail, WarehouseItemDetailDTO, long> {
        Task<List<Tblwarehouseitemdetail>> GetByProduct(long productCode);
        Task<List<Tblwarehouseitemdetail>> GetByWarehouse(string warehouseCode);
        Task<Tblwarehouseitemdetail> GetWarehouseAndProduct(long productCode, string warehouseCode);
    }
}
