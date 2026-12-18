using System;
using System.ComponentModel.DataAnnotations;

namespace VillaApi.Models.AuthDTO;

public class RegisterReqDTO
{
  
  [Required]
  [EmailAddress]
  public required string Email { get; set; }

  [Required]
  [MaxLength(100)]
  public required string Name { get; set; }

  [Required]
  public required string Password { get; set; }

  
  [MaxLength(50)]
  public required string Role { get; set; } = "Customer";

}
