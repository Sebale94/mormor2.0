using System.Linq.Expressions;
using Core.Entites;

namespace Core.Interfaces;

public interface ISpecification<T>
{
    Expression<Func<T, bool>>? Predicate { get; }
    Expression<Func<T, object>>? OrderByAscending { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }
    List<Expression<Func<T, object>>> Includes { get; }
    List<string> NestedIncludes { get; }
    List<string> IncludeStrings { get; }

    int Skip { get; }
    int Take { get; }
    bool IsPaginationActivated { get; }
    IQueryable<T> ApplyPredicate(IQueryable<T> query);
}
