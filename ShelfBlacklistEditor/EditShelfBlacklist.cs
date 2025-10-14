using System.Reflection;
using System.Text.Json;
using JetBrains.Annotations;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Services;

namespace ShelfBlacklistEditor;

[UsedImplicitly]
[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1)]
public class EditShelfBlacklist(DatabaseService databaseService, ISptLogger<EditShelfBlacklist> logger, ModHelper modHelper) : IOnLoad
{
    private static readonly JsonSerializerOptions JsonSerializerOptions = new() { WriteIndented = true };
    // We use BSG naming here
    private static readonly string[] PlaceOfFameSizes =
    [
        "63dbd45917fff4dee40fe16e", // PlaceOfFame_Stash_1
        "65424185a57eea37ed6562e9", // PlaceOfFame_Stash_2
        "6542435ea57eea37ed6562f0"  // PlaceOfFame_Stash_3
    ];
    
    
    private static SBEConfig? _config;
    private static DatabaseTables? _tables;
    private static Dictionary<MongoId, TemplateItem>? _templates;
    
    public Task OnLoad()
    {
        var modPath = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        var configPath = System.IO.Path.Combine(modPath, "config.json");
        
        if (!File.Exists(configPath))
        {
            var cfg = new SBEConfig();
            var json = JsonSerializer.Serialize(cfg, JsonSerializerOptions);
            _config = cfg;
            File.WriteAllText(configPath, json);
        }
        
        var config = modHelper.GetJsonDataFromFile<SBEConfig>(modPath, "config.json");
        
        config.Small ??= [];
        config.Large ??= [];

        
        logger.Info($"[SBE] Loading values from config...");
        
        _tables = databaseService.GetTables();
        _templates = _tables.Templates.Items;
        
        _config ??= new SBEConfig();
        
        _config.Small ??= [];
        _config.Large ??= [];

        var small = 0;
        var large = 0;

        foreach (var entry in _config.Small)
        {
            if (!MongoId.IsValidMongoId(entry)) continue;
            AddToTrophyFilters(entry, false);
            small++;
        }

        foreach (var entry in _config.Large)
        {
            if (!MongoId.IsValidMongoId(entry)) continue;
            AddToTrophyFilters(entry, true);
            large++;
        }
        
        logger.Info($"[SBE] Loaded {small} small items, {large} large items to item whitelist.");
        return Task.CompletedTask;
    }

    private static void AddToTrophyFilters(string itemTpl, bool isLarge)
    {
        if (_templates == null) return;
        foreach (var placeOfFameSize in PlaceOfFameSizes)
        {
            var templateItem = _templates.FirstOrDefault(tpl => tpl.Key == placeOfFameSize).Value;
            if (templateItem == null || templateItem.Properties == null ||
                templateItem.Properties.Slots == null) continue;
            var slots = templateItem.Properties.Slots;
            foreach (var slot in slots)
            {
                if (slot.Name == null) continue;
                if (slot.Name.Contains("bigTrophies"))
                {
                    if (!isLarge) continue;
                    if (slot.Properties == null) continue;
                    var filters = slot.Properties.Filters;
                    if (filters == null) continue;
                    foreach (var filter in filters)
                    {
                        filter.Filter?.Add(itemTpl);
                    }
                }

                if (!slot.Name.Contains("smallTrophies")) continue;
                {
                    if (isLarge) continue;
                    if (slot.Properties == null) continue;
                    var filters = slot.Properties.Filters;
                    if (filters == null) continue;
                    foreach (var filter in filters)
                    {
                        filter.Filter?.Add(itemTpl);
                    }
                }
            }
        }
    }
}