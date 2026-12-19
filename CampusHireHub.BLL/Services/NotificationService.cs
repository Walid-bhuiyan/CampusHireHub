
using CampusHireHub.BLL.DTOs;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories;

namespace CampusHireHub.BLL.Services
{
    public interface INotificationService
    {
        Task<List<NotificationResponseDto>> GetMyNotificationsAsync(
            int userId,
            int page = 1,
            int pageSize = 10,
            bool onlyUnread = false);

        Task<UnreadNotificationCountDto> GetUnreadCountAsync(int userId);

        Task<bool> MarkAsReadAsync(int id, int userId);

        Task<int> MarkAllAsReadAsync(int userId);

        Task<bool> DeleteAsync(int id, int userId);

        Task CreateAsync(
            int userId,
            string type,
            string title,
            string message,
            string? relatedType = null,
            int? relatedId = null);
    }

    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repository;

        public NotificationService(INotificationRepository repository)
        {
            _repository = repository;
        }

        // Get user's notifications with pagination
        public async Task<List<NotificationResponseDto>> GetMyNotificationsAsync(
            int userId,
            int page = 1,
            int pageSize = 10,
            bool onlyUnread = false)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            if (page <= 0)
                throw new ArgumentException("Page must be greater than zero.");

            if (pageSize <= 0 || pageSize > 100)
                throw new ArgumentException("Page size must be between 1 and 100.");

            var notifications = await _repository.GetByUserAsync(
                userId, page, pageSize, onlyUnread);

            return notifications.Select(n => new NotificationResponseDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                RelatedEntityType = n.RelatedEntityType,
                RelatedEntityId = n.RelatedEntityId,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,
                ReadAt = n.ReadAt
            }).ToList();
        }

        // Get unread notification count
        public async Task<UnreadNotificationCountDto> GetUnreadCountAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            var count = await _repository.GetUnreadCountAsync(userId);

            return new UnreadNotificationCountDto
            {
                Count = count
            };
        }

        // Mark one notification as read
        public async Task<bool> MarkAsReadAsync(int id, int userId)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid notification ID.");

            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            return await _repository.MarkAsReadAsync(id, userId);
        }

        // Mark all notifications as read
        public async Task<int> MarkAllAsReadAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            return await _repository.MarkAllAsReadAsync(userId);
        }

        // Delete notification
        public async Task<bool> DeleteAsync(int id, int userId)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid notification ID.");

            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            return await _repository.DeleteAsync(id, userId);
        }

        // Create notification
        public async Task CreateAsync(
            int userId,
            string type,
            string title,
            string message,
            string? relatedType = null,
            int? relatedId = null)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("Notification type is required.");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Notification title is required.");

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Notification message is required.");

            if (relatedId.HasValue && relatedId.Value <= 0)
                throw new ArgumentException("Related entity ID must be greater than zero.");

            if (relatedType != null && string.IsNullOrWhiteSpace(relatedType))
                throw new ArgumentException("Related entity type cannot be empty.");

            var notification = new Notification
            {
                UserId = userId,
                Type = type.Trim(),
                Title = title.Trim(),
                Message = message.Trim(),
                RelatedEntityType = relatedType?.Trim(),
                RelatedEntityId = relatedId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(notification);
        }
    }
}
