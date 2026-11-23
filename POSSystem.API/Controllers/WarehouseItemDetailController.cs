using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using POSSystem.Domain.Models;
using POSSystem.Domain.Services;

namespace POSSystem.API.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseItemDetailController : ControllerBase {
        private readonly IWarehouseItemService _db;
        private readonly IMapper _mapper;

        public WarehouseItemDetailController(IWarehouseItemService db, IMapper mapper) {
            _db = db;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WarehouseItemDetailDTO>>> GetAll() {
            try {
                var result = await _db.GetAllAsync();
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<IEnumerable<WarehouseItemDetailDTO>>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving data.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<WarehouseItemDetailDTO>>> GetById(long id) {
            try {
                var result = await _db.GetByIdAsync(id);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<WarehouseItemDetailDTO>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving data.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet("GetByProduct")]
        public async Task<ActionResult<IEnumerable<WarehouseItemDetailDTO>>> GetByProduct(long productCode) {
            try {
                var result = await _db.GetByProduct(productCode);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<IEnumerable<WarehouseItemDetailDTO>>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving data.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet("GetByWarehouse")]
        public async Task<ActionResult<IEnumerable<WarehouseItemDetailDTO>>> GetByWarehouse(string warehouseCode) {
            try {
                var result = await _db.GetByWarehouse(warehouseCode);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<WarehouseItemDetailDTO>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving data.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet("GetWarehouseAndProduct")]
        public async Task<ActionResult<IEnumerable<WarehouseItemDetailDTO>>> GetWarehouseAndProduct(long productCode, string warehouseCode) {
            try {
                var result = await _db.GetWarehouseAndProduct(productCode, warehouseCode);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<WarehouseItemDetailDTO>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving data.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }

    }
}
