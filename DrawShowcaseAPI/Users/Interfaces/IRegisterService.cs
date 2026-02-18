using DrawShowcaseAPI.Data.DTOs;

namespace DrawShowcaseAPI.Users.Interfaces;

public interface IRegisterService {
    Task<NewUserDTO> Register(RegisterDTO register);
}