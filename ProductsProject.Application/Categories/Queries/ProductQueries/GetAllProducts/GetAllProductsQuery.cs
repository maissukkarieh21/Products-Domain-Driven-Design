using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductsProject.Application.Categories.Queries.ProductQueries.GetAllProducts
{
    public record GetAllProductsQuery : IRequest<List<GetAllProductsDto>>
    {
        public int CategoryId { get; set; }
    }
}
