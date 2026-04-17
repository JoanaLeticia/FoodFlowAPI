using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record SugestaoChefDTO(
    [Required(ErrorMessage = "O campo data não pode ser nulo.")]
    DateOnly Data,
    
    long? IdItemAlmoco,
    
    long? IdItemJantar
);