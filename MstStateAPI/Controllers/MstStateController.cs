using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MstStateAPI.Models;
using MstStateAPI.Repository.Interface;

namespace MstStateAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MstStateController : ControllerBase
    {
        private readonly IMstStateRepository _mstStateRepository;
        private readonly ILogger<MstStateController> _logger;

        public MstStateController(IMstStateRepository mstStateRepository, ILogger<MstStateController> logger)
        {
            _mstStateRepository = mstStateRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MstState>>> GetAllStates()
        {
            try
            {
                var states = await _mstStateRepository.GetAllAsync();
                return Ok(states);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all states.");
                throw;
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MstState>> GetState(long id)
        {
            try
            {
                var state = await _mstStateRepository.GetByIdAsync(id);
                if (state == null)
                    return NotFound($"State with ID {id} not found.");

                return Ok(state);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving state with ID {id}.");
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateState(MstState state)
        {
            try
            {
                state.CreatedOn = DateTime.UtcNow;
                var result = await _mstStateRepository.AddAsync(state);
                return result > 0 ? StatusCode(201) : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding a new state.");
                throw;
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateState(long id, MstState state)
        {
            if(id != state.ID)  return BadRequest("ID in the URL and model must match.");

            try
            {
                state.ModifiedOn = DateTime.UtcNow;
                var result = await _mstStateRepository.UpdateAsync(state);
                return result > 0 ? NoContent() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating state with ID {id}.");
                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteState(long id)
        {
            try
            {
                var result = await _mstStateRepository.DeleteAsync(id);
                return result > 0 ? NoContent() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting state with ID {id}.");
                throw;
            }
        }
    
    }
}
