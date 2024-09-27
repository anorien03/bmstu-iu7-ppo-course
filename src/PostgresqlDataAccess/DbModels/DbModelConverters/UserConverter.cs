using System;
using Services.Models;

namespace DataAccess.DbModels.DbModelConverters
{
    public static class UserConverter
    {
        public static UserDbModel ConvertToDbModel(User user)
        {
            return new UserDbModel(
                id: user.Id,
                login: user.Login,
                password: user.PasswordHash ?? "",
                level: user.Level);
        }


        public static User ConvertFromDbModel(UserDbModel user)
        {
            return new User(
                id: user.Id,
                login: user.Login,
                passwordHash: user.Password,
                level: user.Level);
        }
    }
}

