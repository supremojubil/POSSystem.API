using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using POSSystem.Domain.Models;
using POSSystem.Domain.Services;
using System.Data.Entity.Validation;
using System.Text;

namespace POSSystem.API.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class ProductCategoryController : ControllerBase {
        private readonly IProductCategoryService _db;
        private readonly IMapper _mapper;

        public ProductCategoryController(IProductCategoryService db, IMapper mapper) {
            _db = db;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductCategoryDTO>>> GetAll() {
            try {
                var result = await _db.GetAllAsync();
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<IEnumerable<ProductCategoryDTO>>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving category.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet("productCategory")]
        public async Task<ActionResult<IEnumerable<ProductCategoryDTO>>> GetById(string id) {
            try {
                var result = await _db.GetByIdAsync(id);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<ProductCategoryDTO>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving category.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpPost]
        public async Task<ActionResult<IEnumerable<ProductCategoryDTO>>> CreateCategory(ProductCategoryDTO categoryDTO) {
            try {
                if (categoryDTO == null) {
                    return BadRequest("Valid user data is required.");
                }
                var tempUser = await _db.GetByIdAsync(categoryDTO.ProductCategory);
                if (tempUser != null) {
                    return Conflict($"Category '{categoryDTO.ProductCategory}' already exists.");
                }
                var result = await _db.AddToTheDatabase(categoryDTO);
                var mappedResult = _mapper.Map<ProductCategoryDTO>(result);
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
                    title: "An error occured while creating the category.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        // DELETE: 
        [HttpDelete("{productCategory}")]
        public async Task<ActionResult<IEnumerable<ProductCategoryDTO>>> DeleteUser(string id) {
            try {
                var userToDelete = await _db.GetByIdAsync(id);
                if (userToDelete == null) {
                    return NotFound();
                }
                await _db.Delete(id, null);
                return Ok();
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while deleting the category.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
    }
}
