using Application.DTO;
using Domain.Entities;

namespace Application.Services.Identitys
{    
    public interface IIdentityService
    {
        public Task RegisterUser(RegisterUserDTO dto);

        Task<bool> LoginAsync(LoginDTO dto);
        Task LogoutAsync();
        Task<List<UserDetailDTO>>GetAllUsers();
        Task<UserDetailDTO?>GetUserById(int id);
        Task updateUser(int id, UserUpdateDTO dto );

    }
}