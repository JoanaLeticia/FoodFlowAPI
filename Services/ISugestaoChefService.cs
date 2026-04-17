using FoodFlowApi.DTOs;

namespace FoodFlowApi.Services;

public interface ISugestaoChefService
{
    Task<SugestaoChefResponseDTO> Create(SugestaoChefDTO dto);
    Task<SugestaoChefResponseDTO> Update(SugestaoChefDTO dto, long id);
    Task Delete(long id);
    Task<SugestaoChefResponseDTO?> FindById(long id);
    Task<SugestaoChefResponseDTO?> FindByData(DateOnly data);
    Task<SugestaoChefResponseDTO?> FindSugestaoAtiva();
    Task DeletarSugestoesAntigas(int diasAtras);

    Task GerarSugestaoAleatoriaDiaria();
}