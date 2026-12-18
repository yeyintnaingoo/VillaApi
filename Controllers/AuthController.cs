using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VillaApi.Models.AuthDTO;
using VillaApi.Models.DTO;
using VillaApi.Models.DTO.UserDTO;
using VillaApi.Services;


namespace VillaApi.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;

        [HttpPost]
        [Route("register")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<RegisterReqDTO>>),StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDTO>>),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDTO>>),StatusCodes.Status409Conflict)]

        public async Task<ActionResult<ApiResponse<IEnumerable<UserDTO>>>> Register([FromBody] RegisterReqDTO registerReqDTO)
        {
            if(registerReqDTO == null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Invalid request data"));
            }
            if(await _authService.IEmailExistsAsync(registerReqDTO.Email))
            {
                return Conflict(ApiResponse<object>.Conflict($"Email {registerReqDTO.Email} already exists."));
            }
            var user = await _authService.RegisterAsync(registerReqDTO);
            if(user == null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("User registration failed"));
            }
            var response = ApiResponse<UserDTO>.CreatedAt(user, "User registered successfully");
            return CreatedAtAction(nameof(Register), new { id = user.Id }, response);
        }

        [HttpPost]
        [Route("login")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<LoginReqDTO>>),StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDTO>>),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDTO>>),StatusCodes.Status409Conflict)]

        public async Task<ActionResult<LoginResponseDTO>> Login([FromBody] LoginReqDTO loginReqDTO){
            if(loginReqDTO == null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("login data required"));
            }
            var loginResponse = await _authService.LoginAsync(loginReqDTO);
            if(loginResponse==null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Login failed"));
            }
            
            var response = ApiResponse<LoginResponseDTO>.Ok(loginResponse, "Login successfully");
            return Ok(response);
        }
    }
}
