namespace FoodFlowApi.DTOs;

public record ClienteUpdateDTO(
    string Nome,
    List<TelefoneDTO> ListaTelefone
);