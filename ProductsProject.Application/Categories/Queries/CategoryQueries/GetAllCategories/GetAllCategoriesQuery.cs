using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductsProject.Application.Categories.Queries.CategoryQueries.GetAllCategories
{
    public record GetAllCategoriesQuery : IRequest<List<GetAllCategoriesDto>>;
}
