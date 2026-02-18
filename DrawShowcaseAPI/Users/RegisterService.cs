using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Users.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace DrawShowcaseAPI.Users;

public class RegisterService : IRegisterService{
    private readonly UserManager<Account> _userManager;
    private readonly ITokenService _tokenService;
    private readonly SignInManager<Account> _signInManager;
    private readonly ILogger<LoginService> _logger;

    public RegisterService(ILogger<LoginService> logger,  UserManager<Account> userManager,  ITokenService tokenService, SignInManager<Account> signInManager) {
        _logger = logger;
        _userManager = userManager;
        _tokenService = tokenService;
        _signInManager = signInManager;
        
    }
    
    public async Task<NewUserDTO> Register(RegisterDTO register) {
        try {
            var appUser = new Account {
                UserName = register.Username,
                Email = register.Email,
            };
            
            var createUser = await _userManager.CreateAsync(appUser, register.Password);
            if (!createUser.Succeeded) {
                throw new (createUser.Errors.ToString());
            }
            
            var roleResult = await _userManager.AddToRoleAsync(appUser, "User");
            if (!roleResult.Succeeded) {
                throw new (createUser.Errors.ToString());
            }
            
            return new NewUserDTO {
                UserName = appUser.UserName,
                Email = appUser.Email,
                Token = _tokenService.createToken(appUser)
            };
            
        }
        catch (Exception e) {
            throw new Exception(e.Message);
        }
    }
}