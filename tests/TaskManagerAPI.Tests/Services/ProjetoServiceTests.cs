using Moq;
using TaskManagerAPI.Application.Projeto;
using TaskManagerAPI.Domain.Entities;
using Xunit;

namespace TaskManagerAPI.Tests.Services;

public class ProjetoServiceTests
{
    private readonly Mock<IProjetoRepository> _repositoryMock;
    private readonly ProjetoService _service;

    public ProjetoServiceTests()
    {
        _repositoryMock = new Mock<IProjetoRepository>();
        _service = new ProjetoService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_QuandoExiste_RetornaProjetoResponse()
    {
        var projeto = new Domain.Entities.Projeto { Id = 1, Nome = "Projeto A", Descricao = "Desc", DataCriacao = DateTime.UtcNow };
        _repositoryMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(projeto);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Projeto A", result.Nome);
        Assert.Equal("Desc", result.Descricao);
    }

    [Fact]
    public async Task GetByIdAsync_QuandoNaoExiste_RetornaNull()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Domain.Entities.Projeto?)null);

        var result = await _service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ChamaRepositoryAdd_RetornaProjetoResponse()
    {
        Domain.Entities.Projeto? captured = null;
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Domain.Entities.Projeto>(), It.IsAny<CancellationToken>()))
            .Callback<Domain.Entities.Projeto, CancellationToken>((p, _) => captured = p)
            .ReturnsAsync((Domain.Entities.Projeto p, CancellationToken _) => { p.Id = 1; return p; });

        var request = new ProjetoCreateRequest("Novo Projeto", "Descrição");
        var result = await _service.CreateAsync(request);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Novo Projeto", result.Nome);
        Assert.NotNull(captured);
        Assert.Equal("Novo Projeto", captured.Nome);
    }

    [Fact]
    public async Task DeleteAsync_QuandoExiste_RetornaTrue()
    {
        var projeto = new Domain.Entities.Projeto { Id = 1, Nome = "A", DataCriacao = DateTime.UtcNow };
        _repositoryMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(projeto);
        _repositoryMock.Setup(r => r.DeleteAsync(It.IsAny<Domain.Entities.Projeto>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteAsync_QuandoNaoExiste_RetornaFalse()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Domain.Entities.Projeto?)null);

        var result = await _service.DeleteAsync(999);

        Assert.False(result);
    }
}
