using BaseProject.EFCore.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using POSSystem.Domain.Data;
using POSSystem.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.UnitOfWork {
    public class ReceiveUnitOfWork : BaseRepo<PosDbContext>, IReceiveUnitOfWork {
        private IDbContextTransaction _transaction;
        public ReceiveUnitOfWork(PosDbContext ts, IReceiveRepo receiveRepo, IProductRepo productRepo, SupplierRepo supplierRepo, IWarehouseItemDetailRepo warehouseItemDetailRepo) : base(ts) {
            ReceiveRepo = receiveRepo;
            ProductRepo = productRepo;
            SupplierRepo = supplierRepo;
            WarehouseItemDetailRepo = warehouseItemDetailRepo;

        }

        public void BeginTransaction() {
            _transaction = _ts.Database.BeginTransaction(IsolationLevel.Serializable);
        }

        public void CommitTransaction() {
            _transaction.Commit();
            _transaction.Dispose();
        }

        public void Dispose() {
            _ts.Dispose();
            _transaction?.Dispose(); 
        }

        public DbContext GetContext() {
            return _ts;
        }

        public void RollbackTransaction() {
            _transaction.Rollback();
            _transaction.Dispose();
        }

        public async Task<int> SaveChangesAsync() {
            return await _ts.SaveChangesAsync();
        }

        public IReceiveRepo ReceiveRepo { get; }
        public IProductRepo ProductRepo { get; }
        public ISupplierRepo SupplierRepo { get; }
        public IWarehouseItemDetailRepo WarehouseItemDetailRepo { get; }
    }
}
