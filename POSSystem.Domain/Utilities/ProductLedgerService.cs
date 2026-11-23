using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using POSSystem.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Utilities {
    public class ProductLedgerService {
        public async Task AddItemLedger(ItemLedgerDTO itemToAdd, Tblproductlist productToProcess, IItemLedgerRepo itemLedgerRepo, IWarehouseItemDetailRepo warehouseItemRepo) {
            if (itemToAdd.QtyIn == itemToAdd.QtyOut) {
                throw new ArgumentException("Invalid Qty.\nPlease check you qty.");
            }
            var warehouseItem = await warehouseItemRepo.GetWarehouseAndProduct(Convert.ToInt32(itemToAdd.ProductCode), itemToAdd.WarehouseCode);
            warehouseItem.Qty += itemToAdd.QtyIn - itemToAdd.QtyOut;
            itemToAdd.BalanceQty = warehouseItem.Qty;
            await itemLedgerRepo.AddToTheDatabase(itemToAdd);

        }
    }
}
