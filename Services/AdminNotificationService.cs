using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Hubs;
using SoruCevapPortali.Models;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Services
{
    public class AdminActivityItem
    {
        public string Type { get; set; } = "primary";
        public string Icon { get; set; } = "fa-bell";
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Time { get; set; } = DateTime.Now.ToString("HH:mm:ss");
    }

    public class AdminNotificationService
    {
        private static readonly ConcurrentQueue<AdminActivityItem> RecentActivities = new();
        private readonly IHubContext<AdminHub> _hubContext;
        private readonly AppDbContext _context;

        public AdminNotificationService(IHubContext<AdminHub> hubContext, AppDbContext context)
        {
            _hubContext = hubContext;
            _context = context;
        }

        public List<AdminActivityItem> GetRecentActivities()
        {
            return RecentActivities.Reverse().Take(12).ToList();
        }

        public async Task BroadcastStatsAsync()
        {
            var stats = new
            {
                questionCount = await _context.Questions.CountAsync(),
                answerCount = await _context.Answers.CountAsync(),
                categoryCount = await _context.Categories.CountAsync(),
                userCount = await _context.Users.CountAsync(),
                roleCount = await _context.Roles.CountAsync(),
                onlineCount = AdminHub.GetOnlineCount()
            };

            await _hubContext.Clients.Group("Admins").SendAsync("UpdateStats", stats);
        }

        public async Task NotifyActivityAsync(string type, string icon, string title, string message, bool updateStats = true)
        {
            var item = new AdminActivityItem
            {
                Type = type,
                Icon = icon,
                Title = title,
                Message = message,
                Time = DateTime.Now.ToString("HH:mm:ss")
            };

            RecentActivities.Enqueue(item);
            while (RecentActivities.Count > 25)
            {
                RecentActivities.TryDequeue(out _);
            }

            await _hubContext.Clients.Group("Admins").SendAsync("ReceiveActivity", new
            {
                type = item.Type,
                icon = item.Icon,
                title = item.Title,
                message = item.Message,
                time = item.Time
            });

            if (updateStats)
            {
                await BroadcastStatsAsync();
            }
        }

        public async Task NotifyNewQuestionAsync(QuestionModel question)
        {
            await _hubContext.Clients.Group("Admins").SendAsync("QuestionAdded", new
            {
                id = question.Id,
                title = question.Title,
                categoryName = question.CategoryName ?? string.Empty,
                userName = question.UserName ?? string.Empty,
                answerCount = question.AnswerCount
            });

            await NotifyActivityAsync(
                "primary",
                "fa-question-circle",
                "Yeni Soru Eklendi",
                $"{question.UserName} yeni bir soru sordu: \"{question.Title}\"");
        }
    }
}
