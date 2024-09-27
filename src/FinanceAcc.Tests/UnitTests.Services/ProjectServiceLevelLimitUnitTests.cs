using System;
using Services.Exceptions.ProjectServiceExceptions;
using Services.IRepository;
using Services.IService;
using Services.Models;
using Services.Services;
using Moq;
using Services.Models.Enums;
using Microsoft.Extensions.Logging;

namespace FinanceAcc.Tests.UnitTests.Services
{
    public class ProjectServiceLevelLimitUnitTests
    {
        private readonly IProjectService _projectService;
        private readonly Mock<IUserRepository> _mockUserRepository = new();
        private readonly Mock<IProjectRepository> _mockProjectRepository = new();
        private readonly Mock<IProjectMemberRepository> _mockProjectMemberRepository = new();
        private readonly Mock<ILogger<ProjectService>> _mockLogger = new();

        private List<User> _users;
        private List<Project> _projects;
        private List<ProjectMember> _members;

        public ProjectServiceLevelLimitUnitTests()
        {
            _projectService = new ProjectService(_mockProjectRepository.Object, _mockProjectMemberRepository.Object, _mockUserRepository.Object, _mockLogger.Object);
            _users = InitListOfUsers();
            _projects = InitListOfProjects();
            _members = InitListOfProjectMembers();
        }


        [Fact]
        public async void CreateProjectFreeLevelOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var user = users[0];
            var newProject = new Project(Guid.NewGuid(), "King");

            _mockProjectMemberRepository.Setup(repo => repo.CountProjectsAsync(user.Id, MemberStatus.Admin)).ReturnsAsync(members.Count(u =>
                    u.UserId == user.Id & u.Status == MemberStatus.Admin));
            _mockProjectMemberRepository.Setup(repo => repo.AddAsync(It.IsAny<ProjectMember>())).Callback((ProjectMember m) => members.Add(m));
            _mockProjectRepository.Setup(repo => repo.AddAsync(newProject)).Callback((Project p) => projects.Add(p));

            await _projectService.CreateProjectAsync(user, newProject);
            var actualProject = projects.Last();
            var actualMember = members.Last();

            Assert.Equal(newProject, actualProject);
            Assert.Equal(user.Id, actualMember.UserId);
            Assert.Equal(newProject.Id, actualMember.ProjectId);
            Assert.Equal(MemberStatus.Admin, actualMember.Status);
        }


        [Fact]
        public async void CreateProjectFreeLevelLimitReachedTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var user = users[0];
            members.Add(new ProjectMember(user.Id, projects[21].Id, MemberStatus.Admin));
            var newProject = new Project(Guid.NewGuid(), "King");

            _mockProjectMemberRepository.Setup(repo => repo.CountProjectsAsync(user.Id, MemberStatus.Admin)).ReturnsAsync(members.Count(u =>
                    u.UserId == user.Id & u.Status == MemberStatus.Admin));

            async Task Result() => await _projectService.CreateProjectAsync(user, newProject);

