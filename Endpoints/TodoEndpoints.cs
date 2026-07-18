using ToDoApi.DTOs;
using ToDoApi.Services;

namespace ToDoApi.Endpoints
{
    public static class ToDoEndpoints
    {
        private const int DefaultPageNumber = 1;
        private const int DefaultPageSize = 50;
        private const int MaxPageSize = 100;

        public static RouteGroupBuilder MapTodoEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/todoitems")
                .WithTags("Todos")
                .AddEndpointFilter<ValidationFilter>();

            group.MapGet("/", GetAllTodos)
                .WithName("GetAllTodos")
                .Produces<IEnumerable<TodoResponseDto>>(StatusCodes.Status200OK)
                .ProducesValidationProblem();

            group.MapGet("/complete", GetCompleteTodos)
                .WithName("GetCompleteTodos")
                .Produces<IEnumerable<TodoResponseDto>>(StatusCodes.Status200OK)
                .ProducesValidationProblem();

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

        private static async Task<IResult> GetAllTodos(int? pageNumber, int? pageSize, ITodoService todoService)
        {
            var paging = CreatePaging(pageNumber, pageSize);
            if (paging.ValidationProblem is not null)
                return paging.ValidationProblem;

            var todos = await todoService.GetAllTodosAsync(paging.PageNumber, paging.PageSize);
            return TypedResults.Ok(todos);
        }

        private static async Task<IResult> GetCompleteTodos(int? pageNumber, int? pageSize, ITodoService todoService)
        {
            var paging = CreatePaging(pageNumber, pageSize);
            if (paging.ValidationProblem is not null)
                return paging.ValidationProblem;

            var todos = await todoService.GetCompleteTodosAsync(paging.PageNumber, paging.PageSize);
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
            var createdTodo = await todoService.CreateTodoAsync(todo);
            return TypedResults.Created($"/todoitems/{createdTodo.Id}", createdTodo);
        }

        private static async Task<IResult> UpdateTodo(
            int id,
            TodoUpdateDto inputTodo,
            ITodoService todoService)
        {
            var result = await todoService.UpdateTodoAsync(id, inputTodo);
            return result ? TypedResults.NoContent() : TypedResults.NotFound();
        }

        private static async Task<IResult> PatchTodo(
            int id,
            TodoPatchDto inputTodo,
            ITodoService todoService)
        {
            var result = await todoService.PatchTodoAsync(id, inputTodo);
            return result ? TypedResults.NoContent() : TypedResults.NotFound();
        }

        private static async Task<IResult> DeleteTodo(int id, ITodoService todoService)
        {
            var result = await todoService.DeleteTodoAsync(id);
            return result ? TypedResults.NoContent() : TypedResults.NotFound();
        }

        private static PagingResult CreatePaging(int? pageNumber, int? pageSize)
        {
            var resolvedPageNumber = pageNumber ?? DefaultPageNumber;
            var resolvedPageSize = pageSize ?? DefaultPageSize;
            var errors = new Dictionary<string, string[]>();

            if (resolvedPageNumber < 1)
                errors[nameof(pageNumber)] = ["Page number must be greater than zero."];

            if (resolvedPageSize < 1 || resolvedPageSize > MaxPageSize)
                errors[nameof(pageSize)] = [$"Page size must be between 1 and {MaxPageSize}."];

            return errors.Count > 0
                ? new PagingResult(resolvedPageNumber, resolvedPageSize, TypedResults.ValidationProblem(errors))
                : new PagingResult(resolvedPageNumber, resolvedPageSize, null);
        }

        private sealed record PagingResult(int PageNumber, int PageSize, IResult? ValidationProblem);
    }
}