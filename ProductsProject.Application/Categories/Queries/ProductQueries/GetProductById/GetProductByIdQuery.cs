using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductsProject.Application.Categories.Queries.ProductQueries.GetProductById
{
    public class GetProductByIdQuery : IRequest<GetProductByIdDto>
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
    }
}
