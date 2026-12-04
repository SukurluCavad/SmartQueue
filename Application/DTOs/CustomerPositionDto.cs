using System;
using System.Collections.Generic;
using System.Text;

namespace SmartQueue.Application.DTOs;

public record CustomerPositionDto(
    Guid Id,
    string Name,
    string Status,
    int? Position,
    int PeopleAhead
);
