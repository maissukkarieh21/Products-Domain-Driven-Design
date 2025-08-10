using MediatR;
using ProductsProject.Domain.CategoryAggregate;


namespace ProductsProject.Application.Categories.Commands.CategoryCommands.DeleteCategory
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Unit>
    {
        private readonly ICategoryRepository _categoryRepository;
        public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;

        }
        public async Task<Unit> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var existingCategory = await _categoryRepository.GetCategoryByIdAsync(request.Id);
            existingCategory.DeleteCategory(request.Id);
            await _categoryRepository.DeleteCategoryAsync(existingCategory);
            return Unit.Value;
        }
    }
}
