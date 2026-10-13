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
    public class UserController : ControllerBase {
        private readonly IUserService _db;
        private readonly IMapper _mapper;

        public UserController(IUserService db, IMapper mapper) {
            _db = db;
            _mapper = mapper;
        }
        [HttpHead]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAll() {
            try {
                var result = await _db.GetAllAsync();
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<IEnumerable<UserDTO>>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving users.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetById(string username) {
            try {
                var result = await _db.GetByIdAsync(username);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<UserDTO>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while retrieving users.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpPost]
        public async Task<ActionResult<IEnumerable<UserDTO>>> CreateUser(UserDTO userDto) {
            try {
                if (userDto == null) {
                    return BadRequest("Valid user data is required.");
                }
                var tempUser = await _db.GetByIdAsync(userDto.Username);
                if (tempUser != null) {
                    return Conflict($"User '{userDto.Username}' already exists.");
                }
                var result = await _db.AddToTheDatabase(userDto);
                var mappedResult = _mapper.Map<UserDTO>(result);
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
                    title: "An error occured while creating the user.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        // DELETE: api/user/{username}
        [HttpDelete("{username}")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> DeleteUser(string username) {
            try {
                var userToDelete = await _db.GetByIdAsync(username);
                if (userToDelete == null) {
                    return NotFound();
                }
                await _db.Delete(username, null);
                return Ok();
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while deleting the user.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpPut("updatepassword")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> UpdateUserPassword([FromBody] UserDTOPassword itemToUpdate) {
            try {
                if (itemToUpdate == null) {
                    return BadRequest("Invalid user data.");
                }
                var result = await _db.GetByIdAsync(itemToUpdate.UserName);
                if (result == null) {
                    return NotFound();
                }
                var updateResult = await _db.UpdatePassword(itemToUpdate);
                if (updateResult) {
                    return Ok("Success");
                }
                return BadRequest("Invalid user data.");
            }
            catch (DbEntityValidationException ex) {
                StringBuilder errString = new StringBuilder();
                foreach (var validationErrors in ex.EntityValidationErrors) {
                    foreach (var validationError in validationErrors.ValidationErrors) {
                        errString.AppendLine($"Property: {validationError.PropertyName} Error: {validationError.ErrorMessage}");                    }
                }
                return BadRequest(errString.ToString());
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while updating user password",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> Search(string searchQuery) {
            try {
                var result = await _db.SearchUser(searchQuery);
                if (result == null) return NotFound();
                var mappedResult = _mapper.Map<IEnumerable<UserDTO>>(result);
                return Ok(mappedResult);
            }
            catch (Exception) {
                return Problem(
                    title: "An error occured while searching user.",
                    statusCode: StatusCodes.Status500InternalServerError
                    );
            }
        }
    }
}
