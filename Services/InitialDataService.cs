using FoodFlowApi.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodFlowApi.Services;

public class InitialDataService
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public InitialDataService(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task AssignImagesToProductsAsync()
    {
        var sourceFolder = Path.Combine(_env.ContentRootPath, "SeedImages");

        var destFolder = Path.Combine(_env.WebRootPath, "images", "itemcardapio");

        if (Directory.Exists(sourceFolder))
        {
            if (!Directory.Exists(destFolder))
            {
                Directory.CreateDirectory(destFolder);
            }

            var files = Directory.GetFiles(sourceFolder);

            foreach (var file in files)
            {
                var fileName = Path.GetFileName(file);

                var destFile = Path.Combine(destFolder, fileName);

                if (!File.Exists(destFile))
                {
                    File.Copy(file, destFile);
                }
            }
        }

        await Task.CompletedTask;
    }

    private string GetImageNameForItem(string itemName)
    {
        return itemName.ToLower()
            .Replace(" ", "-")
            .Replace(":", "")
            .Replace("'", "") + ".jpg";
    }
}