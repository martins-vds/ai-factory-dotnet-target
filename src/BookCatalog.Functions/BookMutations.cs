namespace BookCatalog.Functions;

public sealed class BookMutations(BookCatalogDbContext db)
{
    public async Task<Book> CreateAsync(Book book, CancellationToken cancellationToken = default)
    {
        book.Id = 0;
        book.CreatedDate = DateTime.Now;
        db.Books.Add(book);
        await db.SaveChangesAsync(cancellationToken);
        return book;
    }

    public async Task<Book?> UpdateAsync(int id, Book changes, CancellationToken cancellationToken = default)
    {
        var book = await db.Books.FindAsync([id], cancellationToken);
        if (book is null)
        {
            return null;
        }

        book.Title = changes.Title;
        book.Author = changes.Author;
        book.ISBN = changes.ISBN;
        book.PublishedYear = changes.PublishedYear;
        book.IsActive = changes.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return book;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await db.Books.FindAsync([id], cancellationToken);
        if (book is null)
        {
            return false;
        }

        db.Books.Remove(book);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
