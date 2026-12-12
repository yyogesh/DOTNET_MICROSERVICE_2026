## Wolverine conventions

- Wolverine 6 (WolverineFx + WolverineFx.RuntimeCompilation) is our mediator. Never use MediatR, `IRequest` or `IRequestHandler`.
- Handlers: a public class whose name ends in `Handler`, a method named `Handle`, the message as the first parameter.
- Use a static class with method injection by default; use an instance class only when constructor injection is needed (e.g. `ILogger<T>`).
- Never register handlers by hand; Wolverine discovers them.
- Endpoints use `IMessageBus.InvokeAsync<TResult>`, never a DbContext.
- Handlers called with `InvokeAsync<T>` never return null; put the null inside the result record.
- Publish events by returning them (cascading messages), not with `PublishAsync`.
