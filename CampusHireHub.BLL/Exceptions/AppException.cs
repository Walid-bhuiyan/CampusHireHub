namespace CampusHireHub.BLL.Exceptions
{
    // services throw this when a rule is broken, the middleware in Guard turns it into a proper response
    public class AppException : Exception
    {
        public int StatusCode { get; }

        public AppException(int statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }

        public static AppException BadRequest(string message) => new AppException(400, message);
        public static AppException Unauthorized(string message) => new AppException(401, message);
        public static AppException Forbidden(string message) => new AppException(403, message);
        public static AppException NotFound(string message) => new AppException(404, message);
        public static AppException Conflict(string message) => new AppException(409, message);
        public static AppException TooManyRequests(string message) => new AppException(429, message);
    }
}
