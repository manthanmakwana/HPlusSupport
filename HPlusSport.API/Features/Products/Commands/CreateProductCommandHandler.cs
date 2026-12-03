using HPlusSport.API.Models;

namespace HPlusSport.API.Features.Products.Commands;

public sealed class CreateProductCommandHandler
{
    private readonly ShopContext _context;

    public CreateProductCommandHandler(ShopContext context)
    {
        _context = context;
    }

    public async Task<Product> Handle(Product product, CancellationToken cancellationToken)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return product;
    }
}
