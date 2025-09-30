using System;
using NEventStore.Domain;

namespace Eventually.Domain.Runtime;

public interface IAggregateInstanceProvider
{
    TAggregate GetById<TAggregate>(Guid id) where TAggregate : class, IAggregate;

    TAggregate GetById<TAggregate>(Guid id, int version) where TAggregate : class, IAggregate;

    TAggregate GetById<TAggregate>(string bucketId, Guid id) where TAggregate : class, IAggregate;

    TAggregate GetById<TAggregate>(string bucketId, Guid id, int version) where TAggregate : class, IAggregate;
}