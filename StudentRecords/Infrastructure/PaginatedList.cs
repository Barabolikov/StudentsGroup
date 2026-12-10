using Microsoft.EntityFrameworkCore;

namespace StudentRecords.Infrastructure;

// Одна сторінка результатів запиту + відомості для навігації (номер, кількість сторінок, загальна кількість записів).
// Успадковує List<T>, тому сторінку можна перебирати в foreach, як звичайний список.
public class PaginatedList<T> : List<T>
{
    public int PageIndex { get; }      // номер поточної сторінки (від 1)
    public int PageSize { get; }       // записів на сторінці
    public int TotalCount { get; }     // скільки записів відповідає фільтру (на всіх сторінках)
    public int TotalPages { get; }     // ceil(TotalCount / PageSize), щонайменше 1

    private PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalCount = count;
        TotalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        AddRange(items);
    }

    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    // Номери першого й останнього запису на сторінці — для підпису «записи 6–10 з 16»
    public int FirstItemNumber => TotalCount == 0 ? 0 : (PageIndex - 1) * PageSize + 1;
    public int LastItemNumber => (PageIndex - 1) * PageSize + Count;

    // Два запити до бази: SELECT COUNT(*) з тим самим WHERE і сам вибір сторінки (ORDER BY ... OFFSET ... FETCH).
    // source має бути вже відфільтрований і ВІДСОРТОВАНИЙ: без ORDER BY порядок рядків (а отже, вміст сторінок) не гарантований.
    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
    {
        var count = await source.CountAsync();

        // Номер сторінки «з адресного рядка» може бути будь-яким: обмежуємо діапазоном 1..TotalPages
        var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        pageIndex = Math.Clamp(pageIndex, 1, totalPages);

        var items = await source
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }
}
