using EventSoursing_WebApi.Events;

namespace EventSoursing_WebApi.Aggregates
{
    public abstract class Aggregate
    {
        public Guid Id { get; protected set; }
        public int Version { get; protected set; } = -1;

        private readonly List<Event> _changes = new();

        public IEnumerable<Event> GetUncommittedChanges() => _changes.AsReadOnly();
        public void MarkChangesAsCommitted() => _changes.Clear();

        public void ApplyChange(Event @event, bool isNew = true)
        {
            When(@event);
            if (isNew) _changes.Add(@event);
        }

        protected abstract void When(Event @event);
    }
}
