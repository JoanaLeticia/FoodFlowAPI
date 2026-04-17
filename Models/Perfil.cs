using System.ComponentModel;

namespace FoodFlowApi.Models;

public enum Perfil
{
    [Description("Administrador")]
    ADMIN = 1,
    
    [Description("Cliente")]
    CLIENTE = 2
}