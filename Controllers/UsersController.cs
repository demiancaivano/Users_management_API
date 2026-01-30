using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Models.Dtos;
using UserManagementAPI.Repositories;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _repo;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserRepository repo, ILogger<UsersController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        // GET: api/users?pageNumber=1&pageSize=50&search=alice
        [HttpGet]
        public ActionResult<IEnumerable<UserReadDto>> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 100, [FromQuery] string? search = null)
        {
            try
            {
                // cap page size to prevent abuse
                pageSize = Math.Clamp(pageSize, 1, 1000);

                var (items, total) = _repo.GetAll(pageNumber, pageSize, search);

                // add total count header for pagination clients
                Response.Headers["X-Total-Count"] = total.ToString();

                var dtos = items.Select(u => new UserReadDto { Id = u.Id, FirstName = u.FirstName, LastName = u.LastName, Email = u.Email });
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAll users");
                return StatusCode(500, "An unexpected error occurred while retrieving users.");
            }
        }

        // GET: api/users/{id}
        [HttpGet("{id:int}")]
        public ActionResult<UserReadDto> GetById(int id)
        {
            try
            {
                var user = _repo.GetById(id);
                if (user == null) return NotFound();
                var dto = new UserReadDto { Id = user.Id, FirstName = user.FirstName, LastName = user.LastName, Email = user.Email };
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by id {Id}", id);
                return StatusCode(500, "An unexpected error occurred while retrieving the user.");
            }
        }



        // POST: api/users
        [HttpPost]
        public ActionResult<UserReadDto> Create([FromBody] UserCreateDto createDto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);

                var user = new User { FirstName = createDto.FirstName, LastName = createDto.LastName, Email = createDto.Email };
                var created = _repo.Create(user);
                var dto = new UserReadDto { Id = created.Id, FirstName = created.FirstName, LastName = created.LastName, Email = created.Email };
                return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                return StatusCode(500, "An unexpected error occurred while creating the user.");
            }
        }

        // PUT: api/users/{id}
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] UserUpdateDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                if (id != updateDto.Id) return BadRequest("Id in URL and body do not match.");

                var existing = _repo.GetById(id);
                if (existing == null) return NotFound();

                var user = new User { Id = updateDto.Id, FirstName = updateDto.FirstName, LastName = updateDto.LastName, Email = updateDto.Email };
                var updated = _repo.Update(id, user);
                if (!updated) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {Id}", id);
                return StatusCode(500, "An unexpected error occurred while updating the user.");
            }
        }

        // DELETE: api/users/{id}
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var deleted = _repo.Delete(id);
                if (!deleted) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {Id}", id);
                return StatusCode(500, "An unexpected error occurred while deleting the user.");
            }
        }
    }
}