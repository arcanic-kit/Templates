using Arcanic.Repository.Abstractions;

namespace CleanArchitecture.Application.UnitTests.Support;

/// <summary>Builds the substitute <see cref="IUnitOfWork"/> a handler gets its repositories from.</summary>
internal static class UnitOfWorkFactory
{
    /// <summary>A unit of work that hands out this repository.</summary>
    public static IUnitOfWork With<T1>(T1 repository1)
        where T1 : class, IRepository =>
        Substitute.For<IUnitOfWork>().Serve(repository1);

    /// <summary>A unit of work that hands out these repositories.</summary>
    public static IUnitOfWork With<T1, T2>(T1 repository1, T2 repository2)
        where T1 : class, IRepository
        where T2 : class, IRepository =>
        Substitute.For<IUnitOfWork>().Serve(repository1).Serve(repository2);

    /// <summary>Makes the unit of work hand out the repository when it's asked for <typeparamref name="TRepository"/>.</summary>
    public static IUnitOfWork Serve<TRepository>(this IUnitOfWork unitOfWork, TRepository repository)
        where TRepository : class, IRepository
    {
        unitOfWork.GetRepository<TRepository>().Returns(repository);

        return unitOfWork;
    }
}
