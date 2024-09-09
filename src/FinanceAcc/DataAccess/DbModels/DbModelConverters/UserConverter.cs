using System;
using System.Reflection.Emit;
using FinanceAcc.Models;
using Microsoft.AspNetCore.Identity;

namespace FinanceAcc.DataAccess.DbModels.DbModelConverters
{
	public class UserConverter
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

