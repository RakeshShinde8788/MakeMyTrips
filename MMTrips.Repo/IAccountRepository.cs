using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MMTrips.Core;

namespace MMTrips.Repo
{
    public interface IAccountRepository
    {
        bool Register(AspNetUser user, string password);
    }
}
