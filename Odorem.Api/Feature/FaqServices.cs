using AutoMapper;
using Odorem.Api.Feature.Dtos;
using Odorem.Api.Odorem;

namespace Odorem.Api.Feature
{
    public class FaqServices
    {
        private readonly DB_OdoremContext _context;
        private readonly IMapper _mapper;

        public FaqServices(DB_OdoremContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<FAQDto>> ObtenerFaq()
        {
            var resultadoFaq = _context.tbFAQ.OrderBy(x => x.Orden).ToList();
            var faqMap = _mapper.Map<List<FAQDto>>(resultadoFaq);
            return faqMap;
        }
    }
}
