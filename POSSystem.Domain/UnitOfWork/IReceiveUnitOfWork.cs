using POSSystem.Domain.Repositories;
using POSSystem.Domain.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.UnitOfWork {
    public interface IReceiveUnitOfWork : IUnitOfWork {
        IReceiveRepo ReceiveRepo { get; }
        IProductRepo ProductRepo { get; }
        ISupplierRepo SupplierRepo { get; }
        IWarehouseItemDetailRepo WarehouseItemDetailRepo { get; }
        ProductLedgerService ProductService { get; }
    }
}
