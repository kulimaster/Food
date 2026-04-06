# Dependency Rules

This document defines strict dependency rules for the Invest Rule Engine.

These rules MUST be followed by both developers and AI agents.

---

## Architectural Layers

The system is structured using Clean Architecture:

- Domain
- Application
- Infrastructure
- API

---

## Dependency Direction

Dependencies MUST flow inward only:

API → Application → Domain

Infrastructure may depend on Application and Domain
to implement interfaces.

Domain must not depend on any outer layer.

---

## Layer Responsibilities

### Domain

Contains pure business logic.

Allowed:
- entities
- value objects
- domain services
- domain exceptions

Forbidden:
- database access
- HTTP clients
- logging frameworks
- ORM attributes
- configuration access

Domain must be framework-independent.

---

### Application

Defines use cases and orchestration.

Allowed:
- commands and queries
- handlers
- interfaces (repositories/services)
- validation

Forbidden:
- direct infrastructure implementations
- database access
- HTTP logic

Application coordinates domain logic but does not implement infrastructure.

---

### Infrastructure

Provides implementations for external concerns:

- database persistence
- external APIs
- file system
- messaging

Infrastructure implements interfaces defined in Application.

Business logic must never live here.

---

### API

Responsible only for:

- HTTP endpoints
- request/response mapping
- calling Application layer

Controllers must remain thin.

---

## Allowed References (Summary)

| From | Allowed To Reference |
|------|----------------------|
| Domain | (none) |
| Application | Domain |
| Infrastructure | Application, Domain |
| API | Application |

---

## Forbidden Patterns

The following are architectural violations:

- Domain referencing Infrastructure
- Business logic inside Controllers
- DbContext used outside Infrastructure
- Application referencing concrete implementations
- Generated code modified manually

---

## Code Placement Rules

- Business rules → Domain
- Use cases → Application
- External integrations → Infrastructure
- Transport layer → API

If unsure, prefer moving logic inward.

---

## Rule of Thumb

The closer code is to the Domain layer,
the more stable and long-lived it should be.

Infrastructure code is replaceable.
Domain code is permanent.