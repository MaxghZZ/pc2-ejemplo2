using MediatR;

namespace PC212206.U202312566.Shippo.Platform.Shared.Infrastructure.Mediator.Cortex.Configuration;

public class LoggingCommandBehavior<TCommand> : IPipelineBehavior<TCommand, Unit>
    where TCommand : notnull
{
    public async Task<Unit> Handle(
        TCommand command,
        RequestHandlerDelegate<Unit> next,
        CancellationToken ct)
    {
        await next();
        return Unit.Value;
    }
}