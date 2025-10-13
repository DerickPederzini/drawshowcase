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

        private readonly UserManager<Account> _userManager;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<Account> _signInManager;

        public AccountController(UserManager<Account> userManager, ITokenService tokenService, SignInManager<Account> signInManager) {
            _userManager = userManager;
            _tokenService = tokenService;
            _signInManager = signInManager;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO login) {
            try {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _userManager.Users.FirstOrDefaultAsync(v => v.UserName == login.UserName);

                if (user == null) 
                    return Unauthorized("Invalid username!");

                var result = await _signInManager.CheckPasswordSignInAsync(user, login.Password, false);

                if (!result.Succeeded) 
                    return Unauthorized("Username not found and or Password incorrect.");

                return Ok(
                    new NewUserDTO() {
                        UserName = login.UserName,
                        Email = user.Email,
                        Token = _tokenService.createToken(user)
                    }
                );

            }
            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }  

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO) {
            try {
                if (!ModelState.IsValid) 
                    return BadRequest(ModelState);

                var appUser = new Account {
                    UserName = registerDTO.Username,
                    Email = registerDTO.Email,
                };

                var createUser = await _userManager.CreateAsync(appUser, registerDTO.Password);

                if (createUser.Succeeded) {
                    var roleResult = await _userManager.AddToRoleAsync(appUser, "User");
                    if (roleResult.Succeeded) {

                        return Ok(new NewUserDTO() {
                            UserName = appUser.UserName,
                            Email = appUser.Email,
                            Token = _tokenService.createToken(appUser)
                        });
                    }
                    return StatusCode(500, roleResult.Errors);
                }
                return StatusCode(500, createUser.Errors);
            }
            catch (Exception ex) {
                return StatusCode(500, ex);
            }

        }
    }
}
