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
        public User GetWorker(string username, string password)
        {
            using (var userRepository = new UserRepository())
            {
                return userRepository.GetWorker(username, password);
            }


        }

        public User GetCustomer(string username, string password)
        {
            using (var userRepository = new UserRepository())
            {
                return userRepository.GetCustomer(username, password);
            }


        }

        public List<User> GetAllUsers()
        {
            using (var userRepository = new UserRepository())
            {
                return userRepository.GetAll().ToList();
            }
        }

        public User GetUserById(int userId)
        {
            using (var userRepository = new UserRepository())
            {
                return userRepository.GetUserById(userId);
            }
        }
    }
}
