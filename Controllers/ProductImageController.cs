using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using p48_lessons_asp.Data;
using p48_lessons_asp.Data.Entity;
using p48_lessons_asp.DTO.Product;
using p48_lessons_asp.Models.ProductRequestModels;
using p48_lessons_asp.Services.FluentValidation;

namespace p48_lessons_asp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImageController : ControllerBase
    {
        private readonly ILogger<CategoryController> _logger;
        private readonly DataContext _dataContext;
        private readonly IMapper _mapper;
        IValidator<CreateProductImageModel> _createProductImageValidator;
        public ProductImageController(
            IMapper mapper,
            DataContext dataContext,
            IValidator<CreateProductImageModel> createProductImageValidator,
            ILogger<CategoryController> logger)
        {
            _dataContext = dataContext;
            _createProductImageValidator = createProductImageValidator;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetProductImages()
        {
            try
            {
                var productImages = await _dataContext
                .ProductImages
                .Include(pi=>pi.Product)
                .ProjectTo<ProductImageDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

                if (productImages == null || productImages.Count == 0)
                {
                    return new ObjectResult(new
                    {
                        StatusCode = 404,
                        Message = "Product Images not found",
                        Data = (object)null!
                    })
                    { StatusCode = 404 };
                }
                return new ObjectResult(new
                {
                    StatusCode = 200,
                    Message = "Ok",
                    Count = productImages.Count,
                    Data = productImages
                })
                { StatusCode = 200 };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogError($"Database Error: {ex.Message}", ex);
                return new ObjectResult(new
                {
                    StatusCode = 503,
                    Message = "Service Unavailable",
                    Data = (object)null!
                })
                { StatusCode = 503 };
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateProductImageModel model)
        {

            var validations = await _createProductImageValidator.GetErrorsAsync(model);

            if (validations != null)
            {
                _logger.LogWarning("User failed validation while create new product image");
                return new ObjectResult(validations) { StatusCode = 400 };
            }

            var count = await _dataContext.ProductImages.Where(pi => pi.ProductId == model.ProductId).CountAsync();

            ProductImage productImage = new()
            {
                ProductId = model.ProductId,
                Url = model.Image.FileName,
                Order = count + 1
            };
            try
            {
                await _dataContext.ProductImages.AddAsync(productImage);
                await _dataContext.SaveChangesAsync();
                _logger.LogInformation("Succesfully create new product image: {id}", productImage.Id);
                return new ObjectResult(new
                {
                    StatusCode = 201,
                    Message = "Created",
                    Data = _mapper.Map<ProductImageDto>(productImage)
                }){StatusCode = 201};
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning("Failed create new product image by reason: {reason}", ex.Message);
                return new ObjectResult(new
                {
                    StatusCode = 500,
                    Message = "See server logs",
                    Data = (object)null!
                })
                { StatusCode = 500 };
            }
        }
    }
}
