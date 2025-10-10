using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Module.Images;
using Moq;

namespace technical_test_backend.Tests.Images.Infrastructure;

[TestFixture]
public class BuketLocalServiceTests
{
    private BuketLocalService _service = null!;
    private string _testImageFolder = null!;
    private string _bucket = "wwwroot";
    private string _folder = "images-test";

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _service = new BuketLocalService(_bucket, _folder);
        _testImageFolder = Path.Combine(Directory.GetCurrentDirectory(), _bucket, _folder);
    }

    [TearDown] 
    public void TearDown()
    {
        if (Directory.Exists(_bucket))
        {
            Directory.Delete(_bucket, true);
        }
    }

    [Test]
    public async Task Save_WithValidFile_ShouldSaveFileAndReturnPath()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        var fileName = "test.jpg";
        var content = "fake image content";
        var ms = new MemoryStream();
        var writer = new StreamWriter(ms);
        writer.Write(content);
        writer.Flush();
        ms.Position = 0;

        fileMock.Setup(f => f.FileName).Returns(fileName);
        fileMock.Setup(f => f.Length).Returns(ms.Length);
        fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .Returns((Stream stream, CancellationToken token) =>
            {
                ms.Position = 0;
                return ms.CopyToAsync(stream, token);
            });

        // Act
        var result = await _service.Save(fileMock.Object);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().StartWith("/images-test/");
        result.Should().EndWith(".jpg");
    }

    [Test]
    public async Task Save_WithPngFile_ShouldSaveFileWithPngExtension()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        var fileName = "photo.png";
        var content = "fake png content";
        var ms = new MemoryStream();
        var writer = new StreamWriter(ms);
        writer.Write(content);
        writer.Flush();
        ms.Position = 0;

        fileMock.Setup(f => f.FileName).Returns(fileName);
        fileMock.Setup(f => f.Length).Returns(ms.Length);
        fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .Returns((Stream stream, CancellationToken token) =>
            {
                ms.Position = 0;
                return ms.CopyToAsync(stream, token);
            });

        // Act
        var result = await _service.Save(fileMock.Object);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().StartWith("/images-test/");
        result.Should().EndWith(".png");
    }

    [Test]
    public async Task Save_WithNullFile_ShouldThrowArgumentException()
    {
        // Arrange
        IFormFile? nullFile = null;

        // Act
        Func<Task> act = async () => await _service.Save(nullFile!);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Archivo no válido");
    }

    [Test]
    public async Task Save_WithEmptyFile_ShouldThrowArgumentException()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("empty.jpg");
        fileMock.Setup(f => f.Length).Returns(0);

        // Act
        Func<Task> act = async () => await _service.Save(fileMock.Object);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Archivo no válido");
    }

    [Test]
    public async Task Save_MultipleFiles_ShouldGenerateUniqueFileNames()
    {
        // Arrange
        var fileMock1 = new Mock<IFormFile>();
        var fileMock2 = new Mock<IFormFile>();
        var content = "test content";
        var ms1 = new MemoryStream();
        var ms2 = new MemoryStream();
        var writer1 = new StreamWriter(ms1);
        var writer2 = new StreamWriter(ms2);
        writer1.Write(content);
        writer1.Flush();
        ms1.Position = 0;
        writer2.Write(content);
        writer2.Flush();
        ms2.Position = 0;

        fileMock1.Setup(f => f.FileName).Returns("test1.jpg");
        fileMock1.Setup(f => f.Length).Returns(ms1.Length);
        fileMock1.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .Returns((Stream stream, CancellationToken token) =>
            {
                ms1.Position = 0;
                return ms1.CopyToAsync(stream, token);
            });

        fileMock2.Setup(f => f.FileName).Returns("test2.jpg");
        fileMock2.Setup(f => f.Length).Returns(ms2.Length);
        fileMock2.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .Returns((Stream stream, CancellationToken token) =>
            {
                ms2.Position = 0;
                return ms2.CopyToAsync(stream, token);
            });

        // Act
        var result1 = await _service.Save(fileMock1.Object);
        var result2 = await _service.Save(fileMock2.Object);

        // Assert
        result1.Should().NotBeNullOrEmpty();
        result2.Should().NotBeNullOrEmpty();
        result1.Should().NotBe(result2);
        result1.Should().StartWith("/images-test/");
        result2.Should().StartWith("/images-test/");
    }

    [Test]
    public async Task Save_WithDifferentExtensions_ShouldPreserveExtension()
    {
        // Arrange
        var extensions = new[] { ".jpg", ".png", ".gif", ".webp" };
        var results = new List<string>();

        foreach (var ext in extensions)
        {
            var fileMock = new Mock<IFormFile>();
            var content = "test content";
            var ms = new MemoryStream();
            var writer = new StreamWriter(ms);
            writer.Write(content);
            writer.Flush();
            ms.Position = 0;

            fileMock.Setup(f => f.FileName).Returns($"test{ext}");
            fileMock.Setup(f => f.Length).Returns(ms.Length);
            fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                .Returns((Stream stream, CancellationToken token) =>
                {
                    ms.Position = 0;
                    return ms.CopyToAsync(stream, token);
                });

            // Act
            var result = await _service.Save(fileMock.Object);
            results.Add(result);

            // Assert
            result.Should().EndWith(ext);
        }

        results.Should().HaveCount(4);
        results.Should().OnlyHaveUniqueItems();
    }

    [Test]
    public async Task Delete_WithValidPath_ShouldDeleteFile()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        var fileName = "test.jpg";
        var content = "fake image content";
        var ms = new MemoryStream();
        var writer = new StreamWriter(ms);
        writer.Write(content);
        writer.Flush();
        ms.Position = 0;

        fileMock.Setup(f => f.FileName).Returns(fileName);
        fileMock.Setup(f => f.Length).Returns(ms.Length);
        fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .Returns((Stream stream, CancellationToken token) =>
            {
                ms.Position = 0;
                return ms.CopyToAsync(stream, token);
            });

        // Act
        var result = await _service.Save(fileMock.Object);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().StartWith("/images-test/");
        result.Should().EndWith(".jpg");

        // Act
        await _service.Delete(result);

        // Assert
        File.Exists(Path.Combine(_testImageFolder, result)).Should().BeFalse();
    }

    [Test]
    public async Task Delete_WithInvalidPath_ShouldThrowArgumentException()
    {
        // Arrange
        var invalidPath = "invalid-path.jpg";

        // Act
        Func<Task> act = async () => await _service.Delete(invalidPath);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Ruta no válida");
    }

    [Test]
    public void Constructor_ShouldCreateImageFolderIfNotExists()
    {
        // Arrange & Act
        var service = new BuketLocalService("wwwroot", "images-test");

        // Assert
        Directory.Exists(_testImageFolder).Should().BeTrue();
    }
}
