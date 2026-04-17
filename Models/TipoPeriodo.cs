using System.ComponentModel;

namespace FoodFlowApi.Models;

public enum TipoPeriodo
{
    [Description("Almoço")]
    ALMOCO = 1,
    
    [Description("Jantar")]
    JANTAR = 2
}