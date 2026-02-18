using DrawShowcaseAPI.Data.DTOs;

namespace DrawShowcaseAPI.Service.Interfaces;

public interface ILoginService {
    Task<NewUserDTO> Login(LoginDTO login);
}