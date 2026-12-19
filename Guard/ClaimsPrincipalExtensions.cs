using System.Security.Claims;
using CampusHireHub.BLL.Exceptions;

namespace CampusHireHub.Guard
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal user)
        {
            string? id = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(id, out int userId))
            {
                throw AppException.Unauthorized("Invalid token");
            }
            return userId;
        }
    }
}
