using Mapster;
using MapsterMapper;
using MediatR;
using ProductsProject.Application.Categories.Queries.CategoryQueries.GetAllCategories;
using ProductsProject.Domain.CategoryAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductsProject.Application.Categories.Queries.CategoryQueries.GetCategoryById
{
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, GetCategoryByIdDto>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryByIdQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;

            TypeAdapterConfig<Category, GetCategoryByIdDto>.NewConfig()
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest, src => src.Products);
        }
        public async Task<GetCategoryByIdDto> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var categoryId = request.Id;
            var category = await _categoryRepository.GetCategoryByIdAsync(categoryId);
            if (category != null)
            {
                var categoryDto = category.Adapt<GetCategoryByIdDto>();

                return categoryDto;
            }
            return null;
        }
    }
}
