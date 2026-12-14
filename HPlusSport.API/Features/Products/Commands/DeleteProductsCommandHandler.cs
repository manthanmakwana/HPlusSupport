using HPlusSport.API.Models;

namespace HPlusSport.API.Features.Products.Commands;

public sealed class DeleteProductsCommandHandler
{
    private readonly ShopContext _context;

    public DeleteProductsCommandHandler(ShopContext context)
    {
        _context = context;
    }

    public async Task<List<Product>?> Handle(IEnumerable<int> ids, CancellationToken cancellationToken)
    {
        var products = new List<Product>();
        foreach (var id in ids)
        {
            var product = await _context.Products.FindAsync([id], cancellationToken);
            if (product is null)
            {
                return null;
            }

            products.Add(product);
        }

        _context.Products.RemoveRange(products);
        await _context.SaveChangesAsync(cancellationToken);

        return products;
    }
}

