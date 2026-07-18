using System.ComponentModel.DataAnnotations;
namespace ToDoApi.DTOs
{
    public class TodoPatchDto
    {
        [MinLength(1)]
        [RegularExpression(@".*\S.*", ErrorMessage = "Name is required.")]
        public string? Name { get; set; }

        public bool? IsComplete { get; set; }

        public string? Secret { get; set; }
    }
}
