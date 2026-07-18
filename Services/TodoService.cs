using Microsoft.EntityFrameworkCore;
using ToDoApi.DTOs;
using ToDoApi.Models;

namespace ToDoApi.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoResponseDto>> GetAllTodosAsync(int pageNumber, int pageSize);
        Task<IEnumerable<TodoResponseDto>> GetCompleteTodosAsync(int pageNumber, int pageSize);
        Task<TodoResponseDto?> GetTodoByIdAsync(int id);
        Task<TodoResponseDto> CreateTodoAsync(TodoCreateDto todo);
        Task<bool> UpdateTodoAsync(int id, TodoUpdateDto inputTodo);
        Task<bool> PatchTodoAsync(int id, TodoPatchDto inputTodo);
        Task<bool> DeleteTodoAsync(int id);
    }

    public class TodoService : ITodoService
    {
        private readonly TodoDb _db;
        public TodoService(TodoDb db)
        {
            _db = db;
        }

        public async Task<IEnumerable<TodoResponseDto>> GetAllTodosAsync(int pageNumber, int pageSize)
        {
            var todos = await ApplyPaging(_db.Todos.AsNoTracking().OrderBy(todo => todo.Id), pageNumber, pageSize)
                .ToArrayAsync();

            return todos.Select(ToResponseDto).ToArray();
        }

        public async Task<IEnumerable<TodoResponseDto>> GetCompleteTodosAsync(int pageNumber, int pageSize)
        {
            var todos = await ApplyPaging(
                    _db.Todos.AsNoTracking().Where(todo => todo.IsComplete).OrderBy(todo => todo.Id),
                    pageNumber,
                    pageSize)
                .ToArrayAsync();

            return todos.Select(ToResponseDto).ToArray();
        }

        public async Task<TodoResponseDto?> GetTodoByIdAsync(int id)
        {
            var todo = await _db.Todos.AsNoTracking().FirstOrDefaultAsync(todo => todo.Id == id);
            return todo is null ? null : ToResponseDto(todo);
        }

        public async Task<TodoResponseDto> CreateTodoAsync(TodoCreateDto inputTodo)
        {
            var todo = new TodoModel
            {
                Name = inputTodo.Name.Trim(),
                IsComplete = inputTodo.IsComplete,
                Secret = NormalizeSecret(inputTodo.Secret)
            };
            _db.Todos.Add(todo);
            await _db.SaveChangesAsync();

            return ToResponseDto(todo);

        }

        public async Task<bool> UpdateTodoAsync(int id, TodoUpdateDto inputTodo)
        {
            var todo = await _db.Todos.FindAsync(id);
            if (todo is null)
                return false;

            todo.Name = inputTodo.Name.Trim();
            todo.IsComplete = inputTodo.IsComplete;
            todo.Secret = NormalizeSecret(inputTodo.Secret);

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PatchTodoAsync(int id, TodoPatchDto inputTodo)
        {
            var todo = await _db.Todos.FindAsync(id);
            if (todo is null)
                return false;

            if (inputTodo.Name is not null)
                todo.Name = inputTodo.Name.Trim();

            if (inputTodo.IsComplete is not null)
                todo.IsComplete = inputTodo.IsComplete.Value;

            if (inputTodo.Name is not null)
                todo.Name = inputTodo.Name.Trim();

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTodoAsync(int id)
        {
            var todo = await _db.Todos.FindAsync(id);
            if (todo is null)
                return false;

            _db.Todos.Remove(todo);
            await _db.SaveChangesAsync();
            return true;
        }

        private static IQueryable<TodoModel> ApplyPaging(IQueryable<TodoModel> query, int pageNumber, int pageSize)
        {
            return query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }

        private static string? NormalizeSecret(string? secret)
        {
            return string.IsNullOrWhiteSpace(secret) ? null : secret.Trim();
        }

        private static TodoResponseDto ToResponseDto(TodoModel todo)
        {
            return new TodoResponseDto(todo.Id, todo.Name, todo.IsComplete, !string.IsNullOrWhiteSpace(todo.Secret));
        }
    }
}