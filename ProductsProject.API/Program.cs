using Microsoft.EntityFrameworkCore;
using Mapster;
using ProductsProject.Infrastructure.DataAccess;
using ProductsProject.Domain.CategoryAggregate;
using ProductsProject.Infrastructure.Repositories;
using MediatR;
using ProductsProject.Application.Categories.Commands.CategoryCommands.DeleteCategory;
using ProductsProject.Application.Categories.Commands.CategoryCommands.CreateCategory;
using ProductsProject.Application.Categories.Commands.CategoryCommands.UpdateCategory;
using ProductsProject.Application.Categories.Queries.CategoryQueries.GetAllCategories;
using System.Reflection;
using MapsterMapper;
using ProductsProject.Application.Categories.Queries.CategoryQueries.GetCategoryById;
using ProductsProject.Application.Categories.Commands.ProductCommands.CreateProduct;
using ProductsProject.Application.Categories.Commands.ProductCommands.DeleteProduct;
using ProductsProject.Application.Categories.Commands.ProductCommands.UpdateProduct;
using ProductsProject.Application.Categories.Queries.ProductQueries.GetAllProducts;
using ProductsProject.Application.Categories.Queries.ProductQueries.GetProductById;
using Microsoft.Extensions.Configuration;
using ProductsProject.Infrastructure.Interceptors;
using Microsoft.EntityFrameworkCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddMapster();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
});


builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

builder.Services.AddTransient<IRequestHandler<DeleteCategoryCommand, Unit>, DeleteCategoryCommandHandler>();
builder.Services.AddTransient<IRequestHandler<CreateCategoryCommand, Unit>, CreateCategoryCommandHandler>();
builder.Services.AddTransient<IRequestHandler<UpdateCategoryCommand, Unit>, UpdateCategoryCommandHandler>();
builder.Services.AddTransient<IRequestHandler<GetAllCategoriesQuery, List<GetAllCategoriesDto>>, GetAllCategoriesQueryHandler>();
builder.Services.AddTransient<IRequestHandler<GetCategoryByIdQuery, GetCategoryByIdDto>, GetCategoryByIdQueryHandler>();

builder.Services.AddTransient<IRequestHandler<CreateProductCommand, Unit>, CreateProductCommandHandler>();
builder.Services.AddTransient<IRequestHandler<DeleteProductCommand, Unit>, DeleteProductCommandHandler>();
builder.Services.AddTransient<IRequestHandler<UpdateProductCommand, Unit>, UpdateProductCommandHandler>();
builder.Services.AddTransient<IRequestHandler<GetAllProductsQuery, List<GetAllProductsDto>>, GetAllProductsQueryHandler>();
builder.Services.AddTransient<IRequestHandler<GetProductByIdQuery, GetProductByIdDto>, GetProductByIdQueryHandler>();

//builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DBConnectionString")));
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DBConnectionString"));

    // Register the connection interceptor
    options.AddInterceptors(new ConnectionInterceptor());
    options.AddInterceptors(new CommandInterceptor()); 
    options.AddInterceptors(new StatusChangeInterceptor());
});

var config = TypeAdapterConfig.GlobalSettings;

config.Scan(Assembly.GetExecutingAssembly());

builder.Services.AddSingleton(config);

builder.Services.AddScoped<IMapper, ServiceMapper>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
