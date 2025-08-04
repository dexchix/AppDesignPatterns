namespace EventSoursing_WebApi.Events
{
    public abstract class Event
    {
        public Guid Id { get; } = Guid.NewGuid();
        public DateTime OccurredAt { get; } = DateTime.UtcNow;
        public string EventType => GetType().Name;
    }
}
