using System;
using System.Collections.Generic;
using System.Text;

namespace RPGDungeonAdventure
{
    internal class UserManager
    {
        private List<User> list = new List<User>();

        public bool AddUser(User user)
        {
            list.Add(user);
            return true;
        }

        public List<User> GetUsers()
        {
            return list;
        }

        public User GetUser(User user, int numOfUsers)
        {
            for (int i = 0; i < numOfUsers; i++)
            {
                if (list[i].Username == user.Username)
                {
                    return user;
                }
            }
            return user;
        }
    }
}
