using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using StarEFB.Navigation.Enum;
using System.Collections.Generic;

namespace StarEFB.Navigation.Models;

[JsonObject(MemberSerialization.OptIn)]
public sealed class NavigationCatalog
{
  [JsonProperty("schemaVersion", Required = Required.Always)]
  public int SchemaVersion { get; init; }

  [JsonProperty("catalogDate", Required = Required.Always)]
  public string CatalogDate { get; init; } = "";

  [JsonProperty("gameVersion", Required = Required.Always)]
  public string GameVersion { get; init; } = "";

  [JsonProperty("resourcePathBase", Required = Required.Always)]
  public string ResourcePathBase { get; init; } = "";

  [JsonProperty("documentTypes", Required = Required.Always)]
  public Dictionary<DocumentType, DocumentTypeInfo> DocumentTypes { get; init; } = new();

  [JsonProperty("landingSizes", Required = Required.Always)]
  public LandingSize[] LandingSizes { get; init; } = [];

  [JsonProperty("sources", Required = Required.Always)]
  public Dictionary<string, JObject> Sources { get; init; } = new();

  [JsonProperty("semantics", Required = Required.Always)]
  public Dictionary<string, string> Semantics { get; init; } = new();

  [JsonProperty("folders", Required = Required.Always)]
  public NavigationFolder[] Folders { get; init; } = [];

  [JsonProperty("pointsOfInterest", Required = Required.Always)]
  public PointOfInterest[] PointsOfInterest { get; init; } = [];

  [JsonProperty("documents", Required = Required.Always)]
  public NavigationDocument[] Documents { get; init; } = [];

  [JsonProperty("excludedDuplicates", Required = Required.Always)]
  public ExcludedDuplicate[] ExcludedDuplicates { get; init; } = [];

  [JsonProperty("statistics", Required = Required.Always)]
  public JObject Statistics { get; init; } = new();
}
