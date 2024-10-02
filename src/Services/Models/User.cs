using System.Xml.Linq;
using Services.Models.Enums;

namespace Services.Models
{
    public class User
	{
        public Guid Id { get; set; }

        public string Login { get; set; }

        public string? PasswordHash { get; private set; }

        public UserLevel Level { get; set; }


		public User(Guid id, string login, string? passwordHash, UserLevel level)
		{
			Id = id;
			Login = login;
            PasswordHash = passwordHash;
			Level = level;
		}

        public bool VerifyPassword(string password)
        {
            return BCrypt.Net.BCrypt.Verify(password, PasswordHash);
        }

        public void SetPassword(string password)
        {
            //string mySalt = BCrypt.Net.BCrypt.GenerateSalt();
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        }


        public UserDetailed ConvertToUserDetailed(MemberStatus projectStatus)
        {
            return new UserDetailed(Id, Login, PasswordHash, Level, projectStatus);
        }
    }
}


namespace Services.Models
{
    public class UserDetailed
    {
        public Guid Id { get; set; }

        public string Login { get; set; }

        public string? PasswordHash { get; private set; }

        public UserLevel Level { get; set; }

        public MemberStatus ProjectStatus { get; set; }


        public UserDetailed(Guid id, string login, string? passwordHash, UserLevel level, MemberStatus projectStatus)
        {
            Id = id;
            Login = login;
            PasswordHash = passwordHash;
            Level = level;
            ProjectStatus = projectStatus;
        }


        public User ConvertToProject()
        {
            return new User(Id, Login, PasswordHash, Level);
        }
    }
}

