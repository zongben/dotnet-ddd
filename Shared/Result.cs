namespace WebApi.Shared;

public sealed record OkResult<T>(T? Data);

public sealed record ErrResult<E>(E Code, object? Meta);

public static class Result
{
    public static OkResult<T> Ok<T>(T? data)
    {
        return new OkResult<T>(data);
    }

    public static ErrResult<E> Err<E>(E code, object? meta = null)
    {
        return new ErrResult<E>(code, meta);
    }
}
