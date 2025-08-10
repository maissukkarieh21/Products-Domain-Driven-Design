using MediatR;
using ProductsProject.Domain.CategoryAggregate;

namespace ProductsProject.Application.Categories.Commands.ProductCommands.DeleteProduct
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Unit>
    {
        private readonly ICategoryRepository _categoryRepository;

        public DeleteProductCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetAllProductByCategoryIdAsync(request.CategoryId);

            var product = category?.Products?.FirstOrDefault(s => s.Id == request.Id);

            category?.DeleteProduct(request.Id);

            await _categoryRepository.EditCategoryAsync(category);

            return Unit.Value;
        }
    }
}
