using System.Collections.Generic;

namespace TEdit.Terraria.TModLoader;

/// <summary>
/// Seed state for the Port145 (1.4.5.8 Backport Meow) mod, mirroring its
/// GSeedCoreSystem ModSystem.SaveWorldData / LoadWorldData contract.
///
/// Port145 persists two things under the modData entry
/// {mod:"Port145", name:"GSeedCoreSystem", data:{...}}:
///   - skyblock : bool   (whether the Skyblock special seed is active)
///   - seeds    : list of internal seed keys (e.g. "roundLandmasses", "vampirism")
///
/// Unlike vanilla 1.4.5, these live in the .twld sidecar (not in the .wld
/// header), because Port145 targets tModLoader 1.4.4.9 (world version 279),
/// whose world format has no native secret-seed / Skyblock fields.
/// </summary>
public class Port145SeedData
{
    /// <summary>Whether the Skyblock special seed is active.</summary>
    public bool Skyblock { get; set; }

    /// <summary>Internal keys of the active secret seeds (e.g. "roundLandmasses").</summary>
    public List<string> Seeds { get; set; } = new();

    /// <summary>Back-reference to the raw modData TagCompound entry, preserved for round-trip.</summary>
    public TEdit.Common.IO.TagCompound? RawEntry { get; set; }

    public bool IsEmpty => !Skyblock && Seeds.Count == 0;
}
