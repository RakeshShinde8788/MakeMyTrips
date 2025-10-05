using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MMTrips.Core;
using MMTrips.Model;
using MMTrips.Repo;

namespace MMTrips.Service
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IMapper _mapper;

        public AccountService(IAccountRepository accountRepository , IMapper mapper)
        {
            _accountRepository = accountRepository;
            _mapper = mapper;
        }

        public bool Register(RegisterViewModel user)
        {
            return _accountRepository.Register(_mapper.Map<AspNetUser>(user), user.Password);
        }
    }
}
