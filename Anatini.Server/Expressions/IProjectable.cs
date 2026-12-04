using System.Linq.Expressions;

namespace Anatini.Server.Expressions
{
    public interface IProjectable<TEntity, TDto>
    {
        static abstract Expression<Func<TEntity, TDto>> Projection { get; }
        static abstract Expression<Func<TEntity, TDto>> ProjectionWithRelationships { get; }
    }
}
