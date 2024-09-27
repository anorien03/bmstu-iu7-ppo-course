using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Services.Models.Enums;

namespace Services.Models
{
    public class Project
    {
        public Guid Id { get; set; }

        public string Name { get; set; }


        public Project(Guid id, string name)
        {
            Id = id;
            Name = name;
        }


        public ProjectDetailed ConvertToProjectDetailed(MemberStatus userStatus)
        {
            return new ProjectDetailed(Id, Name, userStatus);
        }
    }
}


namespace Services.Models
{
    public class ProjectDetailed
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public MemberStatus UserStatus { get; set; }


        public ProjectDetailed(Guid id, string name, MemberStatus userStatus)
        {
            Id = id;
            Name = name;
            UserStatus = userStatus;
        }


        public Project ConvertToProject()
        {
            return new Project(Id, Name);
        }
    }
}

