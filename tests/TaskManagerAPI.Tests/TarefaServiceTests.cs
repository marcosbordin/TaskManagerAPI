using Moq;
using TaskManagerAPI.Application.DTOs;
using TaskManagerAPI.Application.Interfaces;
using TaskManagerAPI.Application.Services;
using TaskManagerAPI.Domain.Entities;
using Xunit;

namespace TaskManagerAPI.Tests;

public class TarefaServiceTests
{
    private readonly Mock<ITarefaRepository> _tarefaRepoMock;
    private readonly Mock<IProjetoRepository> _projetoRepoMock;
    private readonly TarefaService _service;

    public TarefaServiceTests()
    {
        _tarefaRepoMock = new Mock<ITarefaRepository>();
        _projetoRepoMock = new Mock<IProjetoRepository>();
        _service = new TarefaService(_tarefaRepoMock.Object, _projetoRepoMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_QuandoExiste_RetornaTarefaResponse()
    {
        var projeto = new Projeto { Id = 1, Nome = "P", DataCriacao = DateTime.UtcNow };
        var tarefa = new Tarefa { Id = 1, Titulo = "Tarefa 1", ProjetoId = 1, Projeto = projeto, DataCriacao = DateTime.UtcNow };
        _tarefaRepoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(tarefa);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Tarefa 1", result.Titulo);
        Assert.Equal(1, result.ProjetoId);
    }

    [Fact]
    public async Task GetByIdAsync_QuandoNaoExiste_RetornaNull()
    {
        _tarefaRepoMock.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Tarefa?)null);

        var result = await _service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllPagedAsync_RetornaPagedResultComItems()
    {
        var projeto = new Projeto { Id = 1, Nome = "P", DataCriacao = DateTime.UtcNow };
        var tarefas = new List<Tarefa>
        {
            new() { Id = 1, Titulo = "T1", ProjetoId = 1, Projeto = projeto, DataCriacao = DateTime.UtcNow }
        };
        _tarefaRepoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(tarefas);

        var result = await _service.GetAllPagedAsync(1, 10);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Single(result.Items);
        Assert.Equal("T1", result.Items[0].Titulo);
    }

    [Fact]
    public async Task CreateAsync_QuandoProjetoNaoExiste_LancaInvalidOperationException()
    {
        _projetoRepoMock.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Projeto?)null);
        var request = new TarefaCreateRequest("T", null, 999);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task UpdateAsync_QuandoNaoExiste_RetornaNull()
    {
        _tarefaRepoMock.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Tarefa?)null);
        var request = new TarefaUpdateRequest("T", null, false);

        var result = await _service.UpdateAsync(999, request);

        Assert.Null(result);
    }
}
