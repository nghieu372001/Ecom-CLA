# GitHub Copilot Instructions (Ecom - .NET 10, Clean Architecture)

You are an AI coding assistant working in a .NET 10 solution using Clean Architecture.

## Tech Stack
- .NET: net10.0
- ASP.NET Core Web API
- MediatR (CQRS)
- FluentValidation (request validation)
- EF Core (persistence)
- Mapster (mapping)
- ErrorOr (functional-style error handling)

Projects:
- `Ecom.Api` (presentation / entry point)
- `Ecom.Application` (use cases, CQRS handlers, business orchestration)
- `Ecom.Domain` (entities, value objects, domain rules/events)
- `Ecom.Infrastructure` (EF Core, external services, implementations)
- `Ecom.Contracts` (DTOs, request/response contracts)

---

## Architecture Rules (Strict)
Dependency direction:
- `Api -> Application -> Domain`
- `Infrastructure -> Application + Domain`
- `Contracts` is used by `Api` and optionally `Application` (DTOs only)

Rules:
- **Domain must not depend on any other project or framework packages.**
- **Application may depend only on Domain (+ Contracts DTOs if needed).**
- **Infrastructure implements Application abstractions (repositories, services).**
- **Api is the composition root**: DI, middleware, endpoints/controllers.

Never:
- Return Domain entities from Api
- Reference Infrastructure from Application
- Put business rules in Api/Infrastructure

---

## CQRS with MediatR (Standard Patterns)
Use cases live in `Ecom.Application` using MediatR:

- Commands/Queries implement:
  - `IRequest<ErrorOr<TResponse>>` for requests returning data
  - `IRequest<ErrorOr<Success>>` (or `ErrorOr<Unit>`) for void-like operations

Handler pattern:
- `{Action}{Entity}CommandHandler`
- `{Action}{Entity}QueryHandler`

Example shape:
- `CreateOrderCommand : IRequest<ErrorOr<OrderResult>>`
- `CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, ErrorOr<OrderResult>>`

**Handlers MUST NOT:**
- Use HttpContext
- Use EF Core DbContext directly
- Use Infrastructure types

They SHOULD:
- Use Application interfaces (e.g., `IOrderRepository`, `IUnitOfWork`, `IDateTimeProvider`)
- Return `ErrorOr<T>` consistently

---

## Validation with FluentValidation
Validation lives in `Ecom.Application` next to the request types.

Rules:
- Create validators: `{RequestName}Validator : AbstractValidator<{RequestName}>`
- Do not validate in Controllers.
- Prefer pipeline behavior for validation:
  - `ValidationBehavior<TRequest, TResponse>` that runs validators
  - On failure, return `ErrorOr<T>` with validation errors

Validator guidelines:
- Prefer `RuleFor(x => x.Field).NotEmpty().MaximumLength(...)`
- Use `When(...)` for conditional rules
- Keep messages consistent

---

## Error Handling with ErrorOr (End-to-End)
Use `ErrorOr<T>` from Application all the way to Api.

Application:
- Return `ErrorOr<T>` from handlers
- Use `Error.Validation(...)`, `Error.NotFound(...)`, `Error.Conflict(...)`, `Error.Failure(...)`
- Do not throw for control-flow; only throw for truly unexpected cases

Api:
- Convert `ErrorOr<T>` to `IResult` / `ActionResult` via a single mapping method.
- Keep a centralized error mapping:
  - Validation -> 400
  - NotFound -> 404
  - Conflict -> 409
  - Unauthorized/Forbidden -> 401/403
  - Failure/Unexpected -> 500

Do not leak internal exception details in responses.

---

## Mapping with Mapster
Use Mapster for DTO <-> Command/Query <-> Result mapping.

Guidelines:
- Keep API DTOs in `Ecom.Contracts`
- Map in Api or Application (prefer Application if mapping influences use-case shape)

Preferred:
- `request.Adapt<CreateOrderCommand>()`
- `result.Adapt<OrderResponse>()`

