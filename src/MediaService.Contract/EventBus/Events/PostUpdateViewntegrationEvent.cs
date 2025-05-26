using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using Nest;
using System.Text.Json.Serialization;

namespace MediaService.Contract.EventBus.Events;

public class PostUpdateViewIntegrationEvent : IntegrationEvent
{
    public string PostId { get; set; }
}
