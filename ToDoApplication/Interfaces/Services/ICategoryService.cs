using ToDoApplication.Dtos.Categories;

namespace ToDoApplication.Interfaces.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(int userId, CancellationToken cancellationToken = default);

    Task<CategoryDto> GetByIdAsync(int userId, int categoryId, CancellationToken cancellationToken = default);

    Task<CategoryDto> CreateAsync(int userId, CreateCategoryRequest request, CancellationToken cancellationToken = default);

    Task<CategoryDto> UpdateAsync(int userId, int categoryId, UpdateCategoryRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int userId, int categoryId, CancellationToken cancellationToken = default);
}
