using System.Text.Json.Serialization;
using Timmier.Models;

namespace Timmier.Globals;


[JsonSerializable(typeof(SaveData))]
[JsonSerializable(typeof(TimerData))]
[JsonSerializable(typeof(SettingsData))]
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    UseStringEnumConverter = true,
    PropertyNameCaseInsensitive = true
)]
internal partial class SaveDataJsonContext : JsonSerializerContext
{
}
