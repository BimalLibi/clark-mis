using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Pattern.Infrastructure.Core
{
    public interface IAuthenticationHelper
    {
        Guid LoggedInUserID { get; }
        string LoggedInUserName { get; }

        //string BaseURL { get; }
    }
}
