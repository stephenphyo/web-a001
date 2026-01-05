using System;
using Catalog.Application.Interfaces;
using Catalog.Domain.Entities;
using Catalog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    /*** Properties ***/
    private readonly CatalogDbContext _db;

    /*** Constructor ***/
    public ProductRepository(CatalogDbContext db)
    {
        _db = db;
    }

    /*** Methods ***/
    public Task AddAsync(Product product, CancellationToken ct)
    {
        return _db.Products.AddAsync(product, ct).AsTask();
    }

    public Task<Product?> GetByIdAsync(Guid productId, CancellationToken ct)
    {
        return _db.Products.FirstOrDefaultAsync(product => product.ProductId == productId, ct);
    }
}
