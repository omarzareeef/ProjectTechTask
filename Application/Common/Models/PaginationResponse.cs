
using Application.Common.Constants;

namespace Application.Common.Models;

public class PaginationResponse<T> : ApiResponse<T>
{
    public IEnumerable<T> DataList { get; set; }
    public Pagination Pagination { get; set; }
    public PaginationResponse(bool success, IEnumerable<T> dataList, Pagination pagination, string message = null) : base(success, message)
    {
        Succeeded = true;
        Message = message ?? ResponseMessages.Success;
        DataList = dataList;
        Pagination = pagination;
    }
}
