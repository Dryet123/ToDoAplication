using ToDoApplication.Dtos.Categories;
using ToDoApplication.Entities;
using ToDoApplication.Exceptions;
using ToDoApplication.Interfaces.Repositories;
using ToDoApplication.Interfaces.Services;

namespace ToDoApplication.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ITodoTaskRepository _taskRepository;

    public CategoryService(ICategoryRepository categoryRepository, ITodoTaskRepository taskRepository)
    {
        _categoryRepository = categoryRepository;
        _taskRepository = taskRepository;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(int userId, CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetByUserAsync(userId, cancellationToken);

        return categories.Select(MapToDto).ToList();
    }

    public async Task<CategoryDto> GetByIdAsync(int userId, int categoryId, CancellationToken cancellationToken = default)
    {
        var category = await GetCategoryOrThrowAsync(userId, categoryId, cancellationToken);

        return MapToDto(category);
    }

    public async Task<CategoryDto> CreateAsync(int userId, CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();

        if (await _categoryRepository.NameExistsForUserAsync(userId, name, null, cancellationToken))
        {
            throw new ConflictException($"Category '{name}' already exists.");
        }

        var category = new Category
        {
            Name = name,
            Description = request.Description,
            Color = request.Color,
            UserId = userId
        };

        await _categoryRepository.AddAsync(category, cancellationToken);

        return MapToDto(category);
    }

    public async Task<CategoryDto> UpdateAsync(int userId, int categoryId, UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = await GetCategoryOrThrowAsync(userId, categoryId, cancellationToken);

        var name = request.Name.Trim();

        if (await _categoryRepository.NameExistsForUserAsync(userId, name, categoryId, cancellationToken))
        {
            throw new ConflictException($"Category '{name}' already exists.");
        }

        category.Name = name;
        category.Description = request.Description;
        category.Color = request.Color;

        await _categoryRepository.UpdateAsync(category, cancellationToken);

        return MapToDto(category);
    }

    public async Task DeleteAsync(int userId, int categoryId, CancellationToken cancellationToken = default)
    {
        var category = await GetCategoryOrThrowAsync(userId, categoryId, cancellationToken);

        await _taskRepository.DetachFromCategoryAsync(userId, categoryId, cancellationToken);
        await _categoryRepository.DeleteAsync(category, cancellationToken);
    }

    private async Task<Category> GetCategoryOrThrowAsync(int userId, int categoryId, CancellationToken cancellationToken)
    {
        return await _categoryRepository.GetByIdForUserAsync(categoryId, userId, cancellationToken)
               ?? throw new NotFoundException($"Category with id {categoryId} was not found.");
    }

    private static CategoryDto MapToDto(Category category)
    {
        return new CategoryDto(category.Id, category.Name, category.Description, category.Color, category.CreatedAt);
    }
}