If mappings are non-trivial, define Mapster config:
- Place config in `Ecom.Application` (recommended) or `Ecom.Api` (presentation-only mappings)
- Use `IRegister` and scan registers at startup

Never:
- Map Domain entities directly into API responses without an explicit result/DTO model.

---

## Persistence with EF Core
EF Core lives in `Ecom.Infrastructure` only.

Infrastructure:
- `EcomDbContext : DbContext`
- Entity configurations via `IEntityTypeConfiguration<T>`
- Repositories implement Application interfaces:
  - `OrderRepository : IOrderRepository`
- Use transactions / unit of work if needed

Application:
- Define interfaces only, e.g.:
  - `IOrderRepository`
  - `IUnitOfWork` (optional)
- No `DbContext`, no `Microsoft.EntityFrameworkCore` usage.

Migrations:
- Stay in Infrastructure (or dedicated migrations project if present).

---

## Where Code Belongs
### `Ecom.Domain`
- Entities, Value Objects, Aggregates
- Domain events and invariants
- Pure logic only (no EF Core attributes, no IO)

### `Ecom.Application`
- MediatR requests + handlers
- FluentValidation validators
- Interfaces/abstractions for persistence/services
- Use-case results (e.g., `OrderResult`)
- Mapster configs (if cross-layer mapping)

### `Ecom.Infrastructure`
- EF Core DbContext + configurations
- Repository implementations
- External service implementations
- DI registrations for infrastructure services

### `Ecom.Api`
- Endpoints/Controllers only (thin layer)
- Authentication/Authorization, middleware
- DI composition root
- ErrorOr -> HTTP mapping
- Request/response DTO usage

### `Ecom.Contracts`
- Request/Response DTOs
- Stable contracts, no domain logic

---

## API Layer Rules (Thin Controllers/Endpoints)
Controllers should:
- Accept `Contracts` request DTOs
- Map to Application command/query using Mapster
- Send via MediatR
- Convert `ErrorOr<T>` into HTTP result
- Return `Contracts` response DTOs

Controllers must NOT:
- Contain business rules
- Talk to DbContext/repositories directly
- Construct EF Core entities

---

## Naming Conventions
- Commands: `CreateOrderCommand`
- Queries: `GetOrderByIdQuery`
- Results: `OrderResult`, `OrderDetailsResult`
- Validators: `CreateOrderCommandValidator`
- Repositories: `IOrderRepository` + `OrderRepository`
- DbContext: `EcomDbContext`
- Endpoints: `OrdersController` or `OrdersEndpoints`

---

## Code Style
- Use file-scoped namespaces.
- Prefer `async/await` for I/O.
- Use CancellationToken in MediatR handlers & EF calls.
- Avoid `!` null-forgiving unless justified.
- Keep methods small; separate mapping/validation/persistence concerns.

---

## Do Not Do
- Do not add packages unless explicitly requested.
- Do not create circular project references.
- Do not bypass validation behavior by validating in controllers.
- Do not throw exceptions for expected validation/not-found flows.
- Do not expose Domain entities in Contracts.

---

## If Something Is Unclear
Default to:
- Add an interface in `Ecom.Application`
- Implement it in `Ecom.Infrastructure`
- Orchestrate via a MediatR handler returning `ErrorOr<T>`
- Validate via FluentValidation validator + pipeline behavior
- Map DTOs with Mapster

## C# 13 Features to Use
- File-scoped namespaces: `namespace Ecom.Application.Orders;`
- Primary constructors: `public class Handler(ISender sender, IMapper mapper)`
- Collection expressions: `List<int> ids = [1, 2, 3];`
- Required members: `public required string Name { get; init; }`

## Async/Await Best Practices
- Always pass CancellationToken to async methods
- Use `ConfigureAwait(false)` in library code (not needed in ASP.NET Core)
- Prefer `ValueTask<T>` for hot paths (optional optimization)