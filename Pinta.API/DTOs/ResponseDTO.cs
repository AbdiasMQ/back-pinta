public class ListResponse<T>
{
    public long totalcounts { get; set; } = 0;
    public bool hasNextPage { get; set; } = false;
    public bool hasPreviousPage { get; set; } = false;

    public T? list {get; set;}
}

public class ResponseDTO <T>
{
    public bool success { get; set; }
    public string? message { get; set; }
    public int code { get; set; }
    public T? payload { get; set; }
}

