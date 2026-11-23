using BaseProject.Infrastructure;
using POSSystem.Domain.Entities;
using POSSystem.Domain.Models;
using POSSystem.Domain.UnitOfWork;
using POSSystem.Domain.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Services {
    public class ReceiveService : IReceiveService {
        private readonly IReceiveUnitOfWork _unitOfWork;

        public ReceiveService(IReceiveUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task<Tblreceive> AddToTheDatabase(ReceiveDTO entity) {
            try {
                _unitOfWork.BeginTransaction();
                var result = await _unitOfWork.ReceiveRepo.AddToTheDatabase(entity);
                //
                foreach (var item in entity.ItemList) {
                    var product = await _unitOfWork.ProductRepo.GetByIdAsync(Convert.ToInt32(item.ProductCode));
                    //
                    var itemLedger = new ItemLedgerDTO {
                        TransNo = result.TransNo,
                        DateReference = result.DateReference,
                        TransType = result.TransType,
                        WarehouseCode = result.WarehouseCode,
                        QtyIn = item.Qty,
                        QtyOut = 0,
                        BalanceQty = 0,
                        UnitCost = item.UnitCost,
                        AveCost = 0,
                    };
                    //if (item.UnitCost != 0) {
                    //    product.LastUnitCost = item.UnitCost;
                    //}
                    await _unitOfWork.Pro
                }

            }
            catch (Exception ex) {
                _unitOfWork.RollbackTransaction();
                throw;
            }
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            await _unitOfWork.ReceiveRepo.Delete(id, cancelInfo);
        }

        public async Task<List<Tblreceive>> GetAllAsync() {
            return await _unitOfWork.ReceiveRepo.GetAllAsync();
        }

        public async Task<Tblreceive> GetByIdAsync(string id) {
            return await _unitOfWork.ReceiveRepo.GetByIdAsync(id);
        }

        public async Task<List<Tblreceive>> Search(string searchQuery = "", DateTime? dateFrom = null, DateTime? dateTo = null, bool bAll = false) {
            return await _unitOfWork.ReceiveRepo.Search(searchQuery, dateFrom, dateTo, bAll);
        }

        public async Task<Tblreceive> UpdateTheDatabase(ReceiveDTO entity) {
            throw new NotImplementedException();
        }
    }
}
