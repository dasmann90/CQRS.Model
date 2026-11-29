using CQRS.Model.Data;
using CQRS.Model.Models;

namespace CQRS.Model.CQRS.Query
{
    public class GetAllProductHandler
    {
        private readonly AppDbContext _appDbContext;

        public GetAllProductHandler(AppDbContext appDbContext)
        {
            this._appDbContext = appDbContext;
        }

        public async Task<List<ProductModel>> Handle(GetAllProductQuery query)
        {
          return  await Task.FromResult(_appDbContext.Product.ToList());
        }
    }
}
