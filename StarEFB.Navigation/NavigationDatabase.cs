using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using StarEFB.Navigation.Enum;
using StarEFB.Navigation.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace StarEFB.Navigation;

public sealed class NavigationDatabase
{
  private static readonly StringComparer _comparer = StringComparer.OrdinalIgnoreCase;
  private readonly Dictionary<string, NavigationNode> _nodes;
  private readonly Dictionary<string, NavigationDocument> _documents;
  private readonly ILookup<string, NavigationNode> _children;
  private readonly ILookup<string, NavigationDocument> _documentsByOwner;
  private readonly ILookup<string, NavigationNode> _telemetry;
  private readonly ILookup<string, PointOfInterest> _facilityIds;

  public NavigationCatalog Catalog { get; }
  public IReadOnlyList<NavigationNode> Roots { get; }

  public NavigationDatabase(NavigationCatalog catalog)
  {
    Catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));

    if (catalog.SchemaVersion != 1)
      throw new InvalidDataException($"Unsupported navigation schema {catalog.SchemaVersion}.");
    _nodes = catalog.Folders.Cast<NavigationNode>().Concat(catalog.PointsOfInterest).ToDictionary(n => n.Id, _comparer);

    _documents = catalog.Documents.ToDictionary(d => d.Id, _comparer);
    _children = _nodes.Values.Where(n => n.ParentId != null).ToLookup(n => n.ParentId!, _comparer);
    _documentsByOwner = _documents.Values.ToLookup(d => d.OwnerId, _comparer);
    _telemetry = _nodes.Values.SelectMany(n => n.TelemetryIds.Distinct(_comparer).Select(id => (id, n))).ToLookup(x => x.id, x => x.n, _comparer);
    _facilityIds = catalog.PointsOfInterest.Where(p => !string.IsNullOrWhiteSpace(p.DeltaFacilityId)).ToLookup(p => p.DeltaFacilityId!, _comparer);
    Roots = _nodes.Values.Where(n => n.ParentId == null).OrderBy(n => n.Name, _comparer).ToArray();

    Validate();
  }

  public static NavigationDatabase Load(Stream stream, JsonSerializer? serializer = null)
  {
    ArgumentNullException.ThrowIfNull(stream);
    serializer ??= JsonSerializer.Create(new JsonSerializerSettings
    {
      DateParseHandling = DateParseHandling.None,
      TypeNameHandling = TypeNameHandling.None,
      Converters = { new StringEnumConverter { AllowIntegerValues = false } }
    });

    using StreamReader reader = new(stream, leaveOpen: true);
    using JsonTextReader json = new(reader);
    return new NavigationDatabase(serializer.Deserialize<NavigationCatalog>(json)
      ?? throw new InvalidDataException("Empty navigation catalog."));
  }

  public NavigationNode? GetNode(string id)
  {
    return _nodes.GetValueOrDefault(id);
  }

  public PointOfInterest? GetPointOfInterest(string id)
  {
    return GetNode(id) as PointOfInterest;
  }

  public NavigationFolder? GetFolder(string id)
  {
    return GetNode(id) as NavigationFolder;
  }

  public NavigationDocument? GetDocument(string id)
  {
    return _documents.GetValueOrDefault(id);
  }

  public IEnumerable<NavigationNode> GetChildren(string? parentId)
  {
    return parentId == null ? Roots : _children[parentId];
  }

  public IEnumerable<NavigationFolder> GetFolders(string? parentId)
  {
    return GetChildren(parentId).OfType<NavigationFolder>();
  }

  public IEnumerable<PointOfInterest> GetPointsOfInterest(string parentId)
  {
    return GetChildren(parentId).OfType<PointOfInterest>();
  }

  public IEnumerable<NavigationDocument> GetDocuments(string ownerId, DocumentType? type = null)
  {
    return _documentsByOwner[ownerId].Where(d => type == null || d.Type == type);
  }

  public IEnumerable<DocumentType> GetAvailableDocumentTypes(string ownerId)
  {
    return GetDocuments(ownerId).Select(d => d.Type).Distinct();
  }

  public IEnumerable<NavigationNode> FindByTelemetryId(string id)
  {
    return _telemetry[id];
  }

  public IEnumerable<PointOfInterest> FindByFacilityId(string id)
  {
    return _facilityIds[id];
  }

  public IEnumerable<NavigationNode> GetHierarchy(string id)
  {
    Stack<NavigationNode> stack = new();
    for (NavigationNode? node = GetNode(id); node != null; node = node.ParentId == null ? null : GetNode(node.ParentId))
      stack.Push(node);
    return stack;
  }

  // Input order: system -> most specific location. Never guess ambiguous matches.
  public PointOfInterest? ResolveLocation(IEnumerable<string> telemetryHierarchy)
  {
    foreach (string id in telemetryHierarchy.Reverse())
    {
      PointOfInterest[] matches = _telemetry[id].OfType<PointOfInterest>().Take(2).ToArray();
      if (matches.Length == 1)
        return matches[0];
    }

    return null;
  }

  public IEnumerable<PointOfInterest> Search(string query, DocumentType? documentType = null, LandingSize? minimumSize = null)
  {
    query = query.Trim();
    return Catalog.PointsOfInterest.Where(p =>
        (query.Length == 0 || p.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
          || p.NameAliases.Any(a => a.Contains(query, StringComparison.OrdinalIgnoreCase))
          || _comparer.Equals(p.DeltaFacilityId, query))
        && (documentType == null || GetDocuments(p.Id, documentType).Any())
        && (minimumSize == null || (p.Landing.MaxKnownSize is LandingSize size && (int)size >= (int)minimumSize.Value)))
      .OrderBy(p => p.Name, _comparer);
  }

  // Paths in the JSON are relative to the chart root. Override the original folder name if moved.
  public string GetResourcePath(DocumentPage page, string? resourceRoot = null)
  {
    string root = (resourceRoot ?? Catalog.ResourcePathBase).TrimEnd('/', '\\');
    return root.Length == 0 ? page.ResourcePath : $"{root}/{page.ResourcePath}";
  }

  private void Validate()
  {
    foreach (NavigationNode node in _nodes.Values)
    {
      HashSet<string> seen = new(_comparer) { node.Id };
      string? parent = node.ParentId;
      while (parent != null)
      {
        if (!seen.Add(parent))
          throw new InvalidDataException($"Navigation cycle at {node.Id}.");
        if (!_nodes.TryGetValue(parent, out NavigationNode? ancestor))
          throw new InvalidDataException($"Missing parent {parent}.");
        parent = ancestor.ParentId;
      }
    }

    foreach (NavigationDocument doc in _documents.Values)
    {
      if (!_nodes.ContainsKey(doc.OwnerId))
        throw new InvalidDataException($"Missing owner for {doc.Id}.");
      if (doc.Pages.Length == 0 || doc.Pages.Any(p => string.IsNullOrWhiteSpace(p.ResourcePath)))
        throw new InvalidDataException($"Invalid pages for {doc.Id}.");
    }

    foreach (PointOfInterest poi in Catalog.PointsOfInterest)
    {
      if (!new HashSet<string>(poi.DocumentIds, _comparer).SetEquals(GetDocuments(poi.Id).Select(d => d.Id)))
        throw new InvalidDataException($"Document index mismatch for {poi.Id}.");
      if (!new HashSet<DocumentType>(poi.AvailableDocumentTypes).SetEquals(GetAvailableDocumentTypes(poi.Id)))
        throw new InvalidDataException($"Document types mismatch for {poi.Id}.");
    }
  }
}
