using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;

        public AdminController(
            QuestionRepository questionRepository,
            AnswerRepository answerRepository,
            CategoryRepository categoryRepository,
            UserRepository userRepository,
            IMapper mapper)
        {
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var questions = await _questionRepository.GetAllWithDetailsAsync();
            var answers = await _answerRepository.GetAllAsync();
            var categories = await _categoryRepository.GetAllAsync();
            var users = await _userRepository.GetAllAsync();

            ViewBag.QuestionCount = questions.Count;
            ViewBag.AnswerCount = answers.Count;
            ViewBag.CategoryCount = categories.Count;
            ViewBag.UserCount = users.Count;

            var recentQuestions = _mapper.Map<List<QuestionModel>>(questions.Take(5).ToList());
            return View(recentQuestions);
        }
    }
}
