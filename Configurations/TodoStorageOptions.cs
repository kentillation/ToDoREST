namespace ToDoApi.Configuration
{
    public sealed class TodoStorageOptions
    {
        public const string SectionName = "TodoStorage";

        public TodoStorageProvider Provider { get; set; } = TodoStorageProvider.InMemory;

        public string InMemoryDatabaseName { get; set; } = "TodoList";

        public string? SqlServerConnectionString { get; set; }
    }

    public enum TodoStorageProvider
    {
        InMemory,
        SqlServer
    }
}