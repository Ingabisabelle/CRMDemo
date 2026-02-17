using Application.DTO;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
namespace Infrastructure.Identity
{
   public class IdentityRepository : IIdentity
{
     private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly RoleManager<IdentityRole<int>> _roleManager;

    public IdentityRepository(
        ApplicationDbContext context,
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        RoleManager<IdentityRole<int>>roleManager
        )
    {
        _dbContext = context;
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    public async Task RegisterUser(RegisterUserDTO dto)
    {
        var user = new User
        {
            UserName = dto.Email,        // REQUIRED
            
            Email = dto.Email,
            
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            EmailConfirmed = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to create user: {errors}");
        }
    }
        public async Task<List<UserDetailDTO>> GetAllUsers()
        {
            var users = await _userManager.Users
            .OrderBy(u =>u.LastName)
            .ThenBy(u =>u.FirstName)
            .ToListAsync();

            return users.Select(u => new UserDetailDTO
            {
                 Id = u.Id,
                    FirstName = u.FirstName??"",
                    LastName = u.LastName??"",
                     Email = u.Email??"",
                     PhoneNumber = u.PhoneNumber,
                     EmailConfirmed = u.EmailConfirmed,
                     CreatedAt = u.CreatedAt,
                     UpdatedAt = u.UpdatedAt,
                
            }).ToList();
                
            }
            public  async Task<UserDetailDTO?> GetUserById(int id)
            {
                var user = await _userManager.Users.FirstOrDefaultAsync(u =>u.Id ==id);
                if(user == null) return null;
                return new UserDetailDTO
                {
                    Id = user.Id,
                    FirstName = user.FirstName??"",
                    LastName = user.LastName??"",
                     Email = user.Email??"",
                     PhoneNumber = user.PhoneNumber,
                     EmailConfirmed = user.EmailConfirmed,
                     CreatedAt = user.CreatedAt,
                     UpdatedAt = user.UpdatedAt,
                     
                     

                };

            }
            public  async Task UpdateUser(int id, UserUpdateDTO dto)
            {
                var user = await _userManager.FindByIdAsync(id.ToString());
                if (user == null)
                {
                    throw new InvalidOperationException($"user with ID {id}not found");
                }
                user.FirstName = dto.FirstName;
                user.LastName = dto.LastName;
                user.PhoneNumber = dto.PhoneNumber;
                user.UpdatedAt = DateTime.Now;
                
                

            }
                   
    


   public async Task<bool> LoginAsync(LoginDTO dto)
{
    var user = await _userManager.FindByNameAsync(dto.UserName);

    if (user == null)
    {
        return false;
    }

    var result = await _signInManager.PasswordSignInAsync(
        user.UserName ?? dto.Email,
        dto.Password,
        dto.RememberMe,
        lockoutOnFailure:true
        
        );

    return result.Succeeded;
}
public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public Task updateUser(int id, UserUpdateDTO dto)
        {
            throw new NotImplementedException();
        }
}
}




