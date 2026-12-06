using System.Globalization;
using HPlusSport.API.Features.Products.Commands;
using HPlusSport.API.Features.Products.Queries;
using HPlusSport.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace HPlusSport.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly GetAllProductsQueryHandler _getAllProducts;
        private readonly GetProductByIdQueryHandler _getProductById;
        private readonly GetAvailableProductsQueryHandler _getAvailableProducts;
        private readonly CreateProductCommandHandler _createProduct;
        private readonly UpdateProductCommandHandler _updateProduct;
        private readonly DeleteProductsCommandHandler _deleteProducts;

        public ProductsController(
            GetAllProductsQueryHandler getAllProducts,
            GetProductByIdQueryHandler getProductById,
            GetAvailableProductsQueryHandler getAvailableProducts,
            CreateProductCommandHandler createProduct,
            UpdateProductCommandHandler updateProduct,
            DeleteProductsCommandHandler deleteProducts)
        {
            _getAllProducts = getAllProducts;
            _getProductById = getProductById;
            _getAvailableProducts = getAvailableProducts;
            _createProduct = createProduct;
            _updateProduct = updateProduct;
            _deleteProducts = deleteProducts;
        }

        [HttpGet]
        public async Task<ActionResult> GetAllProducts(CancellationToken cancellationToken)
        {
            return Ok(await _getAllProducts.Handle(cancellationToken));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetProduct(int id, CancellationToken cancellationToken)
        {
            var product = await _getProductById.Handle(id, cancellationToken);
            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<Product>>> GetAvailableProducts(CancellationToken cancellationToken)
        {
            return Ok(await _getAvailableProducts.Handle(cancellationToken));
        }

        [HttpPost]
        public async Task<ActionResult> PostProduct(Product product, CancellationToken cancellationToken)
        {
            product = await _createProduct.Handle(product, cancellationToken);

            return CreatedAtAction(
                nameof(GetProduct),
                new { id = product.Id },
                product);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> PutProduct(int id, Product product, CancellationToken cancellationToken)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }

            if (!await _updateProduct.Handle(id, product, cancellationToken))
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(int id, CancellationToken cancellationToken)
        {
            var products = await _deleteProducts.Handle([id], cancellationToken);
            if (products == null)
            {
                return NotFound();
            }

            return Ok(products[0]);
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteMultiple([FromQuery(Name = "ids")] string[]? queryIds, CancellationToken cancellationToken)
        {
            var ids = new List<int>();
            foreach (var queryId in queryIds ?? [])
            {
                foreach (var value in queryId.Split(',', StringSplitOptions.TrimEntries))
                {
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                    {
                        return BadRequest("Each id must be a valid integer.");
                    }

                    ids.Add(id);
                }
            }

            var products = await _deleteProducts.Handle(ids, cancellationToken);
            if (products == null)
            {
                return NotFound();
            }

            return Ok(products);
        }
    }
}