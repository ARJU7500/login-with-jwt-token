using LoginWebApp.Dtos;

namespace LoginWebApp.IServices
{
    public interface IAuthService
    {
        Task<Tuple<int, TokenDto>> loginUser(UserDto _userDto);
        Task<Tuple<int, string>> RegisterUser(UserDto userDto);
    }
}
