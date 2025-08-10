using Mapster;
using MapsterMapper;
using MediatR;
using ProductsProject.Domain.CategoryAggregate;

namespace ProductsProject.Application.Categories.Queries.CategoryQueries.GetAllCategories
{
    public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, List<GetAllCategoriesDto>>
    {
        private readonly ICategoryRepository _categoryRepository;
        

        public GetAllCategoriesQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;

            TypeAdapterConfig<Category, GetAllCategoriesDto>.NewConfig()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.Name, src => src.Name);
        }

        public async Task<List<GetAllCategoriesDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAlCategoriesAsync();
            return categories.Select(category => category.Adapt<GetAllCategoriesDto>()).ToList();
        }
    }
}
