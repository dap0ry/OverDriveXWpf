using System.Collections.Generic;

namespace OverDriveXWpf.Models
{
    public class Character
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Icon { get; set; } = "";
        public string Image { get; set; } = "";
    }

    public class GameRoster
    {
        public string GameId { get; set; } = "";
        public string GameName { get; set; } = "";
        public string Logo { get; set; } = "";
        public string BgImage { get; set; } = "";
        public List<Character> Chars { get; set; } = new();
    }

    public class UpdateAvatarRequest
    {
        public string avatar_url { get; set; } = "";
        public string full_char_url { get; set; } = "";
    }

    public static class CharacterData
    {
        public static readonly List<GameRoster> Rosters = new()
        {
            new GameRoster
            {
                GameId = "ggst", GameName = "Guilty Gear Strive",
                Logo = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/GuiltyGearStriveLogo.png",
                BgImage = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/guiltyGearWallpaper.jpg",
                Chars = new()
                {
                    new() { Id="sol", Name="Sol Badguy", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/SolGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/SolGuiltyGear.png" },
                    new() { Id="ky", Name="Ky Kiske", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/KiGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/KiGuiltyGear.png" },
                    new() { Id="may", Name="May", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/MayGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/MayGuiltyGear.png" },
                    new() { Id="aba", Name="A.B.A", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/AbaGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/AbaGuiltyGear.png" },
                    new() { Id="anji", Name="Anji Mito", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/AnjiGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/AnjiGuiltyGear.png" },
                    new() { Id="asuka", Name="Asuka R#", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/AsukaGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/AsukaGuiltyGear.png" },
                    new() { Id="axl", Name="Axl Low", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/AxelGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/AxelGuiltyGear.png" },
                    new() { Id="baiken", Name="Baiken", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/BaikenGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/BaikenGuiltyGear.png" },
                    new() { Id="bedman", Name="Bedman?", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/BedManGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/BedManGuiltyGear.png" },
                    new() { Id="bridget", Name="Bridget", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/BridgetGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/BridgetGuiltyGear.png" },
                    new() { Id="chaos", Name="Happy Chaos", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/ChaosGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/ChaosGuiltyGear.png" },
                    new() { Id="chipp", Name="Chipp Zanuff", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/ChipGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/ChipGuiltyGear.png" },
                    new() { Id="elphet", Name="Elphelt Valentine", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/ElphetGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/ElphetGuiltyGear.png" },
                    new() { Id="faust", Name="Faust", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/FaustGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/FaustGuiltyGear.png" },
                    new() { Id="giovanna", Name="Giovanna", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/GiovanaGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/GiovanaGuiltyGear.png" },
                    new() { Id="ino", Name="I-No", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/InoGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/InoGuiltyGear.png" },
                    new() { Id="jacko", Name="Jack-O", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/JackOGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/JackOGuiltyGear.png" },
                    new() { Id="johnny", Name="Johnny", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/JonnyGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/JonnyGuiltyGear.png" },
                    new() { Id="leo", Name="Leo Whitefang", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/LeoGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/LeoGuiltyGear.png" },
                    new() { Id="lewis", Name="Goldlewis Dickinson", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/LewisGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/LewisGuiltyGear.png" },
                    new() { Id="millia", Name="Millia Rage", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/MilliaGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/MilliaGuiltyGear.png" },
                    new() { Id="nagoriyuki", Name="Nagoriyuki", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/NagoriyukiGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/NagoriyukiGuiltyGear.png" },
                    new() { Id="potemkin", Name="Potemkin", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/PotenkinGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/PotenkinGuiltyGear.png" },
                    new() { Id="queendizzy", Name="Queen Dizzy", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/QueenDizzyGuityGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/QueenDizzyGuiltyGear.png" },
                    new() { Id="ramlethal", Name="Ramlethal Valentine", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/RamlethalGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/RamlethalGuiltyGear.png" },
                    new() { Id="sin", Name="Sin Kiske", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/SinGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/SinGuiltyGear.png" },
                    new() { Id="slayer", Name="Slayer", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/SlayerGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/SlayerGuiltyGear.png" },
                    new() { Id="testament", Name="Testament", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/TestamentGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/TestamentGuiltyGear.png" },
                    new() { Id="zato", Name="Zato-1", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/ZatoGuiltyGearIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/ZatoGuiltyGear.png" },
                }
            },
            new GameRoster
            {
                GameId = "sf6", GameName = "Street Fighter 6",
                Logo = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/StreetFighterLogo.png",
                BgImage = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/streetFigfhter6.jpg",
                Chars = new()
                {
                    new() { Id="ryu", Name="Ryu", Icon="https://placehold.co/100x100?text=Ryu", Image="https://placehold.co/600x800/555/FFF?text=Ryu+Art" },
                    new() { Id="chunli", Name="Chun-Li", Icon="https://placehold.co/100x100?text=ChunLi", Image="https://placehold.co/600x800/666/FFF?text=ChunLi+Art" },
                    new() { Id="ken", Name="Ken Masters", Icon="https://placehold.co/100x100?text=Ken", Image="https://placehold.co/600x800/777/FFF?text=Ken+Art" },
                    new() { Id="juri", Name="Juri Han", Icon="https://placehold.co/100x100?text=Juri", Image="https://placehold.co/600x800/888/FFF?text=Juri+Art" },
                    new() { Id="luke", Name="Luke", Icon="https://placehold.co/100x100?text=Luke", Image="https://placehold.co/600x800/999/FFF?text=Luke+Art" },
                }
            },
            new GameRoster
            {
                GameId = "tk8", GameName = "Tekken 8",
                Logo = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/Tekken8Logo.png",
                BgImage = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/tekken8Wallpaper.jpg",
                Chars = new()
                {
                    new() { Id="jin", Name="Jin Kazama", Icon="https://placehold.co/100x100?text=Jin", Image="https://placehold.co/600x800/112/FFF?text=Jin+Art" },
                    new() { Id="kazuya", Name="Kazuya Mishima", Icon="https://placehold.co/100x100?text=Kazuya", Image="https://placehold.co/600x800/223/FFF?text=Kazuya+Art" },
                    new() { Id="nina", Name="Nina Williams", Icon="https://placehold.co/100x100?text=Nina", Image="https://placehold.co/600x800/334/FFF?text=Nina+Art" },
                }
            },
            new GameRoster
            {
                GameId = "dbfz", GameName = "DB FighterZ",
                Logo = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/DragonBallFighterZLogo.png",
                BgImage = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/fighterZWallpaper.jpg",
                Chars = new()
                {
                    new() { Id="goku", Name="Son Goku", Icon="https://placehold.co/100x100?text=Goku", Image="https://placehold.co/600x800/445/FFF?text=Goku+Art" },
                    new() { Id="vegeta", Name="Vegeta", Icon="https://placehold.co/100x100?text=Vegeta", Image="https://placehold.co/600x800/556/FFF?text=Vegeta+Art" },
                    new() { Id="cell", Name="Perfect Cell", Icon="https://placehold.co/100x100?text=Cell", Image="https://placehold.co/600x800/667/FFF?text=Cell+Art" },
                    new() { Id="frieza", Name="Frieza", Icon="https://placehold.co/100x100?text=Frieza", Image="https://placehold.co/600x800/778/FFF?text=Frieza+Art" },
                    new() { Id="gohan", Name="Gohan", Icon="https://placehold.co/100x100?text=Gohan", Image="https://placehold.co/600x800/889/FFF?text=Gohan+Art" },
                }
            },
            new GameRoster
            {
                GameId = "sg", GameName = "Skullgirls",
                Logo = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/SkullgirlsLogo.png",
                BgImage = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/skullgirlsWallpaper.jpg",
                Chars = new()
                {
                    new() { Id="devil", Name="Devil", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/DevilSkullGirlsIcon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/DevilSkullGirls.png" },
                }
            },
            new GameRoster
            {
                GameId = "doa6", GameName = "Dead or Alive 6",
                Logo = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/Doa6Logo.png",
                BgImage = "https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/deadOrAlive6Wallpaper.jpg",
                Chars = new()
                {
                    new() { Id="kasumi", Name="Kasumi", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/KasumiDoa6Icon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/KasumiDoa6.png" },
                    new() { Id="hayabusa", Name="Ryu Hayabusa", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/HayabusaDoa6Icon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/HayabusaDoa6.png" },
                    new() { Id="hayate", Name="Hayate", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/HayateDoa6Icon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/HayateDoa6.png" },
                    new() { Id="helena", Name="Helena Douglas", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/HelenaDoa6Icon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/HelenaDoa6.png" },
                    new() { Id="honoka", Name="Honoka", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/HonokaDoa6Icon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/HonokaDoa6.png" },
                    new() { Id="jann", Name="Jann Lee", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/JannDoa6Icon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/JannDoa6.png" },
                    new() { Id="diego", Name="Diego", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/DiegoDoa6Icon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/DiegoDoa6.png" },
                    new() { Id="zack", Name="Zack", Icon="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/ZackDoa6Icon.png", Image="https://res.cloudinary.com/dydqye3n1/image/upload/f_auto,q_auto/ZackDoa6.png" },
                }
            },
        };
    }
}
