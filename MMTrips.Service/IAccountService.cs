using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MMTrips.Model;

namespace MMTrips.Service
{
    public interface IAccountService
    {
        bool Register(RegisterViewModel user);

    }
}
