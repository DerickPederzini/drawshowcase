using DrawShowcaseAPI.Models;

namespace DrawShowcaseAPI.Service.Interfaces {
    public interface ITokenService {
        string createToken(Account account);
    }
}
