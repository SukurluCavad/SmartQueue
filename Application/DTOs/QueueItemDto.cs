using System;
using System.Collections.Generic;
using System.Text;

namespace SmartQueue.Application.DTOs;

public record QueueItemDto(
    Guid Id,
    string Name,
    DateTime CreatedAt,
    string Status
);
