using System;
using System.ComponentModel.DataAnnotations;

namespace VillaApi.Models;

public class User
{
  [Key]
  public int Id { get; set; }

  [Required]
  [EmailAddress]
  public required string Email { get; set; }

  [Required]
  [MaxLength(100)]
  public required string Name { get; set; }

  [Required]
  public required string Password { get; set; }

  [Required]
  [MaxLength(50)]
  public required string Role { get; set; } = "Customer";

  public DateTime CreatedAt  {get; set;}= DateTime.UtcNow;
  public DateTime UpdatedAt {get; set;}= DateTime.UtcNow; 
}
