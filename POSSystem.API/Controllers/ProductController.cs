using AutoMapper;
using BaseProject.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using POSSystem.Domain.Models;
using POSSystem.Domain.Services;
using System.Data.Entity.Validation;
using System.Text;

namespace POSSystem.API.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase {
        private readonly IProductService _db;
        private readonly IMapper _mapper;

        public ProductController(IProductService db, IMapper mapper) {
            _db = db;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetAll() {
            try {
                var result = await _db.GetAllAsync();
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<IEnumerable<ProductDTO>>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving data.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet("productCode")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetById(long id) {
            try {
                var result = await _db.GetByIdAsync(id);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<ProductDTO>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving data.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpPost]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> CreateProduct(ProductDTO dto) {
            try {
                if (dto == null) {
                    return BadRequest("Valid data is required.");
                }
                var result = await _db.AddToTheDatabase(dto);
                var mappedResult = _mapper.Map<ProductDTO>(result);
                return Ok(mappedResult);
            }
            catch (DbEntityValidationException ex) {
                StringBuilder errString = new StringBuilder();
                foreach (var validationErrors in ex.EntityValidationErrors) {
                    foreach (var validationError in validationErrors.ValidationErrors) {
                        errString.AppendLine($"Property: {validationError.PropertyName} Error: {validationError.ErrorMessage}");
                    }
                }
                return BadRequest(errString.ToString());
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while creating the product.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        // DELETE: 
        [HttpDelete("{id}")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> DeleteProduct(long id, CancellationInfo cancelInfo = null) {
            try {
                var userToDelete = await _db.GetByIdAsync(id);
                if (userToDelete == null) {
                    return NotFound();
                }
                await _db.Delete(id, cancelInfo);
                return Ok();
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while deleting the product.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet("Search")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> SearchProduct([FromQuery] string searchQuery, bool bAll = false) {
            try {
                var result = await _db.SearchProduct(searchQuery, bAll);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<IEnumerable<ProductDTO>>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occurred while searching for products.",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDTO>> UpdateProduct(long id, ProductDTO dto) {
            try {
                if (dto == null) {
                    return BadRequest("Valid data is required.");
                }

                if (id != dto.ProductCode) {
                    return BadRequest("The product code in the URL does not match the product code in the request.");
                }

                var existingProduct = await _db.GetByIdAsync(id);

                if (existingProduct == null) {
                    return NotFound("Product not found.");
                }

                var result = await _db.UpdateTheDatabase(dto);

                var mappedResult = _mapper.Map<ProductDTO>(result);

                return Ok(mappedResult);
            }
            catch (ArgumentException ex) {
                return BadRequest(ex.Message);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occurred while updating the product.",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }
    }
}
