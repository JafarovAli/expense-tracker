using AutoMapper;
using ExpenseTracker.Application.DTOs.Category;
using ExpenseTracker.Application.Exceptions;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Interfaces.Services;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Services;

public class CategoryService(IUnitOfWork unitOfWork,
                             IMapper mapper,
                             ICurrentUserService currentUser) : ICategoryService
{
    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var categories = unitOfWork.Categories.Query()
            .Where(c => c.UserId == currentUser.UserId)
            .ToList();

        return mapper.Map<List<CategoryDto>>(categories);
    }

    public async Task<CategoryDto> GetByIdAsync(Guid id)
    {
        var category = await GetOwnedCategoryAsync(id);
        return mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        var category = mapper.Map<Category>(dto);
        category.UserId = currentUser.UserId;

        await unitOfWork.Categories.AddAsync(category);
        await unitOfWork.SaveChangesAsync();

        return mapper.Map<CategoryDto>(category);
    }

    public async Task UpdateAsync(Guid id, UpdateCategoryDto dto)
    {
        var category = await GetOwnedCategoryAsync(id);

        category.Name = dto.Name;
        category.Type = dto.Type;

        unitOfWork.Categories.Update(category);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var category = await GetOwnedCategoryAsync(id);
        unitOfWork.Categories.Delete(category);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Category> GetOwnedCategoryAsync(Guid id)
    {
        var category = await unitOfWork.Categories.GetByIdAsync(id);

        if (category is null)
            throw new NotFoundException("Kateqoriya tapılmadı.");

        if (category.UserId != currentUser.UserId)
            throw new UnauthorizedAccessException("Bu kateqoriyaya çıxışınız yoxdur.");

        return category;
    }
}