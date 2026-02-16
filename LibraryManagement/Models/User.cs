using System.ComponentModel.DataAnnotations;
using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Models;

public class User : Base
{
    [Required] 
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public string Email { get; set; } = string.Empty;
    
    public Role Role { get; set; } = Role.Student;
    
    public ICollection<Issue> Issues { get; set; }
}