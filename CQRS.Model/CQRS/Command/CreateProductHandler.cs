using CQRS.Model.Data;
using CQRS.Model.Models;

namespace CQRS.Model.CQRS.Command
{
    public class CreateProductHandler
    {
        public readonly AppDbContext _appDbConetext;

        public CreateProductHandler(AppDbContext appDbContext)
        {
            this._appDbConetext = appDbContext;
        }

        public async Task Handle(CreateProductCommand command)
        {
            var product = new ProductModel
            {
                Name = command.Name,
                Description = command.Description

            };

            _appDbConetext.Product.Add(product);
            await _appDbConetext.SaveChangesAsync();      
        }
    }
}
