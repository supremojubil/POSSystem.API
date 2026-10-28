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
    public class CustomerController : ControllerBase {
        private readonly ICustomerService _db;
        private readonly IMapper _mapper;

        public CustomerController(ICustomerService db, IMapper mapper) {
            _db = db;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> GetAll() {
            try {
                var result = await _db.GetAllAsync();
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<IEnumerable<CustomerDTO>>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving data.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet("CustomerCode")]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> GetById(long id) {
            try {
                var result = await _db.GetByIdAsync(id);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<CustomerDTO>(result);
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
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> Create(CustomerDTO dto) {
            try {
                if (dto == null) {
                    return BadRequest("Valid data is required.");
                }
                var tempUser = await _db.GetByIdAsync(dto.CustomerCode);
                if (tempUser != null) {
                    return Conflict($"Customer '{dto.CustomerName}' already exists.");
                }
                var result = await _db.AddToTheDatabase(dto);
                var mappedResult = _mapper.Map<CustomerDTO>(result);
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
                    title: "An error occured while creating the data.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        // DELETE: 
        [HttpDelete("{id}")]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> Delete(long id, CancellationInfo cancelInfo = null) {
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
                    title: "An error occured while deleting the data.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet("Search")]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> Search([FromQuery] string searchQuery = "", bool bAll = false) {
            try {
                var result = await _db.Search(searchQuery, bAll);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<IEnumerable<CustomerDTO>>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occurred while searching data.",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }
    }
}
