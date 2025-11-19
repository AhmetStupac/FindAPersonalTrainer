using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RS2Seminar.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RS2Seminar.Infrastructure.Persistance.DataSeed
{
    public static class DataSeeder
    {
        public static void SeedDefaultConfigurationData(ModelBuilder builder)
        {
            SeedDefaultGenders(builder);
            SeedDefaultUsers(builder);
            SeedDefaultRoles(builder);
            SeedDefaultUserRoles(builder);
        }



        private static void SeedDefaultGenders(ModelBuilder builder)
        {
            builder.Entity<Gender>().HasData(
                new Gender
                {
                    Id = -999,
                    Name = "Musko"
                },
                new Gender
                {
                    Id = -9999,
                    Name = "Zensko"
                }
            );
        }


        private static void SeedDefaultUsers(ModelBuilder builder)
        {
            var passwordHasher = new PasswordHasher<User>();

            var user1 = new User
            {
                Id = -9999,
                FirstName = "Ahmet",
                LastName = "Stupac",
                UserName = "ahmet.stupac@edu.fit.ba",
                NormalizedUserName = "AHMET.STUPAC@EDU.FIT.BA",
                Email = "ahmet.stupac@edu.fit.ba",
                NormalizedEmail = "AHMET.STUPAC@EDU.FIT.BA",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                DateOfBirth = new DateOnly(2000, 5, 12),
                GenderId = -999
            };

            user1.PasswordHash = passwordHasher.HashPassword(user1, "Ahmet$ifr4");

            builder.Entity<User>().HasData(user1);
        }

        private static void SeedDefaultRoles(ModelBuilder builder)
        {
            builder.Entity<Role>().HasData(
                new Role
                {
                    Id = -1,
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                },
                new Role
                {
                    Id = -2,
                    Name = "Employee",
                    NormalizedName = "EMPLOYEE",
                },
                new Role
                {
                    Id = -3,
                    Name = "User",
                    NormalizedName = "USER",
                }
            );
        }

        private static void SeedDefaultUserRoles(ModelBuilder builder)
        {
            builder.Entity<UserRole>().HasData(
                new UserRole
                {
                    UserId = -999,
                    RoleId = -1
                },
                new UserRole
                {
                    UserId = -9999,
                    RoleId = -1
                }
            );
        }
    }
}
