// using Application.Interfaces;
// using Domain.Entities;
// using Infrastructure.Data;

// namespace Infrastructure.Repositories 
// {
//     public class UserRepository : IUser
//     {
//       private readonly ApplicationDbContext _dbContext;

//       public UserRepository(ApplicationDbContext context)
//         {
//             _dbContext = context;
//         }

//       //Retrieving users

//       public List<User> GetAllUsers()
//         {
//            List<User> users = _dbContext.Users.Select(u => new User { Id = int.Parse(u.Id), /* map other properties */ }).ToList();
//               return users;
             
//         }

//         public User? GetUserById(int id)
//         {
//             var identityUser = _dbContext.Users.FirstOrDefault(c => c.Id == id.ToString());
//             if (identityUser == null)
//                 return null;
            
//             return new User { Id = int.Parse(identityUser.Id), /* map other properties */ };
//         }
//     }
// }