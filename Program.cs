using Microsoft.EntityFrameworkCore;
using System.Reflection;
using ToDoApi.Configuration;
using ToDoApi.Endpoints;
using ToDoApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.Configure<TodoStorageOptions>(builder.Configuration.GetSection(TodoStorageOptions.SectionName));
builder.Services.AddDbContext<TodoDb>(options =>
{
    var storageOptions = builder.Configuration.GetSection(TodoStorageOptions.SectionName).Get<TodoStorageOptions>()
        ?? new TodoStorageOptions();

    if (storageOptions.Provider == TodoStorageProvider.SqlServer)
    {
        var connectionString = storageOptions.SqlServerConnectionString
            ?? builder.Configuration.GetConnectionString("TodoDb")
            ?? throw new InvalidOperationException("SQL Server storage requires TodoStorage:SqlServerConnectionString or ConnectionStrings:TodoDb.");

        options.UseSqlServer(connectionString);
        return;
    }

    options.UseInMemoryDatabase(storageOptions.InMemoryDatabaseName);
});

builder.Services.AddOpenApi();
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "ToDo API", Version = "v1" });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ToDo API V1");
        c.RoutePrefix = string.Empty;
    });
}
else
{
    app.UseExceptionHandler();
}

app.UseHttpsRedirection();
app.UseStatusCodePages();
app.MapTodoEndpoints();
app.Run();

public partial class Program;