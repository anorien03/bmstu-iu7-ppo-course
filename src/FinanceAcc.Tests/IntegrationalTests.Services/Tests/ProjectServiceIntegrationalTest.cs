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
            await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers();

            var projectId = 2;
            int userId = 2;

            await _projectService.DeleteProjectAsync(userId, projectId);

            var doesProjectExist = await _context._context.Projects.FindAsync(projectId);

            Assert.Null(doesProjectExist);
        }


        [Fact]
        public async void GetProjectsByUserIdOkTest()
        {
            await _context.InsertMoqUsers();
            await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers();

            var userId = 3;

            var actualProjects = await _projectService.GetProjectsByUserIdAsync(userId); 

            Assert.Equal(1, actualProjects[0].Id);
            Assert.Equal(MemberStatus.Member, actualProjects[0].UserStatus);
            Assert.Equal(3, actualProjects[1].Id);
            Assert.Equal(MemberStatus.Admin, actualProjects[1].UserStatus);
        }


        [Fact]
        public async void GetProjectsByUserIdUserNotFoundTest()
        {
            await _context.InsertMoqUsers();
            var userId = 5;

            async Task Result() => await _projectService.GetProjectsByUserIdAsync(userId);

            await Assert.ThrowsAsync<UserNotFoundException>(Result);
        }


        [Fact]
        public async void InviteUserOkTest()
        {
            await _context.InsertMoqUsers();
            await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers();

            var projectId = 1;
            var userId = 2;
            var expectedMember = new ProjectMember(userId, projectId, MemberStatus.Invited);

            await _projectService.InviteUserAsync(userId, projectId);
            var member = await _context._context.ProjectMembers.FindAsync(userId, projectId);

            Assert.NotNull(member);
            Assert.Equal(expectedMember.Status, member.Status);
        }


        [Fact]
        public async void InviteUserAlreadyInvitedTest()
        {
            await _context.InsertMoqUsers();
            await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers();

            var projectId = 2;
            var userId = 1;

            async Task Result() => await _projectService.InviteUserAsync(userId, projectId);

            await Assert.ThrowsAsync<UserAlreadyInvitedException>(Result);
        }


        [Fact]
        public async void RefuseInvitingOkTest()
        {
            await _context.InsertMoqUsers();
            await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers();

            var projectId = 11;
            var userId = 1;

            await _projectService.RefuseInvitingAsync(userId, projectId);
            var member = await _context._context.ProjectMembers.FindAsync(userId, projectId);

            Assert.Null(member);
        }


        [Fact]
        public async void RemoveUserFromProjectOkTest()
        {
            await _context.InsertMoqUsers();
            await _context.InsertMoqProjects();
            await _context.InsertMoqProjectMembers();

            var projectId = 2;
            var userId = 1;

            await _projectService.RemoveUserFromProjectAsync(userId, projectId);
            var member = await _context._context.ProjectMembers.FindAsync(userId, projectId);

            Assert.Null(member);
        }

    }
}

