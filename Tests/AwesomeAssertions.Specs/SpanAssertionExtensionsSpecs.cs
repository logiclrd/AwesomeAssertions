using System;
using Xunit;

namespace AwesomeAssertions.Specs;

public class SpanAssertionExtensionsSpecs
{
    [Fact]
    public void Can_perform_assertions_on_spans()
    {
        // Arrange
        string test = Guid.NewGuid().ToString();

        var actual = test.AsSpan();
        var expected = actual;

        // Act / Assert
        actual.Should().BeEquivalentTo(expected);
    }
}
