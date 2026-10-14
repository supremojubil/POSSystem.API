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
    public class UnitOfMeasureController : ControllerBase {
        private readonly IUnitOfMeasureService _db;
        private readonly IMapper _mapper;

        public UnitOfMeasureController(IUnitOfMeasureService db, IMapper mapper) {
            _db = db;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UnitOfMeasureDTO>>> GetAll() {
            try {
                var result = await _db.GetAllAsync();
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<IEnumerable<UnitOfMeasureDTO>>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving unit.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet("unitofmeasure")]
        public async Task<ActionResult<IEnumerable<UnitOfMeasureDTO>>> GetById(string id) {
            try {
                var result = await _db.GetByIdAsync(id);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<UnitOfMeasureDTO>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving unit.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpPost]
        public async Task<ActionResult<IEnumerable<UnitOfMeasureDTO>>> CreateUnit(UnitOfMeasureDTO uom) {
            try {
                if (uom == null) {
                    return BadRequest("Valid data is required.");
                }
                var tempUser = await _db.GetByIdAsync(uom.UnitOfMeasure);
                if (tempUser != null) {
                    return Conflict($"Unit '{uom.UnitOfMeasure}' already exists.");
                }
                var result = await _db.AddToTheDatabase(uom);
                var mappedResult = _mapper.Map<UnitOfMeasureDTO>(result);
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
                    title: "An error occured while creating the unit.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        // DELETE: 
        [HttpDelete("{uniitofmeasure}")]
        public async Task<ActionResult<IEnumerable<UnitOfMeasureDTO>>> DeleteUOM(string id) {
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
                    title: "An error occured while deleting the unit.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        
    }
}
