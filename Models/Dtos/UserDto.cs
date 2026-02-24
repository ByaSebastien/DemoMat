using DemoMat.Entities;

namespace DemoMat.Models.Dtos
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public UserRole Role { get; set; } = UserRole.User;
    }

    public class UserTokenDto
    {
        public UserDto User { get; set; } = null!;
        public string Token { get; set; } = null!;

        public UserTokenDto(UserDto dto, string token) 
        {
            this.User = dto;
            this.Token = token;
        }
    }
}
