using Microsoft.EntityFrameworkCore;
using ToDoApi.Models;

public class TodoDb : DbContext
{
    public TodoDb(DbContextOptions<TodoDb> options)
        : base(options) { }

    public DbSet<TodoModel> Todos => Set<TodoModel>();
}