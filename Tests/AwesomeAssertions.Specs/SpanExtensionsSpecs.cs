using System;
using AwesomeAssertions.Execution;
using Xunit;
using Xunit.Sdk;

namespace AwesomeAssertions.Specs;

public class SpanExtensionsSpecs
{
    [Fact]
    public void Can_assert_Span_equality_when_equal()
    {
        // Arrange
        string test = Guid.NewGuid().ToString();

        var actual = test.AsSpan();
        var expected = actual;

        // Act / Assert
        actual.ShouldBe(expected);
    }

    [Fact]
    public void Can_assert_Span_equality_when_not_equal()
    {
        // Arrange / Act
        Action action =
            () =>
            {
                string test = Guid.NewGuid().ToString();
                string different = Guid.NewGuid().ToString();

                var actual = test.AsSpan();
                var expected = different.AsSpan();

                actual.ShouldBe(expected); // throws
            };

        // Assert
        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void Can_assert_Span_inequality_when_not_equal()
    {
        // Arrange
        string test = Guid.NewGuid().ToString();
        string different = Guid.NewGuid().ToString();

        var actual = test.AsSpan();
        var expected = different.AsSpan();

        // Act / Assert
        actual.ShouldNotBe(expected);
    }

    [Fact]
    public void Can_assert_Span_inequality_when_equal()
    {
        // Arrange / Act
        Action action =
            () =>
            {
                string test = Guid.NewGuid().ToString();

                var actual = test.AsSpan();
                var expected = actual;

                actual.ShouldNotBe(expected); // throws
            };

        // Assert
        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void Can_assert_Span_equivalency_when_equivalent()
    {
        // Arrange
        string test = Guid.NewGuid().ToString();

        var actual = test.AsSpan();
        var expected = actual.ToArray().AsSpan();

        // Act / Assert
        (actual == expected).Should().BeFalse(); // verify assumptions

        actual.ShouldBeEquivalentTo(expected);
    }

    [Fact]
    public void Can_assert_Span_equivalency_when_not_equivalent()
    {
        // Arrange / Act
        Action action =
            () =>
            {
                string test = Guid.NewGuid().ToString();
                string different = Guid.NewGuid().ToString();

                var actual = test.AsSpan();
                var expected = different.AsSpan();

                // Act / Assert
                actual.ShouldBeEquivalentTo(expected); // throws
            };

        // Assert
        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void Can_assert_Span_inequivalency_when_not_equivalent()
    {
        // Arrange
        string test = Guid.NewGuid().ToString();
        string different = Guid.NewGuid().ToString();

        var actual = test.AsSpan();
        var expected = different.AsSpan();

        // Act / Assert
        actual.ShouldNotBeEquivalentTo(expected);
    }

    [Fact]
    public void Can_assert_Span_inequivalency_when_equivalent()
    {
        // Arrange / Act
        Action action =
            () =>
            {
                string test = Guid.NewGuid().ToString();

                var actual = test.AsSpan();
                var expected = actual.ToArray().AsSpan();

                // Act / Assert
                if (actual == expected)
                    throw new Exception("Assumption failed");

                actual.ShouldNotBeEquivalentTo(expected); // throws
            };

        // Assert
        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void Can_assert_Span_starts_with_when_starts_with()
    {
        // Arrange
        string test = Guid.NewGuid().ToString();

        var actual = test.AsSpan();
        var expected = actual.ToArray().AsSpan().Slice(0, 10);

        // Act / Assert
        actual.ShouldStartWith(expected);
    }

    [Fact]
    public void Can_assert_Span_starts_with_when_does_not_start_with()
    {
        // Arrange / Act
        Action action =
            () =>
            {
                string test = Guid.NewGuid().ToString();
                string different = Guid.NewGuid().ToString();

                var actual = test.AsSpan();
                var expected = different.AsSpan().Slice(0, 10);

                // Act / Assert
                actual.ShouldStartWith(expected); // throws
            };

        // Assert
        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void Can_assert_Span_does_not_start_with_when_does_not_start_with()
    {
        // Arrange
        string test = Guid.NewGuid().ToString();
        string different = Guid.NewGuid().ToString();

        var actual = test.AsSpan();
        var expected = different.AsSpan().Slice(0, 10);

        // Act / Assert
        actual.ShouldNotStartWith(expected);
    }

    [Fact]
    public void Can_assert_Span_does_not_start_with_when_starts_with()
    {
        // Arrange / Act
        Action action =
            () =>
            {
                string test = Guid.NewGuid().ToString();

                var actual = test.AsSpan();
                var expected = actual.ToArray().AsSpan().Slice(0, 10);

                // Act / Assert
                if (actual == expected)
                    throw new Exception("Assumption failed");

                actual.ShouldNotStartWith(expected); // throws
            };

        // Assert
        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void Can_assert_Span_ends_with_when_ends_with()
    {
        // Arrange
        string test = Guid.NewGuid().ToString();

        var actual = test.AsSpan();
        var expected = actual.ToArray().AsSpan().Slice(26);

        // Act / Assert
        actual.ShouldEndWith(expected);
    }

    [Fact]
    public void Can_assert_Span_ends_with_when_does_not_end_with()
    {
        // Arrange / Act
        Action action =
            () =>
            {
                string test = Guid.NewGuid().ToString();
                string different = Guid.NewGuid().ToString();

                var actual = test.AsSpan();
                var expected = different.AsSpan().Slice(26);

                // Act / Assert
                actual.ShouldEndWith(expected); // throws
            };

        // Assert
        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void Can_assert_Span_does_not_end_with_when_does_not_end_with()
    {
        // Arrange
        string test = Guid.NewGuid().ToString();
        string different = Guid.NewGuid().ToString();

        var actual = test.AsSpan();
        var expected = different.AsSpan().Slice(26);

        // Act / Assert
        actual.ShouldNotEndWith(expected);
    }

    [Fact]
    public void Can_assert_Span_does_not_end_with_when_ends_with()
    {
        // Arrange / Act
        Action action =
            () =>
            {
                string test = Guid.NewGuid().ToString();

                var actual = test.AsSpan();
                var expected = actual.ToArray().AsSpan().Slice(26);

                // Act / Assert
                if (actual == expected)
                    throw new Exception("Assumption failed");

                actual.ShouldNotEndWith(expected); // throws
            };

        // Assert
        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void Can_assert_Span_contains_when_contains()
    {
        // Arrange
        string test = Guid.NewGuid().ToString();

        var actual = test.AsSpan();
        var expected = actual.ToArray().AsSpan().Slice(13, 10);

        // Act / Assert
        actual.ShouldContain(expected);
    }

    [Fact]
    public void Can_assert_Span_contains_when_does_not_contain()
    {
        // Arrange / Act
        Action action =
            () =>
            {
                string test = Guid.NewGuid().ToString();
                string different = Guid.NewGuid().ToString();

                var actual = test.AsSpan();
                var expected = different.AsSpan().Slice(13, 10);

                // Act / Assert
                actual.ShouldContain(expected); // throws
            };

        // Assert
        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void Can_assert_Span_does_not_contain_when_does_not_contain()
    {
        // Arrange
        string test = Guid.NewGuid().ToString();
        string different = Guid.NewGuid().ToString();

        var actual = test.AsSpan();
        var expected = different.AsSpan().Slice(13, 10);

        // Act / Assert
        actual.ShouldNotContain(expected);
    }

    [Fact]
    public void Can_assert_Span_does_not_contain_when_contains()
    {
        // Arrange / Act
        Action action =
            () =>
            {
                string test = Guid.NewGuid().ToString();

                var actual = test.AsSpan();
                var expected = actual.ToArray().AsSpan().Slice(13, 10);

                // Act / Assert
                if (actual == expected)
                    throw new Exception("Assumption failed");

                actual.ShouldNotContain(expected); // throws
            };

        // Assert
        action.Should().Throw<XunitException>();
    }
}
