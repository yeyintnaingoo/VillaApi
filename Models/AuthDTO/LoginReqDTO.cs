using System;
using System.ComponentModel.DataAnnotations;

namespace VillaApi.Models.AuthDTO;

public class LoginReqDTO
{
  [Required]
  [EmailAddress]
  public required string Email { get; set; }

  [Required]
  public required string Password { get; set; }
}
