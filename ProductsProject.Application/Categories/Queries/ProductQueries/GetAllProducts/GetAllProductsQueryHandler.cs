using Mapster;
using MediatR;
using ProductsProject.Domain.CategoryAggregate;

namespace ProductsProject.Application.Categories.Queries.ProductQueries.GetAllProducts
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, List<GetAllProductsDto>>
    {
        private readonly ICategoryRepository _categoryRepository;
        public GetAllProductsQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;

            TypeAdapterConfig<Product, GetAllProductsDto>.NewConfig()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.CategoryId, src => src.Category.Id)
                .Map(dest => dest.CategoryName, src => src.Category.Name);
        }

        public async Task<List<GetAllProductsDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetAllProductByCategoryIdAsync(request.CategoryId);

            var products = category.Products;
            return products.Select(product => product.Adapt<GetAllProductsDto>()).ToList();
        }
    }
}
