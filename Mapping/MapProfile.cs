using AutoMapper;
using SoruCevapPortali.Models;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Category, CategoryModel>().ReverseMap();

            CreateMap<AppUser, UserModel>()
                .ForMember(dest => dest.Roles, opt => opt.Ignore());

            CreateMap<AppRole, RoleModel>()
                .ForMember(dest => dest.UserCount, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<Question, QuestionModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.UserName : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.UserPhotoUrl, opt => opt.MapFrom(src => src.User != null ? src.User.PhotoUrl : "no-img.png"))
                .ForMember(dest => dest.AnswerCount, opt => opt.MapFrom(src => src.Answers != null ? src.Answers.Count : 0))
                .ForMember(dest => dest.HasAcceptedAnswer, opt => opt.MapFrom(src => src.Answers != null && src.Answers.Any(a => a.IsAccepted)))
                .ReverseMap()
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Answers, opt => opt.Ignore());

            CreateMap<Answer, AnswerModel>()
                .ForMember(dest => dest.QuestionTitle, opt => opt.MapFrom(src => src.Question != null ? src.Question.Title : string.Empty))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.UserName : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.UserPhotoUrl, opt => opt.MapFrom(src => src.User != null ? src.User.PhotoUrl : "no-img.png"))
                .ReverseMap()
                .ForMember(dest => dest.Question, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore());
        }
    }
}
