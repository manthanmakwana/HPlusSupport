using HPlusSport.API.Features.Categories.Queries;
using Microsoft.AspNetCore.Mvc;

namespace HPlusSport.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly GetAllCategoriesQueryHandler _getAllCategories;

        public CategoriesController(GetAllCategoriesQueryHandler getAllCategories)
        {
            _getAllCategories = getAllCategories;
        }

        [HttpGet]
        public async Task<ActionResult> GetCategories(CancellationToken cancellationToken)
        {
            return Ok(await _getAllCategories.Handle(cancellationToken));
        }
    }
}