            await Assert.ThrowsAsync<UserLevelLimitReachedException>(Result);
        }


        [Fact]
        public async void CreateProjectSilverLevelOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var user = users[1];
            var newProject = new Project(Guid.NewGuid(), "King");

            _mockProjectMemberRepository.Setup(repo => repo.CountProjectsAsync(user.Id, MemberStatus.Admin)).ReturnsAsync(members.Count(u =>
                    u.UserId == user.Id & u.Status == MemberStatus.Admin));
            _mockProjectMemberRepository.Setup(repo => repo.AddAsync(It.IsAny<ProjectMember>())).Callback((ProjectMember m) => members.Add(m));
            _mockProjectRepository.Setup(repo => repo.AddAsync(newProject)).Callback((Project p) => projects.Add(p));

            await _projectService.CreateProjectAsync(user, newProject);
            var actualProject = projects.Last();
            var actualMember = members.Last();

            Assert.Equal(newProject, actualProject);
            Assert.Equal(user.Id, actualMember.UserId);
            Assert.Equal(newProject.Id, actualMember.ProjectId);
            Assert.Equal(MemberStatus.Admin, actualMember.Status);
        }


        [Fact]
        public async void CreateProjectSilverLevelLimitReachedTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var user = users[1];
            members.Add(new ProjectMember(user.Id, projects[21].Id, MemberStatus.Admin));
            var newProject = new Project(Guid.NewGuid(), "King");

            _mockProjectMemberRepository.Setup(repo => repo.CountProjectsAsync(user.Id, MemberStatus.Admin)).ReturnsAsync(members.Count(u =>
                    u.UserId == user.Id & u.Status == MemberStatus.Admin));

            async Task Result() => await _projectService.CreateProjectAsync(user, newProject);

            await Assert.ThrowsAsync<UserLevelLimitReachedException>(Result);
        }


        [Fact]
        public async void CreateProjectGoldLevelOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var user = users[2];
            members.Add(new ProjectMember(user.Id, projects[21].Id, MemberStatus.Admin));
            var newProject = new Project(Guid.NewGuid(), "King");

            _mockProjectMemberRepository.Setup(repo => repo.CountProjectsAsync(user.Id, MemberStatus.Admin)).ReturnsAsync(members.Count(u =>
                    u.UserId == user.Id & u.Status == MemberStatus.Admin));
            _mockProjectMemberRepository.Setup(repo => repo.AddAsync(It.IsAny<ProjectMember>())).Callback((ProjectMember m) => members.Add(m));
            _mockProjectRepository.Setup(repo => repo.AddAsync(It.IsAny<Project>())).Callback((Project p) => projects.Add(p));

            await _projectService.CreateProjectAsync(user, newProject);
            var actualProject = projects.Last();
            var actualMember = members.Last();

            Assert.Equal(newProject, actualProject);
            Assert.Equal(user.Id, actualMember.UserId);
            Assert.Equal(newProject.Id, actualMember.ProjectId);
            Assert.Equal(MemberStatus.Admin, actualMember.Status);
        }


        [Fact]
        public async void AcceptInvitingFreeLevelOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<ProjectMember> members = CreateListOfProjectMembers();
            List<Project> projects = CreateListOfProjects();

            var user = users[0];
            var projectId = projects[3].Id;

            _mockProjectMemberRepository.Setup(repo => repo.CountProjectsAsync(user.Id, MemberStatus.Member)).ReturnsAsync(members.Count(u =>
                    u.UserId == user.Id && u.Status == MemberStatus.Member));
            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);
            _mockProjectMemberRepository.Setup(repo => repo.UpdateAsync(It.IsAny<ProjectMember>())).Callback((ProjectMember member) =>
                    (members.Find(m => m.UserId == member.UserId && m.ProjectId == member.ProjectId) ?? members.First()).Status = member.Status);

            await _projectService.AcceptInvitingAsync(user, projectId);
            var actualMember = members.Find(m => m.UserId == user.Id && m.ProjectId == projectId) ?? members.First();

            Assert.Equal(MemberStatus.Member, actualMember.Status);
        }


        [Fact]
        public async void AcceptInvitingFreeLevelLimitReachedTest()
        {
            List<User> users = CreateListOfUsers();
            List<ProjectMember> members = CreateListOfProjectMembers();
            List<Project> projects = CreateListOfProjects();

            var user = users[0];
            members[2].Status = MemberStatus.Member;
            var projectId = projects[4].Id;

            _mockProjectMemberRepository.Setup(repo => repo.CountProjectsAsync(user.Id, MemberStatus.Member)).ReturnsAsync(members.Count(u =>
                    u.UserId == user.Id && u.Status == MemberStatus.Member));
            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);
            _mockProjectMemberRepository.Setup(repo => repo.UpdateAsync(It.IsAny<ProjectMember>())).Callback((ProjectMember member) =>
                    (members.Find(m => m.UserId == member.UserId && m.ProjectId == member.ProjectId) ?? members.First()).Status = member.Status);

            async Task Result() => await _projectService.AcceptInvitingAsync(user, projectId);

            await Assert.ThrowsAsync<UserLevelLimitReachedException>(Result);
        }


        [Fact]
        public async void AcceptInvitingSilverLevelOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<ProjectMember> members = CreateListOfProjectMembers();
            List<Project> projects = CreateListOfProjects();

            var user = users[1];
            var projectId = projects[9].Id;

            _mockProjectMemberRepository.Setup(repo => repo.CountProjectsAsync(user.Id, MemberStatus.Member)).ReturnsAsync(members.Count(u =>
                    u.UserId == user.Id && u.Status == MemberStatus.Member));
            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);
            _mockProjectMemberRepository.Setup(repo => repo.UpdateAsync(It.IsAny<ProjectMember>())).Callback((ProjectMember member) =>
                    (members.Find(m => m.UserId == member.UserId && m.ProjectId == member.ProjectId) ?? members.First()).Status = member.Status);

            await _projectService.AcceptInvitingAsync(user, projectId);
            var actualMember = members.Find(m => m.UserId == user.Id && m.ProjectId == projectId) ?? members.First();

            Assert.Equal(MemberStatus.Member, actualMember.Status);
        }


        [Fact]
        public async void AcceptInvitingSilverLevelLimitReachedTest()
        {
            List<User> users = CreateListOfUsers();
            List<ProjectMember> members = CreateListOfProjectMembers();
            List<Project> projects = CreateListOfProjects();

            var user = users[1];
            (members.Find(m => m.ProjectId == projects[9].Id && m.UserId == user.Id) ?? members.First()).Status = MemberStatus.Member;
            var projectId = projects[10].Id;

            _mockProjectMemberRepository.Setup(repo => repo.CountProjectsAsync(user.Id, MemberStatus.Member)).ReturnsAsync(members.Count(u =>
                    u.UserId == user.Id && u.Status == MemberStatus.Member));
            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);
            _mockProjectMemberRepository.Setup(repo => repo.UpdateAsync(It.IsAny<ProjectMember>())).Callback((ProjectMember member) =>
                    (members.Find(m => m.UserId == member.UserId && m.ProjectId == member.ProjectId) ?? members.First()).Status = member.Status);

            async Task Result() => await _projectService.AcceptInvitingAsync(user, projectId);

            await Assert.ThrowsAsync<UserLevelLimitReachedException>(Result);
        }


        [Fact]
        public async void AcceptInvitingGoldLevelOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<ProjectMember> members = CreateListOfProjectMembers();
            List<Project> projects = CreateListOfProjects();

            var user = users[2];
            (members.Find(m => m.ProjectId == projects[19].Id && m.UserId == user.Id) ?? members.First()).Status = MemberStatus.Member;
            var projectId = projects[20].Id;

            _mockProjectMemberRepository.Setup(repo => repo.CountProjectsAsync(user.Id, MemberStatus.Member)).ReturnsAsync(members.Count(u =>
                    u.UserId == user.Id && u.Status == MemberStatus.Member));
            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);
            _mockProjectMemberRepository.Setup(repo => repo.UpdateAsync(It.IsAny<ProjectMember>())).Callback((ProjectMember member) =>
                    (members.Find(m => m.UserId == member.UserId && m.ProjectId == member.ProjectId) ?? members.First()).Status = member.Status);

            await _projectService.AcceptInvitingAsync(user, projectId);
            var actualMember = members.Find(m => m.UserId == user.Id && m.ProjectId == projectId) ?? members.First();

            Assert.Equal(MemberStatus.Member, actualMember.Status);
        }


        public List<User> InitListOfUsers()
        {
            return new List<User>()
            {
                new User(Guid.NewGuid(), "ladybird", "redautumn", UserLevel.Free),
                new User(Guid.NewGuid(), "nastyrat", "gypsy", UserLevel.Silver),
                new User(Guid.NewGuid(), "cherry", "blood", UserLevel.Gold),
            };
        }

        public List<User> CreateListOfUsers()
        {
            return _users;
        }



        public List<Project> InitListOfProjects()
        {
            return new List<Project>()
            {
                new Project(Guid.NewGuid(), "Goblin"),
                new Project(Guid.NewGuid(), "vendetta"),
                new Project(Guid.NewGuid(), "humus"),
                new Project(Guid.NewGuid(), "victor"),
                new Project(Guid.NewGuid(), "hulio1"),
                new Project(Guid.NewGuid(), "hulio2"),
                new Project(Guid.NewGuid(), "hulio3"),
                new Project(Guid.NewGuid(), "hulio4"),
                new Project(Guid.NewGuid(), "hulio5"),
                new Project(Guid.NewGuid(), "hulio6"),
                new Project(Guid.NewGuid(), "hulio7"),
                new Project(Guid.NewGuid(), "hulio8"),
                new Project(Guid.NewGuid(), "hulio9"),
                new Project(Guid.NewGuid(), "hulio10"),
                new Project(Guid.NewGuid(), "hulio11"),
                new Project(Guid.NewGuid(), "hulio12"),
                new Project(Guid.NewGuid(), "hulio13"),
                new Project(Guid.NewGuid(), "hulio14"),
                new Project(Guid.NewGuid(), "hulio15"),
                new Project(Guid.NewGuid(), "hulio16"),
                new Project(Guid.NewGuid(), "hulio17"),
                new Project(Guid.NewGuid(), "hulio18")
            };

        }

        public List<Project> CreateListOfProjects()
        {
            return _projects;

        }


        public List<ProjectMember> InitListOfProjectMembers()
        {
            var users = CreateListOfUsers();
            var projects = CreateListOfProjects();
            return new List<ProjectMember>()
            {
                new ProjectMember(users[0].Id, projects[0].Id, MemberStatus.Member),
                new ProjectMember(users[0].Id, projects[1].Id, MemberStatus.Member),
                new ProjectMember(users[0].Id, projects[3].Id, MemberStatus.Invited),
                new ProjectMember(users[0].Id, projects[4].Id, MemberStatus.Invited),

                new ProjectMember(users[1].Id, projects[0].Id, MemberStatus.Admin),
                new ProjectMember(users[1].Id, projects[1].Id, MemberStatus.Admin),
                new ProjectMember(users[1].Id, projects[2].Id, MemberStatus.Member),
                new ProjectMember(users[1].Id, projects[3].Id, MemberStatus.Member),
                new ProjectMember(users[1].Id, projects[4].Id, MemberStatus.Member),
                new ProjectMember(users[1].Id, projects[5].Id, MemberStatus.Member),
                new ProjectMember(users[1].Id, projects[6].Id, MemberStatus.Member),
                new ProjectMember(users[1].Id, projects[9].Id, MemberStatus.Invited),
                new ProjectMember(users[1].Id, projects[10].Id, MemberStatus.Invited),

                new ProjectMember(users[2].Id, projects[2].Id, MemberStatus.Admin),
                new ProjectMember(users[2].Id, projects[3].Id, MemberStatus.Admin),
                new ProjectMember(users[2].Id, projects[4].Id, MemberStatus.Admin),
                new ProjectMember(users[2].Id, projects[5].Id, MemberStatus.Admin),
                new ProjectMember(users[2].Id, projects[6].Id, MemberStatus.Admin),
                new ProjectMember(users[2].Id, projects[7].Id, MemberStatus.Admin),
                new ProjectMember(users[2].Id, projects[8].Id, MemberStatus.Admin),
                new ProjectMember(users[2].Id, projects[0].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[1].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[9].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[10].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[11].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[12].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[13].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[14].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[15].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[16].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[17].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[18].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[19].Id, MemberStatus.Invited),
                new ProjectMember(users[2].Id, projects[20].Id, MemberStatus.Invited)
            };

        }

        public List<ProjectMember> CreateListOfProjectMembers()
        {
            return _members;
        }
    }
}

