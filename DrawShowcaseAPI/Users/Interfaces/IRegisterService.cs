using DrawShowcaseAPI.Data.DTOs;

namespace DrawShowcaseAPI.Service.Interfaces;

public interface IRegisterService {
    Task<NewUserDTO> Register(RegisterDTO register);
}