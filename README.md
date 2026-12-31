# The Aether for Arc

The Aether for Consoles Forever, rebuilt in C# as an ArcLoader mod. The floating islands, all three dungeons and their
bosses, the creatures and mounts, the machines and the gear are here, and every menu works with a mouse, a controller,
touch and split screen.

This is an unofficial fork. The Aether Team didn't make it and doesn't support it, so please don't take problems with it
to them.

## Getting there

Build a frame of glowstone, the size of a Nether portal, and pour a bucket of water into it. If you fall off the islands
you land back in the overworld, and the Golden Parachute you get on your first visit makes that safe.

Look for the dungeons in this order:

1. **Bronze:** break the Slider with a pickaxe.
2. **Silver:** win ten medals from the valkyries, then ask their queen for a fight.
3. **Gold:** hit the Sun Spirit's ice crystals back at it. It is always day in the Aether until you win.

The Book of Lore, also yours on your first visit, explains any item you put in it.

## Controls

Gloves, capes, pendants, rings and shields go in the accessory slots of ArcCurios.

| | Keyboard | Controller | Touch |
| --- | --- | --- | --- |
| Turn the invisibility cloak on or off | V | D-pad down | Cloak button, while you wear it |

On a touch screen, press Talk to speak to the queen, the valkyries or the Sun Spirit. A tap hits them.

## What works differently

- **Achievements** are goals on one page of the game's own list.
- **Accessories** are for players only, so zombies and piglins never spawn with gloves or pendants.
- **Hearts** beyond the first ten have a row of their own.
- **Settings:** there are none. Everything works as the original does before you change its settings.

## What is missing

- Armour trims, hanging signs and other things made for blocks newer than Minecraft 1.16.5.
- The extra texture packs, the title screen and the perks for supporters.
- Links to other mods.

## Building

There is no download, so you build it yourself. You need .NET 10 and Arc API 0.78.0 or newer.

1. Put `ArcLoader`, `ArcLoaderAPI` and `ConsolesForever` next to the `ArcMods` folder, and `ArcCurios` inside it, and
   build each one.
2. Run `dotnet build -c Release` here.
3. Copy `bin/Release/net10.0` into your mods folder, along with ArcCurios.

## License

The code is LGPL 3.0, see [LICENSE](LICENSE.txt). The art, sounds and dungeon rooms belong to The Aether Team, all
rights reserved, see [LICENSE-ASSETS](LICENSE-ASSETS.txt), so don't share a built copy. [CREDITS](CREDITS.txt) lists who
made the original.
