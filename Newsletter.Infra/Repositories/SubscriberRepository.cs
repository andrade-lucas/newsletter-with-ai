using System;
using Newsletter.Core.Models;
using Newsletter.Core.Repositories.Abstractions;

namespace Newsletter.Infra.Repositories;

public class SubscriberRepository : ISubscriberRepository
{
    public async Task<IEnumerable<Subscriber>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(100, cancellationToken);

        return [
            new Subscriber(
                Name: "Subscriber 1",
                Email: "subscriber1@example.com"
            ),
            new Subscriber(
                Name: "Subscriber 2",
                Email: "subscriber2@example.com"
            ),
            new Subscriber(
                Name: "Subscriber 3",
                Email: "subscriber3@example.com"
            ),
            new Subscriber(
                Name: "Subscriber 4",
                Email: "subscriber4@example.com"
            ),
            new Subscriber(
                Name: "Subscriber 5",
                Email: "subscriber5@example.com"
            )
        ];
    }
}
