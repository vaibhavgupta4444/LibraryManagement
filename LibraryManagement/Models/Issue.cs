using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models;

public class Issue : Base
{
    [Required]
    public Guid BookId { get; set; }
    public Book Book { get; set; }

    [Required]
    public Guid StudentId { get; set; }
    public User Student { get; set; }

    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public bool IsReturned => ReturnDate != null;

    public bool IsOverdue =>
        ReturnDate == null && DateTime.Now > DueDate;
}
