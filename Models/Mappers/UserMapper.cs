using DemoMat.Entities;
using DemoMat.Models.Dtos;
using DemoMat.Models.Forms;

namespace DemoMat.Models.Mappers
{
    public static class UserMapper
    {

        public static UserDto ToDto(this User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role
            };
        }

        public static User ToEntity(this RegisterForm form)
        {
            return new User
            {
                Username = form.Username,
                Email = form.Email,
                Password = form.Password,
            };
        }
    }
}
