using Microsoft.EntityFrameworkCore;
using ToDoApi.DTOs;
using ToDoApi.Models;

namespace ToDoApi.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoModel>> GetAllTodosAsync();
        Task<IEnumerable<TodoModel>> GetCompleteTodosAsync();
        Task<TodoModel?> GetTodoByIdAsync(int id);
        Task<TodoModel> CreateTodoAsync(TodoModel todo);
        Task<bool> UpdateTodoAsync(int id, TodoModel inputTodo);
        Task<bool> PatchTodoAsync(int id, TodoPatchDto inputTodo);
        Task<bool> DeleteTodoAsync(int id);
    }

    public class TodoService : ITodoService
    {
        private readonly TodoDb _db;
        private readonly ILogger<TodoService> _logger;

        public TodoService(TodoDb db, ILogger<TodoService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IEnumerable<TodoModel>> GetAllTodosAsync()
        {
            try
            {
                return await _db.Todos.ToArrayAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all todos");
                throw;
            }
        }

        public async Task<IEnumerable<TodoModel>> GetCompleteTodosAsync()
        {
            try
            {
                return await _db.Todos
                    .Where(t => t.IsComplete)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting complete todos");
                throw;
            }
        }

        public async Task<TodoModel?> GetTodoByIdAsync(int id)
        {
            try
            {
                return await _db.Todos.FindAsync(id);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting todo by id");
                throw;
            }
        }

        public async Task<TodoModel> CreateTodoAsync(TodoModel todo)
        {
            if (string.IsNullOrWhiteSpace(todo.Name))
                throw new ArgumentException("Name cannot be empty");

            try
            {
                _db.Todos.Add(todo);
                await _db.SaveChangesAsync();
                return todo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating todo");
                throw;
            }
        }

        public async Task<bool> UpdateTodoAsync(int id, TodoModel inputTodo)
        {
            var todo = await _db.Todos.FindAsync(id);
            if (todo is null)
                return false;

            if (string.IsNullOrWhiteSpace(inputTodo.Name))
                throw new ArgumentException("Name cannot be empty");

            try
            {
                todo.Name = inputTodo.Name;
                todo.IsComplete = inputTodo.IsComplete;

                await _db.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating todo");
                throw;
            }
        }

        public async Task<bool> PatchTodoAsync(int id, TodoPatchDto inputTodo)
        {
            var todo = await _db.Todos.FindAsync(id);
            if (todo is null)
                return false;

            if (string.IsNullOrWhiteSpace(inputTodo.Name))
                throw new ArgumentException("Name cannot be empty");

            try
            {
                if (inputTodo.Name is not null)
                    todo.Name = inputTodo.Name;

            if (inputTodo.IsComplete is not null)
                todo.IsComplete = inputTodo.IsComplete.Value;

                await _db.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error patching todo");
                throw;
            }
        }

        public async Task<bool> DeleteTodoAsync(int id)
        {
            var todo = await _db.Todos.FindAsync(id);
            if (todo is null)
                return false;

            try
            {
                _db.Todos.Remove(todo);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting todo");
                throw;
            }
            return true;
        }
    }
}