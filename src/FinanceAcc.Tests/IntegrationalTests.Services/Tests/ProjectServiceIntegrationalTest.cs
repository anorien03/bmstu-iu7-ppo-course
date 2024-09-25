using System;
using DataAccess.DbModels;
using Microsoft.Extensions.Logging;
using Moq;
using Services.Exceptions.AuthServiceExeptions;
using Services.Exceptions.ProjectServiceExceptions;
using Services.Models;
using Services.Models.Enums;
using Services.Services;

namespace FinanceAcc.Tests.IntegrationalTests.Services.Tests
{
	public class ProjectServiceIntegrationalTest
	{
        private readonly InMemoryDbContext _context;
        private readonly ProjectService _projectService;
        private readonly Mock<ILogger<ProjectService>> _mockLogger = new();

        public ProjectServiceIntegrationalTest()
        {
            _context = new InMemoryDbContext("ProjectService");
            _projectService = new ProjectService(_context._projectRepository, _context._projectMemberRepository, _context._userRepository, _mockLogger.Object);
        }


        [Fact]
        public async void DeleteProjectOkTest()
        {
            var users = await _context.InsertMoqUsers();
            var projects = await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers(users, projects);

            var projectId = projects[1].Id;
            var userId = users[1].Id;

            await _projectService.DeleteProjectAsync(userId, projectId);

            var doesProjectExist = await _context._context.Projects.FindAsync(projectId);

            Assert.Null(doesProjectExist);
        }


        [Fact]
        public async void GetProjectsByUserIdOkTest()
        {
            var users = await _context.InsertMoqUsers();
            var projects = await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers(users, projects);

            var userId = users[2].Id;

            var actualProjects = await _projectService.GetProjectsByUserIdAsync(userId);

            Assert.Equal(projects[0].Id, actualProjects[0].Id);
            Assert.Equal(MemberStatus.Member, actualProjects[0].UserStatus);
            Assert.Equal(projects[2].Id, actualProjects[1].Id);
            Assert.Equal(MemberStatus.Admin, actualProjects[1].UserStatus);
        }


        [Fact]
        public async void GetProjectsByUserIdUserNotFoundTest()
        {
            var users = await _context.InsertMoqUsers();
            var userId = Guid.NewGuid();

            async Task Result() => await _projectService.GetProjectsByUserIdAsync(userId);

            await Assert.ThrowsAsync<UserNotFoundException>(Result);
        }


        [Fact]
        public async void InviteUserOkTest()
        {
            var users = await _context.InsertMoqUsers();
            var projects = await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers(users, projects);

            var projectId = projects[0].Id;
            var userId = users[1].Id;
            var expectedMember = new ProjectMember(userId, projectId, MemberStatus.Invited);

            await _projectService.InviteUserAsync(userId, projectId);
            var member = await _context._context.ProjectMembers.FindAsync(userId, projectId);

            Assert.NotNull(member);
            Assert.Equal(expectedMember.Status, member.Status);
        }


        [Fact]
        public async void InviteUserAlreadyInvitedTest()
        {
            var users = await _context.InsertMoqUsers();
            var projects = await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers(users, projects);

            var projectId = projects[1].Id;
            var userId = users[0].Id;

            async Task Result() => await _projectService.InviteUserAsync(userId, projectId);

            await Assert.ThrowsAsync<UserAlreadyInvitedException>(Result);
        }


        [Fact]
        public async void RefuseInvitingOkTest()
        {
            var users = await _context.InsertMoqUsers();
            var projects = await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers(users, projects);

            var projectId = projects[4].Id;
            var userId = users[0].Id;

            await _projectService.RefuseInvitingAsync(userId, projectId);
            var member = await _context._context.ProjectMembers.FindAsync(userId, projectId);

            Assert.Null(member);
        }


        [Fact]
        public async void RemoveUserFromProjectOkTest()
        {
            var users = await _context.InsertMoqUsers();
            var projects = await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers(users, projects);

            var projectId = projects[1].Id;
            var userId = users[0].Id;

            await _projectService.RemoveUserFromProjectAsync(userId, projectId);
            var member = await _context._context.ProjectMembers.FindAsync(userId, projectId);

            Assert.Null(member);
        }

    }
}

