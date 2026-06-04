using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.DTOs.Auth;
using BlogCoreBack.Application.Interfaces.Auth;
using BlogCoreBack.Application.Services.Auth;
using BlogCoreBack.Domain.Constants;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using Moq;

namespace BlogCoreBack.Test.Application;

public class RegistroServiceTests
{
    [Fact]
    public async Task RegistrarAsync_UsaRolUsuario_PorDefecto()
    {
        var repo = new Mock<IUsuarioRepository>();
        repo.Setup(r => r.EmailExisteAsync(It.IsAny<string>())).ReturnsAsync(false);
        repo.Setup(r => r.ObtenerRolIdPorNombreAsync(AppRoles.Usuario)).ReturnsAsync(3);

        var decryptor = new Mock<IPasswordDecryptor>();
        decryptor.Setup(d => d.Decrypt(It.IsAny<string>())).Returns("Password123!");

        var service = new RegistroService(repo.Object, decryptor.Object);

        await service.RegistrarAsync(new RegisterDTO
        {
            FirstName = "Juan",
            LastName = "Pérez",
            Email = "juan@test.com",
            Password = "encrypted",
            PhoneNumber = "3001234567"
        });

        repo.Verify(r => r.RegistrarUsuarioAsync(It.Is<Usuario>(u => u.RolId == 3)), Times.Once);
    }

    [Fact]
    public async Task RegistrarAsync_EmailDuplicado_LanzaConflictException()
    {
        var repo = new Mock<IUsuarioRepository>();
        repo.Setup(r => r.EmailExisteAsync(It.IsAny<string>())).ReturnsAsync(true);

        var service = new RegistroService(repo.Object, Mock.Of<IPasswordDecryptor>());

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.RegistrarAsync(new RegisterDTO
            {
                FirstName = "A",
                LastName = "B",
                Email = "dup@test.com",
                Password = "x",
                PhoneNumber = "1"
            }));
    }
}

public class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_CredencialesInvalidas_RetornaMismoMensaje()
    {
        var repo = new Mock<IUsuarioRepository>();
        repo.Setup(r => r.ObtenerPorEmailAsync("a@test.com")).ReturnsAsync((Usuario?)null);

        var service = new AuthService(repo.Object, Mock.Of<ITokenService>(), Mock.Of<IPasswordDecryptor>());
        var result = await service.LoginAsync(new LoginRequest { Email = "a@test.com", Password = "x" });

        Assert.False(result.Status);
        Assert.Equal("Credenciales inválidas.", result.Message);
    }
}
