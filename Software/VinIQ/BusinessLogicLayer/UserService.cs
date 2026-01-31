using DataAccesLayer;
using DataAccesLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class UserService
    {

        public User GetUser(string username, string password)
        {
            using (var userRepository = new UserRepository())
            {
                return userRepository.GetUser(username, password);
            }
        }

        public List<User> GetAllUsers()
        {
            using (var repo = new UserRepository())
            {
                return repo.GetAllUsers();
            }
        }
    }
}
