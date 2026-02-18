using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Service.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrawShowcaseAPI.Controllers {

    [ApiController]
    [Route("[controller]")]
    public class AccountController : ControllerBase {

        private readonly ILoginService _loginService;
        private readonly IRegisterService _registerService;

        public AccountController(IRegisterService registerService, ILoginService loginService) {
            _loginService = loginService;
            _registerService = registerService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto) {
            try {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _loginService.Login(loginDto);
                
                return Ok(user);

            }
            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }  

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDto) {
            try {
                if (!ModelState.IsValid) 
                    return BadRequest(ModelState);
                        
                var user = await _registerService.Register(registerDto);
                
                return Ok(user);
            }
            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }

        }
    }
}
