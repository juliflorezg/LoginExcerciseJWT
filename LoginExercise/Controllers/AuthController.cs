using LoginExercise.DTOs;
using LoginExercise.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoginExercise.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(
        [FromKeyedServices("UserService")] ICommonService<UserDTO, UserCreateDTO, UserUpdateDTO> userService) : ControllerBase
    {

        private readonly ICommonService<UserDTO, UserCreateDTO, UserUpdateDTO> _userService = userService;
        //public IActionResult Index()
        //{
        //    return View();
        //}
        [HttpPost("signup")]
        public async Task<ActionResult<UserDTO>> SignUp([FromBody] UserCreateDTO userCreateDTO)
        {
            var userDTO = await _userService.Add(userCreateDTO);

            return Ok(userDTO);

        }
    }
}
