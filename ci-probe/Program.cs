using System;
using System.IO;
using System.Linq;
using ReactiveUI.Builder;
using TEdit.Terraria;

internal static class Program
{
    private static int Main(string[] args)
    {
        RxAppBuilder.CreateReactiveUIBuilder().BuildApp();
        WorldConfiguration.Initialize();

        string path = args.Length > 0 ? args[0] : "fixtures/火龙果精华之地.wld";
        if (!File.Exists(path))
        {
            Console.WriteLine($"MISSING_INPUT: {path}");
            return 9;
        }

        Console.WriteLine($"== input: {path} ({new FileInfo(path).Length} bytes)");
        Console.WriteLine($"== twld present: {File.Exists(Path.ChangeExtension(path, ".twld"))}");

        var (world, error) = World.LoadWorld(path);
        if (error != null)
        {
            Console.WriteLine($"LOAD_ERROR: {error.GetType().Name}: {error.Message}");
            Console.WriteLine(error.StackTrace);
            return 1;
        }

        Console.WriteLine($"world: version={world.Version} size={world.TilesWide}x{world.TilesHigh} name={world.Title}");
        var data = world.TwldData;
        if (data == null)
        {
            Console.WriteLine("NO_TWLD_DATA");
            return 1;
        }

        Console.WriteLine($"twld: tileMap={data.TileMap.Count} wallMap={data.WallMap.Count} modTiles={data.ModTileGrid.Count} modWalls={data.ModWallGrid.Count}");
        Console.WriteLine($"twld-raw: tileData={data.RawTileData.Length} wallData={data.RawWallData.Length} legacyData={data.RawTileWallData.Length} parsed={data.TileWallDataParsed}");
        Console.WriteLine("tileMapByMod: " + string.Join(", ", data.TileMap.GroupBy(t => t.ModName).OrderByDescending(g => g.Count()).Select(g => $"{g.Key}={g.Count()}")));
        Console.WriteLine("wallMapByMod: " + string.Join(", ", data.WallMap.GroupBy(t => t.ModName).OrderByDescending(g => g.Count()).Select(g => $"{g.Key}={g.Count()}")));
        Console.WriteLine("usedModTiles: " + string.Join(", ", data.ModTileGrid.Values.GroupBy(v => data.TileMap[v.TileMapIndex].ModName).OrderByDescending(g => g.Count()).Select(g => $"{g.Key}={g.Count()}")));
        Console.WriteLine("usedModWalls: " + string.Join(", ", data.ModWallGrid.Values.GroupBy(v => data.WallMap[v.WallMapIndex].ModName).OrderByDescending(g => g.Count()).Select(g => $"{g.Key}={g.Count()}")));

        Console.WriteLine("header: usedMods=" + (data.Header.ContainsKey("usedMods") ? data.Header.GetList<string>("usedMods").Count.ToString() : "?"));

        // Round-trip through save + reload on a copy.
        string dir = Path.Combine(Path.GetTempPath(), "tedit-probe");
        Directory.CreateDirectory(dir);
        string copy = Path.Combine(dir, Path.GetFileName(path));
        File.Copy(path, copy, true);
        string twldSource = Path.ChangeExtension(path, ".twld");
        if (File.Exists(twldSource))
            File.Copy(twldSource, Path.ChangeExtension(copy, ".twld"), true);

        try
        {
            World.Save(world, copy);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"SAVE_ERROR: {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
            return 2;
        }

        Console.WriteLine($"saved: wld={new FileInfo(copy).Length} twld={new FileInfo(Path.ChangeExtension(copy, ".twld")).Length}");

        var beforePositions = data.ModTileGrid.Keys.ToHashSet();
        var beforeWalls = data.ModWallGrid.Keys.ToHashSet();

        var (reloaded, reloadError) = World.LoadWorld(copy);
        if (reloadError != null)
        {
            Console.WriteLine($"RELOAD_ERROR: {reloadError.GetType().Name}: {reloadError.Message}");
            Console.WriteLine(reloadError.StackTrace);
            return 3;
        }

        var after = reloaded.TwldData;
        if (after == null)
        {
            Console.WriteLine("RELOAD_NO_TWLD_DATA");
            return 3;
        }

        Console.WriteLine($"reloaded: tileMap={after.TileMap.Count} wallMap={after.WallMap.Count} modTiles={after.ModTileGrid.Count} modWalls={after.ModWallGrid.Count}");
        Console.WriteLine($"reloaded-raw: tileData={after.RawTileData.Length} wallData={after.RawWallData.Length} legacyData={after.RawTileWallData.Length}");

        int missingTiles = beforePositions.Count(p => !after.ModTileGrid.ContainsKey(p));
        int missingWalls = beforeWalls.Count(p => !after.ModWallGrid.ContainsKey(p));
        int typeMismatch = beforePositions.Count(p => after.ModTileGrid.TryGetValue(p, out var t) && data.ModTileGrid[p].TileMapIndex != t.TileMapIndex);
        int addedTiles = after.ModTileGrid.Count - (beforePositions.Count - missingTiles);

        Console.WriteLine($"compare: missingTiles={missingTiles} typeMismatch={typeMismatch} addedTiles={addedTiles} missingWalls={missingWalls}");

        return missingTiles == 0 && typeMismatch == 0 && missingWalls == 0 ? 0 : 4;
    }
}
