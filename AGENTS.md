# AI Agent Instructions — Invest Rule Engine

This file is the entry point for AI agents working in this repository.

Agents MUST read this file first and then load all referenced context files
before generating, modifying, or reviewing any code.

---

# AI Context Loading Procedure (MANDATORY)

When starting any task the agent MUST perform the following steps:

1. Read this file (`agents.md`)
2. Load project context from `.ai/context.md`
3. Load architecture rules from `.ai/architecture.md`
4. Load development workflow from `.ai/workflows/feature-development-flow.md`
5. Load current task context from `.ai/current-feature.md`
6. Load prompt templates from `.ai/prompts/`

Agents must follow all rules defined in those files.

---

# AI Context Files

The following files provide additional project context.

## Core Context

.ai/context.md  
.ai/architecture.md

## Workflow

.ai/workflows/feature-development-flow.md

## Current Task

.ai/current-feature.md

## Prompt Templates

Prompt templates are located in:

.ai/prompts/

These templates define how code should be generated for different architecture layers.

Available prompt categories include:

- Domain
- Application
- Infrastructure
- API
- Tests

Agents SHOULD follow these templates when implementing new functionality.

---

# Project Overview

This project is a backend system written in C# using .NET and Clean Architecture principles.

The system evaluates investment rules and business logic.

Primary goals:

- Maintain strict architectural boundaries
- Keep domain logic pure
- Prefer deterministic and regeneratable code
- Maintain long-term maintainability

Repository structure rules:

- Source code exists ONLY inside `/src`  
  - Core architecture layers live in:
    - `/src/Food.Domain`
    - `/src/Food.Application`
    - `/src/Food.Infrastructure`
    - `/src/Food.Api`
  - There is also a **shared project** `/src/Food.Share` used for cross-cutting/shared code that can be safely referenced from all layers. This project is **not** an additional architecture layer.
- Documentation exists ONLY inside `/docs`  
- AI context exists ONLY inside `/.ai`

Agents must respect this structure.

---

# Tech Stack

Language: C#  
Framework: .NET (latest LTS)

Architecture:

- Clean Architecture
- Domain Driven Design (DDD)

Testing:

- xUnit

Serialization:

- System.Text.Json

Code generation:

- Source Generators
- OpenAPI Generator

---

# Architecture Rules (STRICT)

Project layers (logical architecture layers):

- Domain
- Application
- Infrastructure
- API

Physical projects in `/src`:

- `Food.Domain` (Domain layer)
- `Food.Application` (Application layer)
- `Food.Infrastructure` (Infrastructure layer)
- `Food.Api` (API layer)
- `Food.Share` (**Shared library**, not a separate layer)

Dependency direction between **layers** MUST be:

- API → Application → Domain  
- Infrastructure → Application / Domain (implementations only)

The **shared project** `Food.Share` is a utility/shared library that:

- MAY be referenced by all other projects (Api, Application, Domain, Infrastructure).  
- MUST NOT depend on any of the architecture layers (no references to Api, Application, Domain, Infrastructure).  
- MUST NOT contain business logic, infrastructure logic, or anything that would violate Clean Architecture boundaries.

Typical contents of `Food.Share` include:

- Primitive abstractions (e.g., Result/Maybe, error codes) that are not domain-specific
- Cross-cutting helpers (e.g., simple guard clauses, basic type-safe wrappers)
- Simple, framework-independent utilities

Agents MUST treat `Food.Share` as **supporting code only**, never as a place to hide domain rules or infrastructure behavior.

---

## Forbidden Dependencies

The following are strictly forbidden:

- Domain referencing Infrastructure
- Domain depending on frameworks
- Controllers containing business logic
- Database context usage outside Infrastructure
- `Food.Share` referencing Domain, Application, Infrastructure, or Api

Agents must avoid introducing any architecture violations.

---

# Domain Layer Rules

The Domain layer contains pure business logic.

Allowed components include:

- Entities
- Value Objects
- Domain Services
- Domain Exceptions

Rules:

- Prefer immutability
- No DTOs
- No ORM attributes
- No HTTP logic
- No database logic
- No framework dependencies
- No direct dependency on API or Infrastructure

All business rules must exist only in the Domain layer.

---

# Application Layer Rules

The Application layer orchestrates use cases.

Responsibilities include:

- Use case orchestration
- Command and query handling
- Coordination of domain objects
- Definition of interfaces

Rules:

- No infrastructure implementations
- Depend only on abstractions
- Do not contain infrastructure logic
- Coordinate domain behavior but do not implement domain rules
- Can depend on `Food.Share` for shared primitives/utilities

---

# Infrastructure Layer Rules

Infrastructure contains external integrations.

Examples include:

- Database access
- API clients
- File system interactions
- External services

Responsibilities:

- Implement interfaces defined in the Application layer
- Provide persistence and integration with external systems

Infrastructure must not contain business logic.

It MAY depend on `Food.Share` for shared utilities, but MUST NOT push business rules into the shared project.

---

# API Layer Rules

The API layer exposes HTTP endpoints.

Responsibilities:

- Controllers
- Request mapping
- Response mapping

Rules:

- Controllers must remain thin
- No business logic
- Only call the Application layer
- Only handle input and output transformation
- MAY use DTOs and mapping helpers from `Food.Share` if they are generic and not domain-specific

---

# DTO Guidelines

DTOs must follow these principles:

- Immutable
- Simple data carriers
- No business logic
- No behavior

DTOs are used for communication between layers or external systems.

Domain-specific DTOs should remain in the API or Application layers.  
`Food.Share` should only contain DTO-like types if they are **generic and reusable**, not specific to this domain.

---

# Code Generation

Generated code must follow these rules:

- Deterministic
- Safe to delete and regenerate
- Clearly separated from handwritten code

Generated files must be placed in dedicated generated code locations.

Agents must never manually modify generated files.

---

# Coding Style

General coding principles:

- Prefer explicit code to implicit behavior
- Avoid unnecessary abstractions
- Keep classes small and focused
- Follow the single responsibility principle
- Use asynchronous programming for IO operations

Naming should remain consistent across the project.

---

# Testing

Testing should validate behavior rather than implementation details.

Preferred testing strategy:

- Domain unit tests
- Application layer tests

Avoid:

- testing private methods
- unnecessary mocking of domain objects

Tests should validate business rules and observable behavior.

`Food.Share` code should also be covered by tests where it provides meaningful behavior (e.g., Result types, common helpers).

---

# Feature Development Process (Agent Workflow)

When implementing new functionality agents must follow this process:

1. Identify the correct architecture layer
2. Start from the Domain layer if business logic is involved
3. Implement the Application layer use case
4. Add Infrastructure implementations if needed
5. Expose functionality through the API layer
6. Use `Food.Share` **only** for reusable, non-domain-specific helpers or primitives needed across layers.

Agents must never start development from Infrastructure.

---

# Optimization Priorities for Agents

Agents should optimize for the following:

1. Architectural correctness
2. Code readability
3. Long-term maintainability
4. Deterministic and regeneratable code
5. Clear separation of responsibilities