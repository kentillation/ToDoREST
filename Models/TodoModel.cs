using System.ComponentModel.DataAnnotations;

namespace ToDoApi.Models
{
    public class TodoModel
    {
        public int Id { get; set; }
        [Required]
        [MinLength(1)]
        [RegularExpression(@".*\S.*", ErrorMessage = "Name is required.")]
        public required string Name { get; set; }

        public bool IsComplete { get; set; }

        /// <summary>
        /// Optional private note associated with the todo. It is persisted and can be changed,
        /// but responses only expose whether a secret exists.
        /// </summary>
        public string? Secret { get; set; }
    }
}
