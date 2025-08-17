
using AutoMapper;
using FriendHRHub.Application.Repository;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FriendHRHub.Application
{
    public class BaseService
    {
        public readonly IAppRepository _appRepository;
        public readonly IMapper _mapper;
        protected readonly ILogger<BaseService> _logger;

        public BaseService(IAppRepository appRepository, ILogger<BaseService> logger)
        {
            _appRepository = appRepository;
            _logger = logger;
        }
    }
}
