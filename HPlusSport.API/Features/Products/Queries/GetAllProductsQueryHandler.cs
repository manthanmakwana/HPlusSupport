using HPlusSport.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HPlusSport.API.Features.Products.Queries;

public sealed class GetAllProductsQueryHandler
{
    private readonly ShopContext _context;

    public GetAllProductsQueryHandler(ShopContext context)
    {
        _context = context;
    }

    public Task<Product[]> Handle(CancellationToken cancellationToken)
    {
        return _context.Products.ToArrayAsync(cancellationToken);
    }
}
