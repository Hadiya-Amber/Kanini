using System.ComponentModel.DataAnnotations;

namespace TaskTrack.Models
{
    public class TaskItem
    {
        public int TaskItemId { get; set; }

        [Required]
        public string Title { get; set; }   

        public string? Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Required]
        public string Status { get; set; }  // ToDo, InProgress, Done

        [Range(1, 3)]
        public int Priority { get; set; }   // 1 = High, 2 = Medium, 3 = Low
    }
}
