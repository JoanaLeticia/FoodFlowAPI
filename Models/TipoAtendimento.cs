using System.ComponentModel;

namespace FoodFlowApi.Models;

public enum TipoAtendimento
{
    [Description("Presencial")]
    PRESENCIAL = 1,
    
    [Description("Delivery Próprio")]
    DELIVERY_PROPRIO = 2,
    
    [Description("Delivery pelo Aplicativo")]
    DELIVERY_APLICATIVO = 3
}