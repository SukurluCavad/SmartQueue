using Microsoft.AspNetCore.Mvc;
using SmartQueue.Application.DTOs;
using SmartQueue.Application.Interfaces;

namespace SmartQueue.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueueController : ControllerBase
{
    private readonly IQueueService _queueService;

    public QueueController(IQueueService queueService)
    {
        _queueService = queueService;
    }

    [HttpPost]
    public async Task<IActionResult> Enqueue([FromBody] EnqueueCustomerRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Müştəri adı daxil edilməlidir." });

        var created = await _queueService.EnqueueAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<IActionResult> GetWaitingQueue(CancellationToken cancellationToken)
    {
        var list = await _queueService.GetWaitingQueueAsync(cancellationToken);
        return Ok(list);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _queueService.GetCustomerStatusAndPositionAsync(id, cancellationToken);
        if (result is null)
            return NotFound(new { message = "Müştəri tapılmadı." });

        return Ok(result);
    }

    [HttpPost("next")]
    public async Task<IActionResult> CallNext(CancellationToken cancellationToken)
    {
        var next = await _queueService.CallNextAsync(cancellationToken);
        if (next is null)
            return NotFound(new { message = "Növbədə gözləyən müştəri yoxdur." });

        return Ok(next);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _queueService.RemoveAsync(id, cancellationToken);
        if (!deleted)
            return NotFound(new { message = "Müştəri tapılmadı." });

        return NoContent();
    }
}