
namespace Infrastructure.Common.Models;

//public class PaginatedResult<T>
//{
//    public IEnumerable<T> Items { get; }
//    public int TotalCount { get; }
//    public int PageNumber { get; }
//    public int PageSize { get; }
//    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

//    private PaginatedResult(IEnumerable<T> items, int count, int pageNumber, int pageSize)
//    {
//        Items = items;
//        TotalCount = count;
//        PageNumber = pageNumber;
//        PageSize = pageSize;
//    }

//    public static PaginatedResult<T> Create(IEnumerable<T> items, int count, int pageNumber, int pageSize)
//        => new PaginatedResult<T>(items, count, pageNumber, pageSize);
//}
