using FoodFlowApi.Services;

namespace FoodFlowApi.Workers;

public class SugestaoAutomaticaWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public SugestaoAutomaticaWorker(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var sugestaoService = scope.ServiceProvider.GetRequiredService<ISugestaoChefService>();
                try
                {
                    await ((SugestaoChefService)sugestaoService).GerarSugestaoAleatoriaDiaria();
                }
                catch (Exception)
                {
                    Console.WriteLine("Erro ao gerar sugestão automática.");
                }
            }

            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}