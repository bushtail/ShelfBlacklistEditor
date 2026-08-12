
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;

namespace ShelfWhitelistEditor;

public class SBEConfig
{
    public MongoId[]? Small { get; set; } = [
        ItemTpl.MARKOFUNKNOWN_MARK_OF_THE_UNHEARD,
        new MongoId("65ddcc7aef36f6413d0829b9"), 
        // Armbands
        ItemTpl.ARMBAND_ARENA,
        ItemTpl.ARMBAND_OF_THE_UNHEARD,
        ItemTpl.ARMBAND_USEC,
        ItemTpl.ARMBAND_UNTAR,
        ItemTpl.ARMBAND_TERRAGROUP,
        ItemTpl.ARMBAND_RFARMY,
        ItemTpl.ARMBAND_LABS,
        ItemTpl.ARMBAND_KIBA_ARMS,
        ItemTpl.ARMBAND_TRAIN_HARD,
        ItemTpl.ARMBAND_DEADSKUL,
        ItemTpl.ARMBAND_BEAR,
        ItemTpl.ARMBAND_ALPHA,
        ItemTpl.ARMBAND_EVASION,
        ItemTpl.ARMBAND_RIVALS_2020,
        ItemTpl.ARMBAND_KHOROVOD,
        ItemTpl.ARMBAND_PRESTIGE_1,
        ItemTpl.ARMBAND_PRESTIGE_2,
        ItemTpl.ARMBAND_PRESTIGE_3,
        ItemTpl.ARMBAND_PRESTIGE_4,
        ItemTpl.ARMBAND_PRESTIGE_5,
        ItemTpl.ARMBAND_YELLOW,
        ItemTpl.ARMBAND_GREEN,
        ItemTpl.ARMBAND_BLUE,
        ItemTpl.ARMBAND_RED,
        ItemTpl.ARMBAND_WHITE,
        
        ItemTpl.BARTER_LEDX_SKIN_TRANSILLUMINATOR,
        ItemTpl.BARTER_IRIDIUM_MILITARY_THERMAL_VISION_MODULE,
        ItemTpl.BARTER_MILITARY_POWER_FILTER,
        ItemTpl.BARTER_MILITARY_CIRCUIT_BOARD,
        ItemTpl.BARTER_GREENBAT_LITHIUM_BATTERY,
        
        ItemTpl.SPECITEM_THE_EYE_MORTAR_STRIKE_SIGNALING_DEVICE
    ];
    public MongoId[]? Large { get; set; } = [
        ItemTpl.BARTER_GRAPHICS_CARD,
        ItemTpl.KEY_BBQS43_GAS_TORCH,
        ItemTpl.BARTER_ADVANCED_CURRENT_CONVERTER,
        ItemTpl.BARTER_MILITARY_COFDM_WIRELESS_SIGNAL_TRANSMITTER,
        ItemTpl.BARTER_6STEN140M_MILITARY_BATTERY,
        ItemTpl.INFO_INTELLIGENCE_FOLDER,
        ItemTpl.INFO_TERRAGROUP_BLUE_FOLDERS_MATERIALS,
        ItemTpl.INFO_SILICON_OPTOELECTRONIC_INTEGRATED_CIRCUITS_TEXTBOOK
    ];
}