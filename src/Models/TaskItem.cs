using System;
using System.ComponentModel.DataAnnotations;

namespace TaskMaster.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [Required]
        public int Priority { get; set; } = 2;

        [Required]
        public int Status { get; set; } = 0;

        [StringLength(50)]
        public string? Category { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsCompleted { get; set; } = false;
    }
}