
using AutoMapper;
using FriendHRHub.Application.Repository;
using Microsoft.AspNetCore.Mvc;

namespace FriendHRHub.Api.Controllers
{
    public class BaseController : Controller
    {
        protected readonly IMapper _mapper;
        //protected CommonLocalizationService _commonLocalizer;
        protected readonly ICacheProvider _cacheService;
        protected readonly ILogger _logger;

        //public UserBaseModel Account => (UserBaseModel)HttpContext.Items["Account"];

        public BaseController(IMapper mapper)
        {
            _mapper = mapper;
        }

        public BaseController(IMapper mapper, ILogger<BaseController> logger)
        {
            _mapper = mapper;
            _logger = logger;
        }

        //public BaseController(IMapper mapper, ICacheProvider cacheService, CommonLocalizationService commonLocalizer, ILogger<BaseController> logger)
        //{
        //    _mapper = mapper;
        //    _cacheService = cacheService;
        //    _commonLocalizer = commonLocalizer;
        //    _logger = logger;
        //}

        public BaseController(IMapper mapper, ICacheProvider cacheService, ILogger<BaseController> logger)
        {
            _mapper = mapper;
            _cacheService = cacheService;
            _logger = logger;
        }
    }
}
