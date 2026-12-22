using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Hubs;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.Services;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize(Roles = "Admin,Moderator")]
    public class AdminController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly AdminNotificationService _notificationService;
        private readonly IMapper _mapper;

        public AdminController(
            QuestionRepository questionRepository,
            AnswerRepository answerRepository,
            CategoryRepository categoryRepository,
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            AdminNotificationService notificationService,
            IMapper mapper)
        {
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _categoryRepository = categoryRepository;
            _userManager = userManager;
            _roleManager = roleManager;
            _notificationService = notificationService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var questions = await _questionRepository.GetAllWithDetailsAsync();
            var answers = await _answerRepository.GetAllAsync();
            var categories = await _categoryRepository.GetAllAsync();
            var userCount = await _userManager.Users.CountAsync();
            var roleCount = await _roleManager.Roles.CountAsync();

            ViewBag.QuestionCount = questions.Count;
            ViewBag.AnswerCount = answers.Count;
            ViewBag.CategoryCount = categories.Count;
            ViewBag.UserCount = userCount;
            ViewBag.RoleCount = roleCount;
            ViewBag.OnlineCount = AdminHub.GetOnlineCount();
            ViewBag.RecentActivities = _notificationService.GetRecentActivities();

            var recentQuestions = _mapper.Map<List<QuestionModel>>(questions.Take(7).ToList());
            return View(recentQuestions);
        }
    }
}
