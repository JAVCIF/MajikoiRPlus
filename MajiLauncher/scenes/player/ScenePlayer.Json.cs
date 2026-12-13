using System.Text.Json.Serialization;

namespace MajiRemake.Player;

public partial class ScenePlayer
{
    [JsonSerializable(typeof(SaveData))]
    [JsonSerializable(typeof(SystemData))]
    private partial class SaveJson : JsonSerializerContext
    {
    }
}
