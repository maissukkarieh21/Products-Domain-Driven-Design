using Mapster;
using MediatR;
using ProductsProject.Application.Categories.Queries.CategoryQueries.GetCategoryById;
using ProductsProject.Application.Categories.Queries.ProductQueries.GetAllProducts;
using ProductsProject.Domain.CategoryAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductsProject.Application.Categories.Queries.ProductQueries.GetProductById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, GetProductByIdDto>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetProductByIdQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;

            TypeAdapterConfig<Product, GetProductByIdDto>.NewConfig()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.CategoryId, src => src.Category.Id)
                .Map(dest => dest.CategoryName, src => src.Category.Name);
        }

        public async Task<GetProductByIdDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetAllProductByCategoryIdAsync(request.CategoryId);

            var product = category?.Products?.FirstOrDefault(s => s.Id == request.Id);

            var productDto = product.Adapt<GetProductByIdDto>();

            return productDto;
        }
    }
}
