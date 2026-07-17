using Microsoft.EntityFrameworkCore;
using ToDoApi.DTOs;
using ToDoApi.Models;
using ToDoApi.Services;

namespace ToDoApi.Endpoints
{
    public static class ToDoEndpoints
    {
        public static RouteGroupBuilder MapTodoEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/todoitems");

            group.MapGet("/", GetAllTodos);
            group.MapGet("/complete", GetCompleteTodos);
            group.MapGet("/{id}", GetTodo);
            group.MapPost("/", CreateTodo);
            group.MapPut("/{id}", UpdateTodo);
            group.MapPatch("/{id}", PatchTodo);
            group.MapDelete("/{id}", DeleteTodo);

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

        private static async Task<IResult> CreateTodo(TodoModel todo, ITodoService todoService)
        {
            var createdTodo = await todoService.CreateTodoAsync(todo);
            return TypedResults.Created($"/todoitems/{createdTodo.Id}", createdTodo);
        }

        private static async Task<IResult> UpdateTodo(
            int id,
            TodoModel inputTodo,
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
    }
}