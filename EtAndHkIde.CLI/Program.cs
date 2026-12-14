using EtAndHkIde.Archive;
using EtAndHkIde.CLI.ImageSharp;
using EtAndHkIde.CLI.OpenAI;
using EtAndHkIde.CLI.Zotero;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text.Json;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        static void WriteJson(object value)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            Console.WriteLine(JsonSerializer.Serialize(value, options));
        }

        static async Task PopulateDatabaseFromZotero(string dbPath)
        {
            // demo collection: 7C72VRIF
            // Ide collection: NJVGILN7
            var collectionKey = "NJVGILN7";

            var zotero = new ZoteroLocalApiService();

            //var collection = await zotero.GetCollectionAsync(collectionKey);
            //WriteJson(collection);
            //var subCollections = await zotero.GetSubCollectionsAsync(collectionKey);
            //WriteJson(subCollections);

            //var items = await zotero.GetItemsByCollectionAsync2(collectionKey);
            //WriteJson(items);
            //var item = await zotero.GetItemAsync("ABC123");
            //WriteJson(item);

            var options = new DbContextOptionsBuilder<ArchiveDbContext>()
                .UseSqlite(dbPath)
                .Options;
            var dbContext = new ArchiveDbContext(options);

            var importService = new ZoteroImportService(zotero, dbContext);
            await importService.ExecuteAsync(collectionKey);
        }

        static async Task GenerateImagesAsync(string dbPath, string zoteroImagesPath) {

            var options = new DbContextOptionsBuilder<ArchiveDbContext>()
                .UseSqlite(dbPath)
                .Options;
            var dbContext = new ArchiveDbContext(options);

            var imageService = new ImageService(dbContext);
            // TODO
            await imageService.ExecuteAsync(zoteroImagesPath);
        }

        static async Task ConvertClippingsToItems(string openAiKey, string collectionKey)
        {
            var zotero = new ZoteroLocalApiService();
            var openAi = new OpenAIService(openAiKey);
            var utilities = new ClippingConverter(zotero, openAi);
            await utilities.ExecuteAsync(collectionKey);
        }

        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var dbPath = config["DbPath"] ?? throw new ArgumentException("DbPath");
        var zoteroImagesPath = config["ZoteroImagesPath"] ?? throw new ArgumentException("ZoteroImagesPath");

        var secretConfig = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();
        string openAiKey = secretConfig["OpenAI:ApiKey"] ?? throw new Exception("OpenAI:ApiKey");

        await PopulateDatabaseFromZotero(dbPath);
        await GenerateImagesAsync(dbPath, zoteroImagesPath);
        //await ConvertClippingsToItems(openAiKey, "DTVBH2F4");

        Console.WriteLine("Press any key");
        Console.ReadKey();
    }
}