using System;
using VillaApi.Models.DTO.UserDTO;

namespace VillaApi.Models.AuthDTO;

public class LoginResponseDTO
{
  public string? Token { get; set; }
  public UserDTO? UserDTO { get; set; }
}
