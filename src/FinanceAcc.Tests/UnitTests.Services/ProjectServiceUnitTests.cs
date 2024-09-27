using System;
using Services.Exceptions.AuthServiceExeptions;
using Services.Exceptions.ProjectServiceExceptions;
using Services.IRepository;
using Services.IService;
using Services.Models;
using Services.Services;
using Moq;
using Xunit;
using Services.Models.Enums;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace FinanceAcc.Tests.UnitTests.Services
{
	public class ProjectServiceUnitTests
    {
        private readonly IProjectService _projectService;
        private readonly Mock<IUserRepository> _mockUserRepository = new();
        private readonly Mock<IProjectRepository> _mockProjectRepository = new();
        private readonly Mock<IProjectMemberRepository> _mockProjectMemberRepository = new();
        private readonly Mock<ILogger<ProjectService>> _mockLogger = new();

        private List<User> _users;
        private List<Project> _projects;
        private List<ProjectMember> _members;

        public ProjectServiceUnitTests()
		{
            _projectService = new ProjectService(_mockProjectRepository.Object, _mockProjectMemberRepository.Object, _mockUserRepository.Object, _mockLogger.Object);
            _users = InitListOfUsers();
            _projects = InitListOfProjects();
            _members = InitListOfProjectMembers();
		}


        [Fact]
        public async void DeleteProjectOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[1].Id;
            var userId = users[1].Id;

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(userId, projectId)).ReturnsAsync(members.Find(m =>
                    m.UserId == userId && m.ProjectId == projectId)!);
            _mockProjectRepository.Setup(repo => repo.RemoveAsync(projectId)).Callback((Guid id) => projects.RemoveAll(x => x.Id == id));
            _mockProjectMemberRepository.Setup(repo => repo.RemoveRangeByProjectIdAsync(projectId)).Callback((Guid id) => members.RemoveAll(x => x.ProjectId == id));

            await _projectService.DeleteProjectAsync(userId, projectId);
            var doesProjectExist = projects.Find(p => p.Id == projectId);

            Assert.Null(doesProjectExist);
        }


        [Fact]
        public async void DeleteProjectNotInvitedTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[4].Id;
            var userId = users[2].Id;

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(userId, projectId)).ReturnsAsync(members.Find(m =>
                    m.UserId == userId && m.ProjectId == projectId)!);

            async Task Result() => await _projectService.DeleteProjectAsync(userId, projectId);

            await Assert.ThrowsAsync<UserNotInvitedToProjectException>(Result);
        }


        [Fact]
        public async void DeleteProjectAccessDeniedTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[0].Id;
            var userId = users[2].Id;

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(userId, projectId)).ReturnsAsync(members.Find(m =>
                    m.UserId == userId && m.ProjectId == projectId)!);

            async Task Result() => await _projectService.DeleteProjectAsync(userId, projectId);

            await Assert.ThrowsAsync<AccessDeniedException>(Result);
        }



        [Fact]
        public async void GetProjectsByUserIdOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var userId = users[2].Id;

            _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId)).ReturnsAsync(users.Find(u => u.Id == userId)!);
            _mockProjectMemberRepository.Setup(repo => repo.GetRangeByUserIdAsync(userId)).ReturnsAsync(members.FindAll(m => m.UserId == userId));
            _mockProjectRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Guid id) => projects.Find(p => p.Id == id)!);

            var actualProjects = await _projectService.GetProjectsByUserIdAsync(userId);

            Assert.Equal(projects[2].Id, actualProjects[0].Id);
            Assert.Equal(MemberStatus.Admin, actualProjects[0].UserStatus);
            Assert.Equal(projects[0].Id, actualProjects[1].Id);
            Assert.Equal(MemberStatus.Member, actualProjects[1].UserStatus);
        }


        [Fact]
        public async void GetProjectsByUserIdUserNotFoundTest()
        {
            List<User> users = CreateListOfUsers();
            var userId = Guid.NewGuid();

            _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId)).ReturnsAsync(users.Find(u => u.Id == userId)!);

            async Task Result() => await _projectService.GetProjectsByUserIdAsync(userId);

            await Assert.ThrowsAsync<UserNotFoundException>(Result);
        }



        [Fact]
        public async void GetProjectsByUserIdEmptyTest()
        {
            List<User> users = CreateListOfUsers();
            List<ProjectMember> members = CreateListOfProjectMembers();
            var userId = users[2].Id;
            members.RemoveAll(m => m.UserId == userId);

            _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId)).ReturnsAsync(users.Find(u => u.Id == userId)!);
            _mockProjectMemberRepository.Setup(repo => repo.GetRangeByUserIdAsync(userId)).ReturnsAsync(members.FindAll(m => m.UserId == userId));

            var actualProjects = await _projectService.GetProjectsByUserIdAsync(userId);

            Assert.Empty(actualProjects);
        }


        [Fact]
        public async void GetUsersByProjectIdOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[1].Id;

            _mockUserRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Guid id) => users.Find(u => u.Id == id)!);
            _mockProjectMemberRepository.Setup(repo => repo.GetRangeByProjectIdAsync(projectId)).ReturnsAsync(members.FindAll(m =>
                    m.ProjectId == projectId));
            _mockProjectRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync(projects.Find(p => p.Id == projectId)!);

            var actualUsers = await _projectService.GetUsersByProjectIdAsync(projectId);

            Assert.Equal(users[0].Id, actualUsers[0].Id);
            Assert.Equal("ladybird", actualUsers[0].Login);
            Assert.Equal(users[1].Id, actualUsers[1].Id);
            Assert.Equal("cherry", actualUsers[1].Login);
        }


        [Fact]
        public async void GetUsersByProjectIdEmptyTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();
            var projectId = projects[1].Id;
            members.RemoveAll(m => m.ProjectId == projectId);

            _mockProjectMemberRepository.Setup(repo => repo.GetRangeByProjectIdAsync(projectId)).ReturnsAsync(members.FindAll(m =>
                    m.ProjectId == projectId));
            _mockProjectRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync(projects.Find(p => p.Id == projectId)!);

            var actualUsers = await _projectService.GetUsersByProjectIdAsync(projectId);

            Assert.Empty(actualUsers);
        }


        [Fact]
        public async void GetUsersByProjectIdNotFoundTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = Guid.NewGuid();

            _mockProjectRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync(projects.Find(p => p.Id == projectId)!);

            async Task Result() => await _projectService.GetUsersByProjectIdAsync(projectId);

            await Assert.ThrowsAsync<ProjectNotFoundException>(Result);
        }


        [Fact]
        public async void InviteUserOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[0].Id;
            var userId = users[1].Id;
            var expectedMember = new ProjectMember(userId, projectId, MemberStatus.Invited);

            _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId)).ReturnsAsync((Guid id) => users.Find(u => u.Id == id)!);
            _mockProjectRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync(projects.Find(p => p.Id == projectId)!);
            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(userId, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == userId)!);
            _mockProjectMemberRepository.Setup(repo => repo.AddAsync(It.IsAny<ProjectMember>())).Callback((ProjectMember m) => members.Add(m));


            await _projectService.InviteUserAsync(userId, projectId);
            var actualMember = members.Last();

            Assert.Equal(expectedMember.UserId, actualMember.UserId);
            Assert.Equal(expectedMember.ProjectId, actualMember.ProjectId);
            Assert.Equal(expectedMember.Status, actualMember.Status);
        }


        [Fact]
        public async void InviteUserAlreadyInvitedTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[1].Id;
            var userId = users[0].Id;
            var expectedMember = new ProjectMember(userId, projectId, MemberStatus.Invited);

            _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId)).ReturnsAsync((Guid id) => users.Find(u => u.Id == id)!);
            _mockProjectRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync(projects.Find(p => p.Id == projectId)!);
            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(userId, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == userId)!);


            async Task Result() => await _projectService.InviteUserAsync(userId, projectId);

            await Assert.ThrowsAsync<UserAlreadyInvitedException>(Result);
        }


        [Fact]
        public async void AcceptInvitingNotInvitedTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[0].Id;
            var user = users[1];

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);

            async Task Result() => await _projectService.AcceptInvitingAsync(user, projectId);

            await Assert.ThrowsAsync<UserNotInvitedToProjectException>(Result);
        }


        [Fact]
        public async void AcceptInvitingAlreadyJoinedTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[1].Id;
            var user = users[0];

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);

            async Task Result() => await _projectService.AcceptInvitingAsync(user, projectId);

            await Assert.ThrowsAsync<UserHasAlreadyJoinedException>(Result);
        }


        [Fact]
        public async void RefuseInvitingOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[4].Id;
            var user = users[0];

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);
            _mockProjectMemberRepository.Setup(repo => repo.RemoveAsync(user.Id, projectId)).Callback((Guid uId, Guid prId) =>
                    members.RemoveAll(m => m.UserId == uId && m.ProjectId == prId));

            await _projectService.RefuseInvitingAsync(user.Id, projectId);
            var doesMemberExist = members.Find(m => m.UserId == user.Id && m.ProjectId == projectId);

            Assert.Null(doesMemberExist);
        }


        [Fact]
        public async void RefuseInvitingNotInvitedTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[1].Id;
            var user = users[0];

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);

            async Task Result() => await _projectService.RefuseInvitingAsync(user.Id, projectId);

            await Assert.ThrowsAsync<UserHasAlreadyJoinedException>(Result);
        }


        [Fact]
        public async void RefuseInvitingAlreadyJoinedTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[4].Id;
            var user = users[1];

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);

            async Task Result() => await _projectService.RefuseInvitingAsync(user.Id, projectId);

            await Assert.ThrowsAsync<UserNotInvitedToProjectException>(Result);
        }


        [Fact]
        public async void RemoveUserFromProjectOkTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[1].Id;
            var user = users[0];

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);
            _mockProjectMemberRepository.Setup(repo => repo.RemoveAsync(user.Id, projectId)).Callback((Guid uId, Guid prId) =>
                    members.RemoveAll(m => m.UserId == uId && m.ProjectId == prId));

            await _projectService.RemoveUserFromProjectAsync(user.Id, projectId);
            var doesMemberExist = members.Find(m => m.UserId == user.Id && m.ProjectId == projectId);

            Assert.Null(doesMemberExist);
        }


        [Fact]
        public async void RemoveUserFromProjectNotInvitedTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[4].Id;
            var user = users[1];

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);

            async Task Result() => await _projectService.RemoveUserFromProjectAsync(user.Id, projectId);

            await Assert.ThrowsAsync<UserNotInvitedToProjectException>(Result);
        }


        [Fact]
        public async void RemoveUserFromProjectAdminTest()
        {
            List<User> users = CreateListOfUsers();
            List<Project> projects = CreateListOfProjects();
            List<ProjectMember> members = CreateListOfProjectMembers();

            var projectId = projects[1].Id;
            var user = users[1];

            _mockProjectMemberRepository.Setup(repo => repo.GetByIdAsync(user.Id, projectId)).ReturnsAsync(members.Find(m =>
                    m.ProjectId == projectId && m.UserId == user.Id)!);

            async Task Result() => await _projectService.RemoveUserFromProjectAsync(user.Id, projectId);

            await Assert.ThrowsAsync<UnableRemoveAdminException>(Result);
        }


        public List<User> InitListOfUsers()
        {
            return new List<User>()
            {
                new User(Guid.NewGuid(), "ladybird", "redautumn", UserLevel.Free),
                new User(Guid.NewGuid(), "cherry", "blood", UserLevel.Gold),
                new User(Guid.NewGuid(), "nastyrat", "gypsy", UserLevel.Silver),
                new User(Guid.NewGuid(), "anorien", "12345", UserLevel.Gold)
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
                new Project(Guid.NewGuid(), "hulio")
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
                new ProjectMember(users[0].Id, projects[0].Id, MemberStatus.Admin),
                new ProjectMember(users[0].Id, projects[1].Id, MemberStatus.Member),
                new ProjectMember(users[0].Id, projects[3].Id, MemberStatus.Member),
                new ProjectMember(users[0].Id, projects[4].Id, MemberStatus.Invited),

                new ProjectMember(users[1].Id, projects[2].Id, MemberStatus.Member),
                new ProjectMember(users[1].Id, projects[1].Id, MemberStatus.Admin),

                new ProjectMember(users[2].Id, projects[2].Id, MemberStatus.Admin),
                new ProjectMember(users[2].Id, projects[0].Id, MemberStatus.Member),
                new ProjectMember(users[2].Id, projects[1].Id, MemberStatus.Invited),
            };

        }


        public List<ProjectMember> CreateListOfProjectMembers()
        {
            return _members;

        }
    }
}

