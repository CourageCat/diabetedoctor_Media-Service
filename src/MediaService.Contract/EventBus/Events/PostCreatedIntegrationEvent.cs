using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using Nest;
using System.Text.Json.Serialization;

namespace MediaService.Contract.EventBus.Events;

public class PostCreatedIntegrationEvent : IntegrationEvent
{
    public string PostId { get; set; }
    public string Title { get; set; }
    public string Thumbnail { get; set; }
    public DateTime? CreatedDate { get; init; }
    public int View { get; init; }
    public string CategoryId { get; init; }
    public string UserId { get; init; }
}
