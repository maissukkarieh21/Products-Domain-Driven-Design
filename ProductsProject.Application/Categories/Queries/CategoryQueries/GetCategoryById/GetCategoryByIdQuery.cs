using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductsProject.Application.Categories.Queries.CategoryQueries.GetCategoryById
{
    public class GetCategoryByIdQuery : IRequest<GetCategoryByIdDto>
    {
        public int Id { get; set; }
    }
}
