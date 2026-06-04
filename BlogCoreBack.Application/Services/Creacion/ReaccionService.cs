using System.Threading.Tasks;

using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

using BlogCoreBack.Application.Interfaces.Creacion;
namespace BlogCoreBack.Application.Services.Creacion;

public class ReaccionService(IReaccionRepository reaccionRepository) : IReaccionService
{
	private readonly IReaccionRepository _reaccionRepository = reaccionRepository;

	public async Task<bool> DarReaccionAsync(int usuarioId, int publicacionId, string tipo = "like")
	{
		if (await reaccionRepository.ExisteReaccionAsync(usuarioId, publicacionId))
		{
			return false;
		}
		Reaccion reaccion = new Reaccion
		{
			UsuarioId = usuarioId,
			PublicacionId = publicacionId,
			Tipo = tipo
		};
		await reaccionRepository.AgregarReaccionAsync(reaccion);
		return true;
	}

	public async Task<bool> QuitarReaccionAsync(int usuarioId, int publicacionId)
	{
		return await reaccionRepository.EliminarReaccionAsync(usuarioId, publicacionId);
	}

	public async Task<int> ObtenerTotalReaccionesAsync(int publicacionId)
	{
		return await reaccionRepository.ContarReaccionesAsync(publicacionId);
	}

	public async Task<bool> YaReaccionoAsync(int usuarioId, int publicacionId)
	{
		return await reaccionRepository.ExisteReaccionAsync(usuarioId, publicacionId);
	}
}
