using EventSoursing_WebApi.Aggregates;
using EventSoursing_WebApi.EventStores;

namespace EventSoursing_WebApi.Repositories
{
    public class OrderRepository
    {
        private readonly EventStore _eventStore;

        public OrderRepository(EventStore eventStore)
            => _eventStore = eventStore;

        public void Save(OrderAggregate aggregate)
        {
            var changes = aggregate.GetUncommittedChanges().ToList();
            _eventStore.Save(aggregate.Id, changes, aggregate.Version);
            aggregate.MarkChangesAsCommitted();
        }

        public OrderAggregate GetById(Guid id)
        {
            var aggregate = new OrderAggregate();
            var events = _eventStore.GetEvents(id);

            foreach (var @event in events)
                aggregate.ApplyChange(@event, isNew: false);

            return aggregate;
        }
    }
}
