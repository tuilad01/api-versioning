using api_versioning.Models;

namespace api_versioning.Config
{
    public static class InitializationData
    {
        public static IApplicationBuilder UseInitializationData(this IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApiVersioningDbContext>();

                if (!context.Users.Any())
                {
                    context.Users.AddRange(
                        new User { Id = Guid.NewGuid(), Name = "Dat Truong", Email = "dtruongtan@mailto.plus" },
                        new User { Id = Guid.NewGuid(), Name = "Jane Smith", Email = "jane.smith@mailto.plus" }
                    );
                    context.SaveChanges();
                }

                // Seed Roles
                if (!context.Roles.Any())
                {
                    context.Roles.AddRange(
                        new Role { Id = Guid.NewGuid(), Name = "Administrator", Code = "ADMIN" },
                        new Role { Id = Guid.NewGuid(), Name = "User", Code = "USER" }
                    );
                    context.SaveChanges();
                }

                // Seed Permissions
                if (!context.Permissions.Any())
                {
                    context.Permissions.AddRange(
                        new Permission { Id = Guid.NewGuid(), Code = "READ_USER" },
                        new Permission { Id = Guid.NewGuid(), Code = "WRITE_USER" }
                    );
                    context.SaveChanges();
                }
                if (!context.RolePermissions.Any())
                {
                    var adminRole = context.Roles.First(r => r.Code == "ADMIN");
                    var userRole = context.Roles.First(r => r.Code == "USER");
                    var readUserPermission = context.Permissions.First(p => p.Code == "READ_USER");
                    var writeUserPermission = context.Permissions.First(p => p.Code == "WRITE_USER");

                    context.RolePermissions.AddRange(
                            new RolePermission
                            {
                                RoleId = adminRole.Id,
                                PermissionId = readUserPermission.Id
                            },
                            new RolePermission
                            {
                                RoleId = adminRole.Id,
                                PermissionId = writeUserPermission.Id
                            },
                            new RolePermission
                            {
                                RoleId = userRole.Id,
                                PermissionId = readUserPermission.Id
                            }

                        );
                    context.SaveChanges();
                }

                if (!context.UserRoles.Any())
                {
                    var adminRole = context.Roles.FirstOrDefault(r => r.Code == "ADMIN");
                    var user = context.Users.FirstOrDefault(u => u.Email == "dtruongtan@mailto.plus");

                    if (adminRole != null && user != null)
                    {
                        context.UserRoles.Add(
                            new UserRole
                            {
                                UserId = user.Id,
                                RoleId = adminRole.Id
                            }
                        );
                        context.SaveChanges();
                    }
                }

                return app;
            }
        }
    }
}