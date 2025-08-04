using EventSoursing_WebApi.Events;
using System.Data;

namespace EventSoursing_WebApi.EventStores
{
    public class EventStore
    {
        private readonly Dictionary<Guid, List<Event>> _store = new();

        public void Save(Guid aggregateId, IEnumerable<Event> events, int expectedVersion)
        {
            if (!_store.TryGetValue(aggregateId, out var stream))
            {
                stream = new List<Event>();
                _store[aggregateId] = stream;
            }

            if (expectedVersion != -1 && stream.Count != expectedVersion)
                throw new Exception();

            stream.AddRange(events);
        }

        public List<Event> GetEvents(Guid aggregateId)
            => _store.TryGetValue(aggregateId, out var events)
                ? events
                : throw new Exception();
    }
}
