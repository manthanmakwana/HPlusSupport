using HPlusSport.API.Models;

namespace HPlusSport.API.Features.Products.Queries;

public sealed class GetProductByIdQueryHandler
{
    private readonly ShopContext _context;

    public GetProductByIdQueryHandler(ShopContext context)
    {
        _context = context;
    }

    public ValueTask<Product?> Handle(int id, CancellationToken cancellationToken)
    {
        return _context.Products.FindAsync([id], cancellationToken);
    }
}
