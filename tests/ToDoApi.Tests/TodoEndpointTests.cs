using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit; 
using ToDoApi.DTOs;

namespace ToDoApi.tests.ToDoApi.Tests;

public sealed class TodoEndpointTests
{

    [Fact]
    public async Task PatchTodo_UpdatesNameAndSecretFlag()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync("/todoitems/", new TodoCreateDto
        {
            Name = "Original",
            Secret = "private"
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<TodoResponseDto>();

        var patchResponse = await client.PatchAsJsonAsync($"/todoitems/{created!.Id}", new TodoPatchDto
        {
            Name = "Updated",
            Secret = "new secret"
        });

        Assert.Equal(HttpStatusCode.NoContent, patchResponse.StatusCode);

        var updated = await client.GetFromJsonAsync<TodoResponseDto>($"/todoitems/{created.Id}");
        Assert.Equal("Updated", updated!.Name);
        Assert.True(updated.HasSecret);
    }

    [Fact]
    public async Task CreateTodo_RejectsMissingName()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/todoitems/", new { IsComplete = false });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAllTodos_ReturnsOrderedPagedResults()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        for (var i = 1; i <= 3; i++)
        {
            var response = await client.PostAsJsonAsync("/todoitems/", new TodoCreateDto { Name = $"Todo {i}" });
            response.EnsureSuccessStatusCode();
        }

        var todos = await client.GetFromJsonAsync<TodoResponseDto[]>("/todoitems/?pageNumber=2&pageSize=1");

        Assert.Single(todos!);
        Assert.Equal("Todo 2", todos[0].Name);
    }

    private static WebApplicationFactory<Program> CreateFactory()
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureAppConfiguration((_, config) =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["TodoStorage:Provider"] = "InMemory",
                        ["TodoStorage:InMemoryDatabaseName"] = Guid.NewGuid().ToString()
                    });
                });
            });
    }
}