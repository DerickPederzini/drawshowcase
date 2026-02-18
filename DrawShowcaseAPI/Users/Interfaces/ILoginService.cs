using DrawShowcaseAPI.Data.DTOs;

namespace DrawShowcaseAPI.Users.Interfaces;

public interface ILoginService {
    Task<NewUserDTO> Login(LoginDTO login);
}