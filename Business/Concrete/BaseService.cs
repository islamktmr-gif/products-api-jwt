using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class BaseService
    {
        protected readonly IMapper ObjectMapper;

        public BaseService(IMapper objectMapper)
        {
            ObjectMapper = objectMapper;
        }
    }
}
