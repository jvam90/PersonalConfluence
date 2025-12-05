using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Domain.Exceptions
{
    public class BusinessRuleException: Exception
    {
        public BusinessRuleException(string mensagem): base(mensagem)
        {
        }
    }
}
