using System;
using System.Reflection.Metadata.Ecma335;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using p48_lessons_asp.Data;

namespace p48_lessons_asp.Models.ProductRequestModels;

public class CreateProductImageModel
{
    public Guid ProductId {get;set;}
    public IFormFile? Image {get;set;}
}

public class CreateProductImageValidator : AbstractValidator<CreateProductImageModel>
{
    private readonly DataContext _dataContext;
    public CreateProductImageValidator(DataContext dataContext)
    {
        _dataContext = dataContext;

        RuleFor(m => m.ProductId).NotEmpty().WithMessage("Product Id must be included").
        MustAsync(async (productId, token) =>
        {
            var product = await _dataContext.Products.FirstOrDefaultAsync(p => p.Id == productId);
            return product is not null;
        }).WithMessage("Product not found.");

        RuleFor(m => m.Image).NotNull().WithMessage("Iamge must be included").Must(i => i.Length <= 5*(1024^2)).WithMessage("Image size must be less or equal to 5 MB");
    }
}
