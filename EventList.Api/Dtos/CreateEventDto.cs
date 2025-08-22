namespace EventList.Api.Dtos
{
    public record CreateEventDto(
    string Title,
    string? Description,
    string? Location,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    int? Capacity
    );
}