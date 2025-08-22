namespace EventList.Api.Dtos
{
    public record UpdateEventDto(
    string? Title,
    string? Description,
    string? Location,
    DateTimeOffset? StartTime,
    DateTimeOffset? EndTime,
    int? Capacity
    );
}