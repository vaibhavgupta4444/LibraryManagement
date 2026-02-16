using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models;
public class Book: Base
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Author { get; set; }  = string.Empty;

    public int TotalCopies { get; set; }

    public int AvailableCopies { get; set; }

}
