using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Bll.Delegates
{
    public class ErrorHandlerDelegate
    {
        public delegate void ErrorHandler(Exception ex, string context);
    }
}
