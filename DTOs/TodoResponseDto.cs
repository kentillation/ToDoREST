namespace ToDoApi.DTOs
{
    public sealed record TodoResponseDto(
        int Id,
        string Name,
        bool IsComplete,
        bool HasSecret
    );
}
