using Arcanic.Repository.Abstractions;
using CleanArchitecture.Application.UnitTests.Support;
using CleanArchitecture.Application.UseCases.Products.Create;
using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.UnitTests.UseCases.Products.Create;

/// <summary>Creating a product.</summary>
public sealed class CreateProductCommandHandlerTests
{
    private readonly IProductRepository _productRepository = Substitute.For<IProductRepository>();
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        _unitOfWork = UnitOfWorkFactory.With(_productRepository);
        _handler = new CreateProductCommandHandler(_unitOfWork);
    }

    /// <summary>A new SKU: the product is staged, saved once, and its id returned.</summary>
    [Fact]
    public async Task NewSku_SavesProductAndReturnsItsId()
    {
        // Arrange
        _productRepository.SkuExistsAsync("KB-001", Arg.Any<CancellationToken>()).Returns(false);

        // Act
        var result = await _handler.HandleAsync(new CreateProductCommand("Keyboard", "kb-001", 49.90m), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        await _productRepository.Received(1).AddAsync(Arg.Is<Product>(product => product.Id == result.Value && product.Sku == "KB-001"), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>A SKU already in use is a conflict, and nothing is saved.</summary>
    [Fact]
    public async Task SkuTaken_ReturnsDuplicateSku()
    {
        // Arrange
        _productRepository.SkuExistsAsync("KB-001", Arg.Any<CancellationToken>()).Returns(true);

        // Act
        var result = await _handler.HandleAsync(new CreateProductCommand("Keyboard", "KB-001", 49.90m), CancellationToken.None);

        // Assert
        Assert.Equal("Product.DuplicateSku", result.Error.Code);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>A domain rule broken (here the price) is returned as is, and nothing is saved.</summary>
    [Fact]
    public async Task InvalidPrice_ReturnsInvalidPrice()
    {
        // Act
        var result = await _handler.HandleAsync(new CreateProductCommand("Keyboard", "KB-001", 0m), CancellationToken.None);

        // Assert
        Assert.Equal(ProductErrors.InvalidPrice, result.Error);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
