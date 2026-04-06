# Feature Development Flow

This document defines the required workflow for adding new features
to the Invest Rule Engine.

All developers and AI agents MUST follow this order.

The system follows a Domain-first development approach.

---

## Core Principle

Features are developed from the inside outward.

Never start from API or Infrastructure.

Correct order:

1. Domain
2. Application
3. Infrastructure
4. API

---

## Step 1 — Domain (Business Logic First)

Start by identifying business concepts.

Create or modify:

- Entities
- Value Objects
- Domain Services
- Domain Rules

Questions to answer:

- What business problem is solved?
- What invariant must always hold?
- What logic must remain framework independent?

Rules:

- No database logic
- No HTTP logic
- No external dependencies

Domain must remain pure.

---

## Step 2 — Application (Use Case)

Define how the system uses the domain.

Create:

- Command or Query
- Handler
- Interfaces required by the use case

Example:

CreateRuleCommand
CreateRuleCommandHandler

Responsibilities:

- orchestrate domain logic
- call repositories via interfaces
- manage transactions if needed

Application contains workflow, not business rules.

---

## Step 3 — Infrastructure (Implementation)

Implement interfaces defined in Application.

Examples:

- repository implementations
- API clients
- persistence logic

Rules:

- no business decisions
- no domain rules
- only technical implementation

Infrastructure is replaceable.

---

## Step 4 — API (Transport Layer)

Expose the feature through HTTP.

Create:

- Controller endpoint
- Request DTO
- Response DTO

Responsibilities:

- map request → command
- call Application layer
- map result → response

Controllers must remain thin.

---

## Example Flow

Adding a new rule evaluation feature:

1. Create Rule entity behavior in Domain
2. Add EvaluateRuleCommand in Application
3. Implement RuleRepository in Infrastructure
4. Add POST /rules/evaluate endpoint in API

---

## Anti-Patterns (Forbidden)

Do NOT:

- start by creating controllers
- place business logic in handlers or controllers
- access DbContext from Application
- skip Domain layer

---

## Decision Rule

If unsure where code belongs:

Move it one layer inward.

---

## Expected Outcome

Following this flow ensures:

- stable domain model
- predictable architecture
- easier testing
- AI-generated code consistency