using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Users.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DrawShowcaseAPI.Users;

public class LoginService : ILoginService {
    
    private readonly UserManager<Account> _userManager;
    private readonly ITokenService _tokenService;
    private readonly SignInManager<Account> _signInManager;
    private readonly ILogger<LoginService> _logger;

    public LoginService(ILogger<LoginService> logger,  UserManager<Account> userManager,  ITokenService tokenService, SignInManager<Account> signInManager) {
        _logger = logger;
        _userManager = userManager;
        _tokenService = tokenService;
        _signInManager = signInManager;
        
    }

    public async Task<NewUserDTO> Login(LoginDTO login) {
        
        var user = await _userManager.Users.FirstOrDefaultAsync(v => v.UserName == login.UserName);

        if (user == null) 
            throw new ("Invalid username!");

        var result = await _signInManager.CheckPasswordSignInAsync(user, login.Password, false);

        if (!result.Succeeded) 
            throw new ("Username not found and or Password incorrect.");

        return new NewUserDTO{
            UserName = login.UserName,
            Email = user.Email,
            Token = _tokenService.createToken(user)
        };
    }
}