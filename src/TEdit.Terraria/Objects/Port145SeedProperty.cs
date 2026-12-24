using System.Text.Json.Serialization;

namespace TEdit.Terraria.Objects;

/// <summary>
/// A Port145 (1.4.5.8 Backport Meow) secret seed definition: internal key + display name.
/// </summary>
public class Port145SeedProperty
{
    [JsonPropertyName("key")]
    public string Key { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";
}
