using System;
using VillaApi.Models.AuthDTO;
using VillaApi.Models.DTO.UserDTO;

namespace VillaApi.Services;

public interface IAuthService
{

  Task<UserDTO?> RegisterAsync(RegisterReqDTO registerReqDTO);

  Task<LoginResponseDTO?> LoginAsync(LoginReqDTO loginReqDTO);

  Task<bool> IEmailExistsAsync(string email);
}
