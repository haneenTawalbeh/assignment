using System;

namespace TruckTrack.Core.DTOs
{
    public record NotificationDto(
        int Id,
        string Title,
        string Message,
        string? Link,
        bool IsRead,
        DateTime CreatedAt);
}