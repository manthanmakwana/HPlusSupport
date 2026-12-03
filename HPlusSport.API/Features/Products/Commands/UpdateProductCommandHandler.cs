using HPlusSport.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HPlusSport.API.Features.Products.Commands;

public sealed class UpdateProductCommandHandler
{
    private readonly ShopContext _context;

    public UpdateProductCommandHandler(ShopContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(int id, Product product, CancellationToken cancellationToken)
    {
        _context.Entry(product).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Products.AnyAsync(existingProduct => existingProduct.Id == id, cancellationToken))
            {
                return false;
            }

            throw;
        }

        return true;
    }
}
