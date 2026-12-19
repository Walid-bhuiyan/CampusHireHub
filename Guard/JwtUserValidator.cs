using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace CampusHireHub.Guard
{
    // access token lives 15 min, so if admin blocks or deletes a user
    // we still want to stop him right away. this runs on every authorized request.
    public static class JwtUserValidator
    {
        public static async Task ValidateAsync(TokenValidatedContext context)
        {
            int userId;
            try
            {
                userId = context.Principal!.GetUserId();
            }
            catch
            {
                context.Fail("Invalid token");
                return;
            }

            var userRepo = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
            var user = await userRepo.GetByIdAsync(userId);

            if (user == null || user.IsDeleted)
            {
                context.Fail("Account not found");
            }
            else if (user.IsBlocked)
            {
                context.Fail("Your account has been blocked by admin");
            }
        }
    }
}
