using ToDoApi.DTOs;
using ToDoApi.Services;

namespace ToDoApi.Endpoints
{
    public static class ToDoEndpoints
    {
        public static RouteGroupBuilder MapTodoEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/todoitems")
                .WithTags("Todos");

            group.MapGet("/", GetAllTodos)
                .WithName("GetAllTodos")
                .Produces<IEnumerable<TodoResponseDto>>(StatusCodes.Status200OK);

            group.MapGet("/complete", GetCompleteTodos)
                .WithName("GetCompleteTodos")
                .Produces<IEnumerable<TodoResponseDto>>(StatusCodes.Status200OK);

            group.MapGet("/{id:int}", GetTodo)
                .WithName("GetTodo")
                .Produces<TodoResponseDto>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound);

            group.MapPost("/", CreateTodo)
                .WithName("CreateTodo")
                .Produces<TodoResponseDto>(StatusCodes.Status201Created)
                .ProducesValidationProblem();

            group.MapPut("/{id:int}", UpdateTodo)
                .WithName("UpdateTodo")
                .Produces(StatusCodes.Status204NoContent)
                .Produces(StatusCodes.Status404NotFound)
                .ProducesValidationProblem();

            group.MapPatch("/{id:int}", PatchTodo)
                .WithName("PatchTodo")
                .Produces(StatusCodes.Status204NoContent)
                .Produces(StatusCodes.Status404NotFound)
                .ProducesValidationProblem();

            group.MapDelete("/{id:int}", DeleteTodo)
                .WithName("DeleteTodo")
                .Produces(StatusCodes.Status204NoContent)
                .Produces(StatusCodes.Status404NotFound);

            return group;
        }

        private static async Task<IResult> GetAllTodos(ITodoService todoService)
        {
            var todos = await todoService.GetAllTodosAsync();
            return TypedResults.Ok(todos);
        }

        private static async Task<IResult> GetCompleteTodos(ITodoService todoService)
        {
            var todos = await todoService.GetCompleteTodosAsync();
            return TypedResults.Ok(todos);
        }

        private static async Task<IResult> GetTodo(int id, ITodoService todoService)
        {
            var todo = await todoService.GetTodoByIdAsync(id);
            return todo is not null
                ? TypedResults.Ok(todo)
                : TypedResults.NotFound();
        }

        private static async Task<IResult> CreateTodo(TodoCreateDto todo, ITodoService todoService)
        {
            if (!TryValidateName(todo.Name, out var validationProblem))
                return validationProblem;

            var createdTodo = await todoService.CreateTodoAsync(todo);
            return TypedResults.Created($"/todoitems/{createdTodo.Id}", createdTodo);
        }

        private static async Task<IResult> UpdateTodo(
            int id,
            TodoUpdateDto inputTodo,
            ITodoService todoService)
        {
            if (!TryValidateName(inputTodo.Name, out var validationProblem))
                return validationProblem;

            var result = await todoService.UpdateTodoAsync(id, inputTodo);
            return result ? TypedResults.NoContent() : TypedResults.NotFound();
        }

        private static async Task<IResult> PatchTodo(
            int id,
            TodoPatchDto inputTodo,
            ITodoService todoService)
        {
            if (inputTodo.Name is not null && !TryValidateName(inputTodo.Name, out var validationProblem))
                return validationProblem;

            var result = await todoService.PatchTodoAsync(id, inputTodo);
            return result ? TypedResults.NoContent() : TypedResults.NotFound();
        }

        private static async Task<IResult> DeleteTodo(int id, ITodoService todoService)
        {
            var result = await todoService.DeleteTodoAsync(id);
            return result ? TypedResults.NoContent() : TypedResults.NotFound();
        }

        private static bool TryValidateName(string? name, out IResult validationProblem)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                validationProblem = TypedResults.Empty;
                return true;
            }

            validationProblem = TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(TodoCreateDto.Name)] = ["Name is required."]
            });
            return false;
        }
    }
}
