using LoginWebApp.Data;
using LoginWebApp.Dtos;
using LoginWebApp.GenericResponses;
using LoginWebApp.IServices;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoginWebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowCors")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody]UserDto userDto)
        {
            try
            {
                var result = await _authService.loginUser(userDto);
                if(result.Item1==0)
                {
                    return NotFound(ResponseResult<TokenDto>.Fail(result.Item2,result.Item2.Message));
                }
                if(result.Item1==1)
                {
                    return BadRequest(ResponseResult<TokenDto>.Fail(result.Item2, result.Item2.Message));
                }
                //if(result.Item1==2)
                //{
                //    return Ok(result.Item2);
                //}
                if(result.Item1==3)
                {
                    return BadRequest(ResponseResult<TokenDto>.Fail(result.Item2, result.Item2.Message));

                }
                return Ok(ResponseResult<TokenDto>.Sucess(result.Item2, result.Item2.Message));

            }
            catch(Exception)
            {
                throw;
            }
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] UserDto userDto)
        {
            try
            {
                var result = await _authService.RegisterUser(userDto);
                if (result.Item1 == 0)
                {
                    return Ok(ResponseResult<string>.Fail(null,result.Item2));
                }
                else
                {
                    return Ok(ResponseResult<string>.Sucess(null, result.Item2));
                }
            }
            catch(Exception)
            {
                throw;
            }
        }
    }
}
