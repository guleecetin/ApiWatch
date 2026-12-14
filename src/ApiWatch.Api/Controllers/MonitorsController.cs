using ApiWatch.Application.Monitors;
using ApiWatch.Application.Monitors.Dtos;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
namespace ApiWatch.Api.Controllers
{
    [ApiController]
    [Route("api/monitors")]
    public sealed class MonitorsController : ControllerBase
    {
        private readonly IMonitorService _monitorService;

        public MonitorsController(IMonitorService monitorService)
        {
            _monitorService = monitorService;
        }

        [HttpGet]
        [ProducesResponseType<IReadOnlyList<MonitorResponse>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<MonitorResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var monitors = await _monitorService.GetAllAsync(cancellationToken);
            return Ok(monitors);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType<MonitorResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MonitorResponse>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var monitor = await _monitorService.GetByIdAsync(id, cancellationToken);

            if (monitor is null)
            {
                return NotFound();
            }

            return Ok(monitor);
        }

        [HttpPost]
        [ProducesResponseType<MonitorResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MonitorResponse>> Create(
          CreateMonitorRequest request,
          [FromServices] IValidator<CreateMonitorRequest> validator,
          CancellationToken cancellationToken)
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var monitor = await _monitorService.CreateAsync(request, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = monitor.Id }, monitor);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType<MonitorResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MonitorResponse>> Update(
             Guid id,
             UpdateMonitorRequest request,
             [FromServices] IValidator<UpdateMonitorRequest> validator,
             CancellationToken cancellationToken)
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
            {
                return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
            }

            var monitor = await _monitorService.UpdateAsync(id, request, cancellationToken);

            if (monitor is null)
            {
                return NotFound();
            }

            return Ok(monitor);
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _monitorService.DeleteAsync(id, cancellationToken);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("{id:guid}/executions")]
        [ProducesResponseType<IReadOnlyList<MonitorExecutionResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IReadOnlyList<MonitorExecutionResponse>>> GetExecutions(
    Guid id,
    [FromQuery] int limit = 50,
    CancellationToken cancellationToken = default)
        {
            limit = Math.Clamp(limit, 1, 100);

            var executions = await _monitorService.GetExecutionsAsync(id, limit, cancellationToken);

            if (executions is null)
            {
                return NotFound();
            }

            return Ok(executions);
        }
    }
}