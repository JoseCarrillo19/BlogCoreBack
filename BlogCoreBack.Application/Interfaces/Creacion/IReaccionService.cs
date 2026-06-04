using System.Threading.Tasks;

namespace BlogCoreBack.Application.Interfaces.Creacion;

public interface IReaccionService
{
	Task<bool> DarReaccionAsync(int usuarioId, int publicacionId, string tipo = "like");

	Task<bool> QuitarReaccionAsync(int usuarioId, int publicacionId);

	Task<int> ObtenerTotalReaccionesAsync(int publicacionId);

	Task<bool> YaReaccionoAsync(int usuarioId, int publicacionId);
}
