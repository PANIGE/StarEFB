using Newtonsoft.Json;
using StarEFB.Navigation.Enum;

namespace StarEFB.Navigation.Models;

[JsonObject(MemberSerialization.OptIn)]
public sealed class NavigationFolder : NavigationNode
{
  [JsonProperty("folderType", Required = Required.Always)]
  public FolderType FolderType { get; init; }
}
