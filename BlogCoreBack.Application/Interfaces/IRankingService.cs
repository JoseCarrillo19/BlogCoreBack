using BlogCoreBack.Application.DTOs.Ranking;

namespace BlogCoreBack.Application.Interfaces;

public interface IRankingService
{
    Task<RankingResponseDto> ObtenerRankingAsync(int? usuarioActualId);
}
