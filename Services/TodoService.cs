using Microsoft.EntityFrameworkCore;
using ToDoApi.DTOs;
using ToDoApi.Models;

namespace ToDoApi.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoResponseDto>> GetAllTodosAsync();
        Task<IEnumerable<TodoResponseDto>> GetCompleteTodosAsync();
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

        public async Task<IEnumerable<TodoResponseDto>> GetAllTodosAsync()
        {
            return await _db.Todos
                .Select(todo => new TodoResponseDto(todo.Id, todo.Name, todo.IsComplete))
                .ToArrayAsync();
        }

        public async Task<IEnumerable<TodoResponseDto>> GetCompleteTodosAsync()
        {
            return await _db.Todos
                .Where(todo => todo.IsComplete)
                .Select(todo => new TodoResponseDto(todo.Id, todo.Name, todo.IsComplete))
                .ToListAsync();
        }

        public async Task<TodoResponseDto?> GetTodoByIdAsync(int id)
        {
            var todo = await _db.Todos.FindAsync(id);

            return todo is null ? null : ToResponseDto(todo);
        }

        public async Task<TodoResponseDto> CreateTodoAsync(TodoCreateDto inputTodo)
        {
            var todo = new TodoModel
            {
                Name = inputTodo.Name,
                IsComplete = inputTodo.IsComplete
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

            todo.Name = inputTodo.Name;
            todo.IsComplete = inputTodo.IsComplete;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PatchTodoAsync(int id, TodoPatchDto inputTodo)
        {
            var todo = await _db.Todos.FindAsync(id);
            if (todo is null)
                return false;

            if (inputTodo.Name is not null)
                todo.Name = inputTodo.Name;

            if (inputTodo.IsComplete is not null)
                todo.IsComplete = inputTodo.IsComplete.Value;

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

        private static TodoResponseDto ToResponseDto(TodoModel todo)
        {
            return new TodoResponseDto(todo.Id, todo.Name, todo.IsComplete);
        }
    }
}
