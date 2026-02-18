using DrawShowcaseAPI.Models;

namespace DrawShowcaseAPI.Users.Interfaces {
    public interface ITokenService {
        string createToken(Account account);
    }
}
