using System;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using VillaApi.Data;
using VillaApi.Models;
using VillaApi.Models.AuthDTO;
using VillaApi.Models.DTO.UserDTO;
using System.IdentityModel.Tokens.Jwt;

namespace VillaApi.Services;

public class AuthService : IAuthService
{
  private readonly ApplicationDbContext _db;
  private readonly IMapper _mapper;
  private readonly IConfiguration _configuration;

  public AuthService(ApplicationDbContext db, IMapper mapper, IConfiguration configuration)
  {
    _db = db;
    _mapper = mapper;
    _configuration = configuration;
  }

  private string GenerateJwtToke(User user)
  {
    var secret = _configuration["Jwt:Secret"];
    if (string.IsNullOrWhiteSpace(secret))
    {
      throw new InvalidOperationException("JWT secret is not configured.");
    }
    ;

    var key = Encoding.UTF8.GetBytes(secret);
    var tokenDescriptor = new SecurityTokenDescriptor
    {

      Subject = new ClaimsIdentity(new[]
      {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.Role, user.Role)
      }),
      Expires = DateTime.UtcNow.AddDays(7),
      SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)

    };
    var tokenHandler = new JwtSecurityTokenHandler();
    var token = tokenHandler.CreateToken(tokenDescriptor);
    return tokenHandler.WriteToken(token);
  }

  public Task<bool> IEmailExistsAsync(string email)
  {
    return _db.User.AnyAsync(u =>
        u.Email.ToLower() == email.ToLower());
  }
  public async Task<LoginResponseDTO?> LoginAsync(LoginReqDTO loginReqDTO)
  {
    try
    {
      var user = await _db.User.FirstOrDefaultAsync(u =>
        u.Email.ToLower() == loginReqDTO.Email.ToLower());
      if (user == null || user.Password != loginReqDTO.Password)
      {
        return null;
      }

      //token
      var token = GenerateJwtToke(user);

      return new LoginResponseDTO
      {
        UserDTO = _mapper.Map<UserDTO>(user),
        Token = token
      };

    }
    catch (Exception e)
    {
      throw new Exception($"Error occurred while logging in user: {e.Message}", e);
    }
  }

  public async Task<UserDTO?> RegisterAsync(RegisterReqDTO registerReqDTO)
  {
    try
    {
      if (await IEmailExistsAsync(registerReqDTO.Email))
      {
        throw new Exception($"Email {registerReqDTO.Email} already exists.");
      }

      User user = new()
      {
        Email = registerReqDTO.Email,
        Name = registerReqDTO.Name,
        Password = registerReqDTO.Password,
        Role = string.IsNullOrEmpty(registerReqDTO.Role) ? "Customer" : registerReqDTO.Role,
        CreatedAt = DateTime.UtcNow
      };
      await _db.User.AddAsync(user);
      await _db.SaveChangesAsync();

      return _mapper.Map<UserDTO>(user);
    }
    catch (Exception e)
    {
      throw new Exception($"Error occurred while registering user: {e.Message}", e);
    }
  }
}
