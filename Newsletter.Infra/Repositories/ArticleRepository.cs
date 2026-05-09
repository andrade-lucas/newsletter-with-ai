using System;
using Newsletter.Core.Models;
using Newsletter.Core.Repositories.Abstractions;

namespace Newsletter.Infra.Repositories;

public class ArticleRepository : IArticleRepository
{
    public async Task<IEnumerable<Article>> GetFromLastWeekAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(150, cancellationToken);

        return [
            new Article(
                Title: "Article 1",
                Url: "https://example.com/article1",
                Content: "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
                PublishDate: DateTime.UtcNow.AddDays(-2)
            ),
            new Article(
                Title: "Article 2",
                Url: "https://example.com/article2",
                Content: "Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
                PublishDate: DateTime.UtcNow.AddDays(-5)
            ),
            new Article(
                Title: "Article 3",
                Url: "https://example.com/article3",
                Content: "Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
                PublishDate: DateTime.UtcNow.AddDays(-5)
            ),
            new Article(
                Title: "Article 4",
                Url: "https://example.com/article4",
                Content: "Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
                PublishDate: DateTime.UtcNow.AddDays(-5)
            )
        ];
    }
}
