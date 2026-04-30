using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;

namespace DevTrackSystem.Data
{
    public static class DbSeeder
    {
        public static async Task SeedDefaultUserAndRoles(IServiceProvider service)
        {
            var userManager = service.GetService<UserManager<ApplicationUser>>();
            var roleManager = service.GetService<RoleManager<IdentityRole>>();

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("Student"))
                await roleManager.CreateAsync(new IdentityRole("Student"));

            var adminEmail = "admin@devtrack.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    Name = "Admin User",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
            else
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(adminUser);
                await userManager.ResetPasswordAsync(adminUser, token, "Admin123!");
            }

            var studentEmail = "student@devtrack.com";
            var studentUser = await userManager.FindByEmailAsync(studentEmail);
            if (studentUser == null)
            {
                studentUser = new ApplicationUser
                {
                    UserName = studentEmail,
                    Email = studentEmail,
                    Name = "Sample Student",
                    EmailConfirmed = true,
                    CompletionPercentage = 15
                };
                await userManager.CreateAsync(studentUser, "Student@123");
                await userManager.AddToRoleAsync(studentUser, "Student");

                // Assign to Backend Track by default
                var context = service.GetService<ApplicationDbContext>();
                var backendTrack = context.Tracks.FirstOrDefault(t => t.Slug == "backend");
                if (backendTrack != null)
                {
                    context.UserTracks.Add(new UserTrack
                    {
                        UserId = studentUser.Id,
                        TrackId = backendTrack.Id,
                        MatchScore = 95
                    });
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}