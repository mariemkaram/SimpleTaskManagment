using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleTaskManagment.BLL.DTOs.Task;
using SimpleTaskManagment.BLL.Services.Task;
using SimpleTaskManagment.BLL.Services.TaskService;

namespace SimpleTaskManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly CreateTaskService _createService;
        private readonly GetTaskByIdService _getByIdService;
        private readonly GetAllTasksService _getAllService;
        private readonly UpdateTaskStatusService _updateService;

        public TasksController(
            CreateTaskService createService,
            GetTaskByIdService getByIdService,
            GetAllTasksService getAllService,
            UpdateTaskStatusService updateService)
        {
            _createService = createService;
            _getByIdService = getByIdService;
            _getAllService = getAllService;
            _updateService = updateService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskRequest request)
        {
            var userId = Guid.Parse(User.FindFirst("id").Value);

            var result = await _createService.ExecuteAsync(request, userId);

            if (result.IsFailed)
                return BadRequest(result.Errors);

            return Ok(result.Value);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = Guid.Parse(User.FindFirst("id").Value);

            var result = await _getAllService.ExecuteAsync(userId);

            if (result.IsFailed)
                return BadRequest(result.Errors);

            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst("id").Value);

            var result = await _getByIdService.ExecuteAsync(id, userId);

            if (result.IsFailed)
                return NotFound(result.Errors);

            return Ok(result.Value);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, UpdateTaskStatusRequest request)
        {
            var userId = Guid.Parse(User.FindFirst("id").Value);

            var result = await _updateService.ExecuteAsync(id, request,userId);

            if (result.IsFailed)
                return BadRequest(result.Errors);

            return NoContent();
        }
    }
}
