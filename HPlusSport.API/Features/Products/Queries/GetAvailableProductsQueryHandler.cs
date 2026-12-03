using HPlusSport.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HPlusSport.API.Features.Products.Queries;

public sealed class GetAvailableProductsQueryHandler
{
    private readonly ShopContext _context;

    public GetAvailableProductsQueryHandler(ShopContext context)
    {
        _context = context;
    }

    public Task<Product[]> Handle(CancellationToken cancellationToken)
    {
        return _context.Products
            .Where(product => product.IsAvailable)
            .ToArrayAsync(cancellationToken);
    }
}
