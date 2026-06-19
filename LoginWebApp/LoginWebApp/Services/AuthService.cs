using LoginWebApp.Data;
using LoginWebApp.Dtos;
using LoginWebApp.IServices;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LoginWebApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _appDbContext;
        public AuthService(AppDbContext _context)
        {
            _appDbContext = _context;
        }
        //for login 
        public async Task<Tuple<int, TokenDto>> loginUser(UserDto _userDto)
        {
            try
            {
                var tokenDto = new TokenDto();
                if(_userDto==null)
                {
                    tokenDto.Token = string.Empty;
                        tokenDto.Message = "Please Fill All The Details";
                    return new Tuple<int, TokenDto>(0, tokenDto);
                    //return new Tuple<int, string>(1, "Please Fill All The Details");
                }
                //for null releted query
                var exitingUser = await _appDbContext.AccountUsers.FirstOrDefaultAsync(x => x.Email == _userDto.Email);
                if(exitingUser==null)
                {
                    tokenDto.Token = string.Empty;
                        tokenDto.Message = "This User Not Exist. Please Login Agian!!";
                    return new Tuple<int, TokenDto>(0, tokenDto);
                    //return new Tuple<int, string>(0, "This User Not Exist. Please Login Agian!!");
                }
                //normal passwpord matching without hashing
                //if(exitingUser.Password != _userDto.Password)
                //{
                //    return new Tuple<int, string>(1, "Your Password Incorrect!!");
                //}
                //password hashing using
                var passwordHash = new PasswordHasher<string>();
                var verifyPassword = passwordHash.VerifyHashedPassword(_userDto.Email, exitingUser.Password, _userDto.Password);
                if (verifyPassword == PasswordVerificationResult.Success)
                {
                    UserDto user = new();
                    user.Name = exitingUser.Name;
                    user.Email = exitingUser.Email;
                    user.Id = exitingUser.Id;
                    var token = GetJwtToken(user);

                    tokenDto.Token = token;
                        tokenDto.Message = "Login Sucessfull";
                    return new Tuple<int, TokenDto>(2, tokenDto);
                }
                else if(verifyPassword==PasswordVerificationResult.SuccessRehashNeeded)
                    {
                    UserDto user = new();
                    user.Name = exitingUser.Name;
                    user.Email = exitingUser.Email;
                    user.Id = exitingUser.Id;
                    var token = GetJwtToken(user);
                    exitingUser.Password = PAsswordHashing(_userDto);
                    _appDbContext.AccountUsers.Update(exitingUser);
                    _appDbContext.SaveChanges();
                    tokenDto.Token = token;
                    tokenDto.Message = "User Login Sucessfull, New hash Generated";
                    return new Tuple<int, TokenDto>(2, tokenDto);
                   // return new Tuple<int, string>(2, "User Login Sucessfull, New hash Generated");
                }
                else if(verifyPassword==PasswordVerificationResult.Failed)
                {
                    tokenDto.Message = "Password Incorrect, Please try agian";
                    return new Tuple<int, TokenDto>(1, tokenDto);
                    //return new Tuple<int, string>(1, "Password Incorrect, Please try agian");
                }
            tokenDto.Message = "user not exits please login";
                    return new Tuple<int, TokenDto>(0, tokenDto);
                //return new Tuple<int, string>(2, "");

            }
            catch(Exception ex)
            {
                throw;
                //return new Tuple<int, string>(3, $"Somthing Went Wrong !! {ex.Message}");
            }
        }

        //===============start jwt auth==================
        private string GetJwtToken(UserDto userDto)
        {
            var claim = new[]
            {
                new Claim(ClaimTypes.Name,userDto.Name),
                new Claim(ClaimTypes.Email, userDto.Email),
                new Claim(ClaimTypes.NameIdentifier, userDto.Id.ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("d05628323fd09e2c65d9b81cb65967de05fb9567fb89d13fee2f4b4f8a84c474"));
            var careds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: "Arjun-CLient",
                audience: "Arjun-Backend",
                claims: claim,
                expires: DateTime.UtcNow.AddMinutes(1),
                signingCredentials: careds
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        //===============end jwt auth=======================
        //for regitration
        public async Task<Tuple<int,string>> RegisterUser(UserDto userDto)
        {
            try
            {
                // 1.check user exitis or not because if user exitis so why we allow register again
                var exitingUser = await _appDbContext.AccountUsers.AnyAsync(x => x.Email == userDto.Email);
                if(exitingUser)
                {
                    return new Tuple<int, string>(0, "This User Alredy Exits. Please login with diffrent Email!!");
                }
                _appDbContext.AccountUsers.Add(new Entites.User
                {
                    Id = Guid.NewGuid(),
                    Name= userDto.Name,
                    Email= userDto.Email,
                    Password= PAsswordHashing(userDto)
                });
                await _appDbContext.SaveChangesAsync();
                return new Tuple<int, string>(1, "User Registered Sucessfully!!");
            }
            catch(Exception)
            {
                throw;
            }
        }
        //password Hashing 
        private string PAsswordHashing(UserDto userDto)
        {
            var passwordHasher = new PasswordHasher<string>();
            var hash= passwordHasher.HashPassword(userDto.Email, userDto.Password);
            return hash;
        }
    }
}
