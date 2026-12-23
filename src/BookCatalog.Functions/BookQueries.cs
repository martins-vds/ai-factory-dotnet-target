using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Functions;

public sealed class BookQueries(BookCatalogDbContext db)
{
    public Task<List<Book>> ListAsync(CancellationToken cancellationToken = default) =>
        db.Books.AsNoTracking()
            .Where(book => book.IsActive)
            .OrderBy(book => EF.Functions.Collate(book.Title, "SQL_Latin1_General_CP1_CI_AS"))
            .ThenBy(book => book.Id)
            .ToListAsync(cancellationToken);

    public Task<Book?> FindAsync(int id, CancellationToken cancellationToken = default) =>
        db.Books.AsNoTracking().SingleOrDefaultAsync(book => book.Id == id, cancellationToken);
}
