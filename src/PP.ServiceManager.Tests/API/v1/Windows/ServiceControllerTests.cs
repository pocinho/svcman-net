using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using PP.ServiceManager.API.v1.Windows;
using PP.ServiceManager.Core.Exceptions;
using PP.ServiceManager.Core.Interfaces;
using PP.ServiceManager.Core.Models;

namespace PP.ServiceManager.Tests.API.v1.Windows;

public class ServiceControllerTests
{
    private readonly Mock<IServiceManager> _mockManager = new();
    private readonly ServiceController _controller;

    public ServiceControllerTests()
    {
        _controller = new ServiceController(_mockManager.Object);
    }

    [Fact]
    public async Task RestartServiceAsync_ReturnsOk_WhenSuccess()
    {
        // Arrange
        ServiceControlOptions options = new() { ServiceName = "MyService", OperationTimeoutSeconds = 0 };
        ServiceOperationResult result = new() { ServiceName = "MyService", Action = "restart", Status = "Running" };
        _mockManager
            .Setup(m => m.RestartServiceAsync(options, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        IResult apiResult = await _controller.RestartServiceAsync(options, CancellationToken.None);

        // Assert
        Ok<ServiceOperationResult> typedResult = Assert.IsType<Ok<ServiceOperationResult>>(apiResult);
        Assert.Equal(StatusCodes.Status200OK, typedResult.StatusCode);
        Assert.Equal(result, typedResult.Value);
    }

    [Fact]
    public async Task RestartServiceAsync_ReturnsNotFound_WhenServiceMissing()
    {
        // Arrange
        ServiceControlOptions options = new() { ServiceName = "MissingService", OperationTimeoutSeconds = 0 };
        _mockManager
            .Setup(m => m.RestartServiceAsync(options, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ServiceNotFoundException(options.ServiceName));

        // Act
        IResult apiResult = await _controller.RestartServiceAsync(options, CancellationToken.None);

        // Assert
        NotFound<string> typedResult = Assert.IsType<NotFound<string>>(apiResult);
        Assert.Equal(StatusCodes.Status404NotFound, typedResult.StatusCode);
    }

    [Fact]
    public async Task RestartServiceAsync_ReturnsInternalServerError_WhenOtherException()
    {
        // Arrange
        ServiceControlOptions options = new() { ServiceName = "MyService", OperationTimeoutSeconds = 0 };
        _mockManager
            .Setup(m => m.RestartServiceAsync(options, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("permission issue"));

        // Act
        IResult apiResult = await _controller.RestartServiceAsync(options, CancellationToken.None);

        // Assert
        InternalServerError<string> typedResult = Assert.IsType<InternalServerError<string>>(apiResult);
        Assert.Equal(StatusCodes.Status500InternalServerError, typedResult.StatusCode);
    }

    [Fact]
    public async Task StartServiceAsync_ReturnsOk_WhenSuccess()
    {
        // Arrange
        ServiceControlOptions options = new() { ServiceName = "MyService", OperationTimeoutSeconds = 0 };
        ServiceOperationResult result = new() { ServiceName = "MyService", Action = "Start", Status = "Running" };
        _mockManager
            .Setup(m => m.StartServiceAsync(options, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        IResult apiResult = await _controller.StartServiceAsync(options, CancellationToken.None);

        // Assert
        Ok<ServiceOperationResult> typedResult = Assert.IsType<Ok<ServiceOperationResult>>(apiResult);
        Assert.Equal(StatusCodes.Status200OK, typedResult.StatusCode);
        Assert.Equal(result, typedResult.Value);
    }

    [Fact]
    public async Task StartServiceAsync_ReturnsNotFound_WhenServiceMissing()
    {
        // Arrange
        ServiceControlOptions options = new() { ServiceName = "MissingService", OperationTimeoutSeconds = 0 };
        _mockManager
            .Setup(m => m.StartServiceAsync(options, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ServiceNotFoundException(options.ServiceName));

        // Act
        IResult apiResult = await _controller.StartServiceAsync(options, CancellationToken.None);

        // Assert
        NotFound<string> typedResult = Assert.IsType<NotFound<string>>(apiResult);
        Assert.Equal(StatusCodes.Status404NotFound, typedResult.StatusCode);
    }

    [Fact]
    public async Task StartServiceAsync_ReturnsInternalServerError_WhenOtherException()
    {
        // Arrange
        ServiceControlOptions options = new() { ServiceName = "MyService", OperationTimeoutSeconds = 0 };
        _mockManager
            .Setup(m => m.StartServiceAsync(options, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("permission issue"));

        // Act
        IResult apiResult = await _controller.StartServiceAsync(options, CancellationToken.None);

        // Assert
        InternalServerError<string> typedResult = Assert.IsType<InternalServerError<string>>(apiResult);
        Assert.Equal(StatusCodes.Status500InternalServerError, typedResult.StatusCode);
    }

    [Fact]
    public async Task StopServiceAsync_ReturnsOk_WhenSuccess()
    {
        // Arrange
        ServiceControlOptions options = new() { ServiceName = "MyService", OperationTimeoutSeconds = 0 };
        ServiceOperationResult result = new() { ServiceName = "MyService", Action = "Stop", Status = "Running" };
        _mockManager
            .Setup(m => m.StopServiceAsync(options, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        IResult apiResult = await _controller.StopServiceAsync(options, CancellationToken.None);

        // Assert
        Ok<ServiceOperationResult> typedResult = Assert.IsType<Ok<ServiceOperationResult>>(apiResult);
        Assert.Equal(StatusCodes.Status200OK, typedResult.StatusCode);
        Assert.Equal(result, typedResult.Value);
    }

    [Fact]
    public async Task StopServiceAsync_ReturnsNotFound_WhenServiceMissing()
    {
        // Arrange
        ServiceControlOptions options = new() { ServiceName = "MissingService", OperationTimeoutSeconds = 0 };
        _mockManager
            .Setup(m => m.StopServiceAsync(options, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ServiceNotFoundException(options.ServiceName));

        // Act
        IResult apiResult = await _controller.StopServiceAsync(options, CancellationToken.None);

        // Assert
        NotFound<string> typedResult = Assert.IsType<NotFound<string>>(apiResult);
        Assert.Equal(StatusCodes.Status404NotFound, typedResult.StatusCode);
    }

    [Fact]
    public async Task StopServiceAsync_ReturnsInternalServerError_WhenOtherException()
    {
        // Arrange
        ServiceControlOptions options = new() { ServiceName = "MyService", OperationTimeoutSeconds = 0 };
        _mockManager
            .Setup(m => m.StopServiceAsync(options, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("permission issue"));

        // Act
        IResult apiResult = await _controller.StopServiceAsync(options, CancellationToken.None);

        // Assert
        InternalServerError<string> typedResult = Assert.IsType<InternalServerError<string>>(apiResult);
        Assert.Equal(StatusCodes.Status500InternalServerError, typedResult.StatusCode);
    }
}