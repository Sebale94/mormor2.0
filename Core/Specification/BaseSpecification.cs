using System.Linq.Expressions;
using Core.Entites;
using Core.Interfaces;

namespace Core.Specification;

public class BaseSpecification<T> : ISpecification<T> where T : BaseEntity
{
    public Expression<Func<T, bool>>? Predicate { get; private set; }
    public Expression<Func<T, object>>? OrderByAscending { get; private set; }
    public Expression<Func<T, object>>? OrderByDescending { get; private set; }

    public List<Expression<Func<T, object>>> Includes { get; } = [];
    public List<string> NestedIncludes { get; } = [];
    
    public List<string> IncludeStrings { get; } = [];

    public int Skip { get; private set; }
    public int Take { get; private set; }
    public bool IsPaginationActivated { get; private set; }

    protected BaseSpecification()
    {
    }
    protected void AddInclude(string includeString)
    {
        IncludeStrings.Add(includeString);
    }

    protected BaseSpecification(Expression<Func<T, bool>> predicate)
    {
        Predicate = predicate;
    }

    protected void AddInclude(Expression<Func<T, object>> include)
    {
        Includes.Add(include);
    }

    protected void AddNestedInclude(string include)
    {
        NestedIncludes.Add(include);
    }

    protected void AddOrderByAscending(Expression<Func<T, object>> orderBy)
    {
        OrderByAscending = orderBy;
    }

    protected void AddOrderByDescending(Expression<Func<T, object>> orderBy)
    {
        OrderByDescending = orderBy;
    }

    protected void ApplyPagination(int skip, int take)
    {
        Skip = skip;
        Take = take;
        IsPaginationActivated = true;
    }

    public IQueryable<T> ApplyPredicate(IQueryable<T> query)
    {
        return Predicate is null ? query : query.Where(Predicate);
    }
}