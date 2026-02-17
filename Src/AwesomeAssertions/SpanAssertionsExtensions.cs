using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Linq;
using AwesomeAssertions.Collections;
using AwesomeAssertions.Equivalency;
using AwesomeAssertions.Execution;

namespace AwesomeAssertions;

public static class SpanAssertionsExtensions
{
    /// <summary>
    /// Returns an <see cref="GenericCollectionAssertions{T}"/> object that can be used to assert the
    /// current <see cref="Span{T}"/>.
    /// </summary>
    [Pure]
    [return: NotNull]
    public static GenericCollectionAssertions<T> Should<T>([NotNull] this ReadOnlySpan<T> actualValue)
    {
        return new GenericCollectionAssertions<T>(actualValue.ToArray(), AssertionChain.GetOrCreate());
    }

    /// <summary>
    /// Asserts that a collection of objects is equivalent to another collection of objects.
    /// </summary>
    /// <remarks>
    /// Objects within the collections are equivalent when both object graphs have equally named properties with the same
    /// value, irrespective of the type of those objects. Two properties are also equal if one type can be converted to another
    /// and the result is equal.
    /// The type of a collection property is ignored as long as the collection implements <see cref="IEnumerable{T}"/> and all
    /// items in the collection are structurally equal.
    /// Notice that actual behavior is determined by the global defaults managed by <see cref="AssertionConfiguration"/>.
    /// </remarks>
    /// <param name="expectation">An <see cref="IEnumerable{T}"/> with the expected elements.</param>
    /// <param name="because">
    /// A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.
    /// </param>
    /// <param name="becauseArgs">
    /// Zero or more objects to format using the placeholders in <paramref name="because"/>.
    /// </param>
    [return: NotNull]
    public static AndConstraint<TAssertions> BeEquivalentTo<TCollection, T, TAssertions, TExpectation>(
        this GenericCollectionAssertions<TCollection, T, TAssertions> self,
        ReadOnlySpan<TExpectation> expectation,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        where TCollection : IEnumerable<T>
        where TAssertions : GenericCollectionAssertions<TCollection, T, TAssertions>
    {
        return self.BeEquivalentTo(expectation, config => config, because, becauseArgs);
    }

    /// <summary>
    /// Asserts that a collection of objects is equivalent to another collection of objects.
    /// </summary>
    /// <remarks>
    /// Objects within the collections are equivalent when both object graphs have equally named properties with the same
    /// value, irrespective of the type of those objects. Two properties are also equal if one type can be converted to another
    /// and the result is equal.
    /// The type of a collection property is ignored as long as the collection implements <see cref="IEnumerable{T}"/> and all
    /// items in the collection are structurally equal.
    /// Notice that actual behavior is determined by the global defaults managed by <see cref="AssertionConfiguration"/>.
    /// </remarks>
    /// <param name="expectation">An <see cref="IEnumerable{T}"/> with the expected elements.</param>
    /// <param name="config">
    /// A reference to the <see cref="EquivalencyOptions{TExpectation}"/> configuration object that can be used
    /// to influence the way the object graphs are compared. You can also provide an alternative instance of the
    /// <see cref="EquivalencyOptions{TExpectation}"/> class. The global defaults are determined by the
    /// <see cref="AssertionConfiguration"/> class.
    /// </param>
    /// <param name="because">
    /// A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.
    /// </param>
    /// <param name="becauseArgs">
    /// Zero or more objects to format using the placeholders in <paramref name="because"/>.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="config"/> is <see langword="null"/>.</exception>
    [return: NotNull]
    public static AndConstraint<TAssertions> BeEquivalentTo<TCollection, T, TAssertions, TExpectation>(
        this GenericCollectionAssertions<TCollection, T, TAssertions> self,
        ReadOnlySpan<TExpectation> expectation,
        Func<EquivalencyOptions<TExpectation>, EquivalencyOptions<TExpectation>> config,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        where TCollection : IEnumerable<T>
        where TAssertions : GenericCollectionAssertions<TCollection, T, TAssertions>
    {
        return self.BeEquivalentTo(expectation.ToArray(), config, because, becauseArgs);
    }
}
