using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Locales;
using SPTarkov.Server.Core.Utils.Cloners;
using Path = System.IO.Path;

namespace StandardEoDEdition;

[Injectable(TypePriority = OnLoadOrder.PostLoad + 1)]
public class StandardEodEditionExtension(
    ICloner cloner,
    ModHelper modHelper,
    LocaleService localeService,
    TemplateTable templateTable,
    ISptLogger<StandardEodEditionExtension> logger) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var serverLocale = localeService.GetDesiredServerLocale();
        var pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        
        var eodProfileCopy = cloner.Clone(templateTable.Profiles["Edge Of Darkness"])!;

        if (eodProfileCopy.Bear?.Character?.Hideout is null 
            || eodProfileCopy.Usec?.Character?.Hideout is null)
        {
            logger.Error("The profile cannot be copied");
            return Task.CompletedTask;
        }
        
        eodProfileCopy.Bear.Character.Inventory = modHelper.GetJsonDataFromFile<BotBaseInventory>(
            pathToMod, Path.Combine("data", "bear_inventory.json"));
        eodProfileCopy.Usec.Character.Inventory = modHelper.GetJsonDataFromFile<BotBaseInventory>(
            pathToMod, Path.Combine("data", "usec_inventory.json"));
        
        eodProfileCopy.Bear.Character.Skills = modHelper.GetJsonDataFromFile<Skills>(
            pathToMod, Path.Combine("data", "skill_issue.json"));
        eodProfileCopy.Usec.Character.Skills = modHelper.GetJsonDataFromFile<Skills>(
            pathToMod, Path.Combine("data", "skill_issue.json"));
        
        eodProfileCopy.Bear.Character.Hideout.Areas = modHelper.GetJsonDataFromFile<List<BotHideoutArea>>(
            pathToMod, Path.Combine("data", "hideout_areas.json"));
        eodProfileCopy.Usec.Character.Hideout.Areas = modHelper.GetJsonDataFromFile<List<BotHideoutArea>>(
            pathToMod, Path.Combine("data", "hideout_areas.json"));
        
        eodProfileCopy.Bear.Character.Bonuses = modHelper.GetJsonDataFromFile<List<Bonus>>(
            pathToMod, Path.Combine("data", "bonuses.json"));
        eodProfileCopy.Usec.Character.Bonuses = modHelper.GetJsonDataFromFile<List<Bonus>>(
            pathToMod, Path.Combine("data", "bonuses.json"));
        
        eodProfileCopy.Bear.Trader = modHelper.GetJsonDataFromFile<ProfileTraderTemplate>(
            pathToMod, Path.Combine("data", "traders.json"));
        eodProfileCopy.Usec.Trader = modHelper.GetJsonDataFromFile<ProfileTraderTemplate>(
            pathToMod, Path.Combine("data", "traders.json"));

        eodProfileCopy.DescriptionLocaleKey = serverLocale switch
        {
            "en" => "Standard edition with bonuses from Edge Of Darkness edition.",
            "ru" => "Стандартное издание с бонусами из Edge Of Darkness издания.",
            _ => ""
        };
        
        templateTable.Profiles["Standard EoD Edition"] = eodProfileCopy;

        return Task.CompletedTask;
    }
}