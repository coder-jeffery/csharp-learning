using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BookStore.Models;

public class Feedback
{
    [BindNever]
    public int Id { get; set; }
    
    [Required(ErrorMessage = "You must enter a title")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 50 characters")]
    public string Name { get; set; }
    
    [Required(ErrorMessage = "You must enter a description")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 500 characters")]
    [DataType(DataType.EmailAddress, ErrorMessage = "Please enter a valid email address")]
    // [RegularExpression(@"?:[a-z0-9!#$%'*+/=?]", ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; }
    
    
    [Required(ErrorMessage = "You must enter a message")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Message must be between 3 and 500 characters")]
    public DateTime CreateDateUTC { get; set; }
    
    [Required(ErrorMessage = "You must enter a message")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Message must be between 3 and 500 characters")]
    public string Message { get; set; }
}