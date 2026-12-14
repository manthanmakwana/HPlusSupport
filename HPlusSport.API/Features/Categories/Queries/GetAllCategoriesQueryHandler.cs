using HPlusSport.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HPlusSport.API.Features.Categories.Queries;

public sealed class GetAllCategoriesQueryHandler
{
    private readonly ShopContext _context;

    public GetAllCategoriesQueryHandler(ShopContext context)
    {
        _context = context;
    }

    public Task<CategoryListItem[]> Handle(CancellationToken cancellationToken)
    {
        return _context.Categories
            .Select(category => new CategoryListItem(category.Id, category.Name))
            .ToArrayAsync(cancellationToken);
    }
}

public sealed record CategoryListItem(int Id, string Name);
