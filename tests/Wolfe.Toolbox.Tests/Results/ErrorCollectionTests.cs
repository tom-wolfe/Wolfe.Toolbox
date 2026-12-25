namespace Wolfe.Toolbox.Tests.Results;

public sealed class ErrorCollectionTests
{
    [Fact]
    public void CollectionsOfTheSameErrorsAreEqual()
    {
        ErrorCollection errors = [SampleErrors.Missing, SampleErrors.Busy];
        ErrorCollection same = [SampleErrors.Missing, SampleErrors.Busy];
        ErrorCollection reversed = [SampleErrors.Busy, SampleErrors.Missing];

        errors.Equals(same).ShouldBeTrue();
        errors.GetHashCode().ShouldBe(same.GetHashCode());
        errors.Equals(reversed).ShouldBeFalse();
    }

    [Fact]
    public void AnEmptyExpressionIsTheEmptyCollection()
    {
        ErrorCollection errors = [];

        errors.ShouldBeSameAs(ErrorCollection.Empty);
    }

    [Fact]
    public void TheFirstErrorIsTheOneFoundFirst()
    {
        ErrorCollection errors = [SampleErrors.Missing, SampleErrors.Busy];

        errors.FirstError.ShouldBe(SampleErrors.Missing);
    }

    [Fact]
    public void WithNoErrorsThereIsNoFirst() =>
        Should.Throw<InvalidOperationException>(() => ErrorCollection.Empty.FirstError);
}
