using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using DataAccess.DbModels;
using Microsoft.EntityFrameworkCore;
using PostgresqlDataAccess.DbModels;

namespace DataAccess.DatabaseContext
{
    public class ApplicationContext : DbContext
    {
        public DbSet<UserDbModel> Users { get; set; } = null!;

        public DbSet<ProjectDbModel> Projects { get; set; } = null!;

        public DbSet<ProjectMemberDbModel> ProjectMembers { get; set; } = null!;

        public DbSet<CategoryDbModel> Categories { get; set; } = null!;

        public DbSet<RecordDbModel> Records { get; set; } = null!;

        public DbSet<AimDbModel> Aims { get; set; } = null!;


        public ApplicationContext(DbContextOptions<ApplicationContext> options)
        : base(options) { }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
            .Entity<UserDbModel>()
            .HasMany(c => c.Projects)
            .WithMany(s => s.Users)
            .UsingEntity<ProjectMemberDbModel>(
               j => j
                .HasOne(pt => pt.Project)
                .WithMany(t => t.ProjectMembers)
                .HasForeignKey(pt => pt.ProjectId),
            j => j
                .HasOne(pt => pt.User)
                .WithMany(p => p.ProjectMembers)
                .HasForeignKey(pt => pt.UserId),
            j =>
            {
                j.HasKey(t => new { t.UserId, t.ProjectId });
            });

        }
    }
}

