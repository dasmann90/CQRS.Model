using CQRS.Model.CQRS.Command;
using CQRS.Model.CQRS.Query;
using Microsoft.AspNetCore.Mvc;

namespace CQRS.Model.Controllers
{
    public class ProductController : Controller
    {
        private readonly CreateProductHandler _createProductHandler;
        private readonly GetAllProductHandler _getAllProductHandler;

        public ProductController(CreateProductHandler createProductHandler, GetAllProductHandler getAllProductHandler)
        {
            _createProductHandler = createProductHandler;
            _getAllProductHandler = getAllProductHandler;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _getAllProductHandler.Handle(new GetAllProductQuery());
            return View(products);
        }
    }
}
