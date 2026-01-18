using MediatR;
using TaskFlow.Shared.Common;

namespace TaskFlow.Shared.CQRS;

/// <summary>
/// Marker interface for commands that return a response
/// </summary>
/// <typeparam name="TResponse">The type of response returned by the command</typeparam>
public interface ICommand<TResponse> : IRequest<TResponse>
{
}

/// <summary>
/// Marker interface for commands that return a Result
/// </summary>
public interface ICommand : ICommand<Result>
{
}

/// <summary>
/// Handler interface for commands
/// </summary>
/// <typeparam name="TCommand">The command type</typeparam>
/// <typeparam name="TResponse">The response type</typeparam>
public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}

/// <summary>
/// Handler interface for commands that return Result
/// </summary>
/// <typeparam name="TCommand">The command type</typeparam>
public interface ICommandHandler<in TCommand> : ICommandHandler<TCommand, Result>
    where TCommand : ICommand
{
}
