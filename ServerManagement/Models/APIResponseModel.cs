using System.Text.Json.Serialization;
using DatabaseManagement.Entities;

namespace ServerManagement.Models;

public class APIResponseModel
{
    [JsonPropertyName("count")]
    public int Count { get; set; }
    // public Dictionary<string, object>? Filters { get; set; }
    [JsonPropertyName("competitions")]
    public List<Competition> Competitions { get; set; } = [];
}
