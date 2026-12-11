using Admin.BuildingBlocks.Domain;

namespace Admin.Modules.Users.UnitTests.Domain;

public class ResultTests
{
    private static readonly Error SomeError = Error.NotFound("X.NotFound", "nope");

    [Fact]
    public void Success_has_no_error() => Assert.True(Result.Success().IsSuccess);

    [Fact]
    public void Failure_carries_error()
    {
        var result = Result.Failure(SomeError);

        Assert.True(result.IsFailure);
        Assert.Equal(SomeError, result.Error);
    }

    [Fact]
    public void Failure_without_error_is_rejected() =>
        Assert.Throws<ArgumentException>(() => Result.Failure(Error.None));

    [Fact]
    public void Reading_value_of_failure_throws() =>
        Assert.Throws<InvalidOperationException>(() => Result.Failure<int>(SomeError).Value);

    [Fact]
    public void Implicit_conversion_wraps_value() => Assert.Equal(5, ((Result<int>)5).Value);
}
