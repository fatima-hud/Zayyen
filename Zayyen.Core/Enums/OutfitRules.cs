using Zayyen.Core.Enums;
public static class OutfitRules
 {
    public enum Slot {
        Top, Bottom, OnePiece, Shoes, Outerwear
    }
    private static readonly Dictionary <enType, Slot > SlotMap = new()
     {
        [enType.Shirt] = Slot.Top,
        [enType.T_shirt] = Slot.Top,
        [enType.Pants] = Slot.Bottom,
        [enType.ShortPants] = Slot.Bottom,
        [enType.Skirt] = Slot.Bottom,
        [enType.Dress] = Slot.OnePiece,
        [enType.SportSet] = Slot.OnePiece,
        [enType.Shoes] = Slot.Shoes,
        [enType.Jacket] = Slot.Outerwear,
    }
    ;
    //كلخانةمعأيخاناتبتتنسق
    private static readonly Dictionary <Slot, Slot[] > Compatible = new()
     {
        [Slot.Top] = new[] {
            Slot.Bottom, Slot.Shoes, Slot.Outerwear
        }
        ,
        [Slot.Bottom] = new[] {
            Slot.Top, Slot.Shoes, Slot.Outerwear
        }
        ,
        [Slot.OnePiece] = new[] {
            Slot.Shoes, Slot.Outerwear
        }
        ,
        [Slot.Shoes] = new[] {
            Slot.Top, Slot.Bottom, Slot.OnePiece, Slot.Outerwear
        }
        ,
        [Slot.Outerwear] = new[] {
            Slot.Top, Slot.Bottom, Slot.OnePiece, Slot.Shoes
        }
        ,
    }
    ;
    private static readonly Dictionary <enOccasion, enOccasion[] > Occasions = new()
     {
        [enOccasion.Casual] = new[] {
            enOccasion.Casual, enOccasion.Sport
        }
        ,
        [enOccasion.Sport] = new[] {
            enOccasion.Sport, enOccasion.Casual
        }
        ,
        [enOccasion.Formal] = new[] {
            enOccasion.Formal, enOccasion.Party
        }
        ,
        [enOccasion.Party] = new[] {
            enOccasion.Party, enOccasion.Formal
        }
        ,
    }
    ;
    private static readonly Dictionary <enSeason, enSeason[] > Seasons = new() //⚠️اسمالـenum
     {
        [enSeason.Summer] = new[] {
            enSeason.Summer, enSeason.Spring
        }
        ,
        [enSeason.Spring] = new[] {
            enSeason.Spring, enSeason.Summer, enSeason.Autumn
        }
        ,
        [enSeason.Autumn] = new[] {
            enSeason.Autumn, enSeason.Spring, enSeason.Winter
        }
        ,
        [enSeason.Winter] = new[] {
            enSeason.Winter, enSeason.Autumn
        }
        ,
    }
    ;
    public static Slot ?SlotOf(enType type) =>
    SlotMap.TryGetValue(type, out var slot) ?slot : (Slot ?) null;
    public static List <enType > AllowedTypes(enType type)
     {
        if (!SlotMap.TryGetValue(type, out var slot)) return new List <enType >();
        var okSlots = Compatible[slot];
        return SlotMap.Where(kv => okSlots.Contains(kv.Value)).Select(kv => kv.Key).ToList();
    }
    public static bool OccasionOk(enOccasion a, enOccasion b) =>
    Occasions.TryGetValue(a, out var ok) ?ok.Contains(b) : a == b;
    public static bool SeasonOk(enSeason a, enSeason b) =>
    Seasons.TryGetValue(a, out var ok) ?ok.Contains(b) : a == b;
}
