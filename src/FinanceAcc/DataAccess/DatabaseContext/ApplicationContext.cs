using System;
using FinanceAcc.DataAccess.DbModels;
using FinanceAcc.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceAcc.DataAccess.DatabaseContext
{
	public class ApplicationContext: DbContext
	{
        public DbSet<UserDbModel> Users { get; set; } = null!;

        public DbSet<ProjectDbModel> Projects { get; set; } = null!;

        public DbSet<ProjectMemberDbModel> ProjectMembers { get; set; } = null!;

        public DbSet<CategoryDbModel> Categories { get; set; } = null!;

        public DbSet<RecordDbModel> Records { get; set; } = null!;


        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options) { }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            

        }
    }
}

