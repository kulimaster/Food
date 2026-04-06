# Feature Development Flow — Invest Rule Engine

This document defines the **step-by-step process** for adding any new feature to the system.

It is designed for AI-assisted development, ensuring consistency and safety.

---

## Step 0 — Feature Definition
1. Create or update `.ai/current-feature.md` with:
   - Feature name
   - Purpose
   - Input and output
   - Domain entities involved
2. Commit the feature intent file.
3. This file serves as the **single source of truth** for AI during generation.

---

## Step 1 — Domain Layer
- Use `prompt-domain.md`.
- Generate only:
  - Entities
  - Value Objects
  - Domain Services
  - Core rules / evaluation methods
- Ensure:
  - No external dependencies (DB, HTTP, Infrastructure)
  - Code is pure and testable
- Review and commit.
- Write unit tests for domain logic if needed.

---

## Step 2 — Application Layer
- Use `prompt-application.md`.
- Generate only:
  - Commands / Queries
  - Handlers
  - Interfaces required for domain orchestration
- Ensure:
  - No implementation of infrastructure
  - Correct use of domain entities
- Review and commit.
- Write unit tests for application layer.

---

## Step 3 — Infrastructure Layer
- Use `prompt-infrastructure.md`.
- Generate only:
  - Implementations of interfaces from Application
  - Repositories, API clients, adapters
- Ensure:
  - Domain logic remains in Domain
  - Test infrastructure implementations
- Review and commit.

---

## Step 4 — API Layer
- Use `prompt-api.md`.
- Generate only:
  - Controllers
  - DTOs
  - HTTP endpoints
- Ensure:
  - Controllers remain thin
  - Proper mapping from request → Command → Handler → Response
- Review and commit.

---

## Step 5 — Tests
- Use `prompt-tests.md`.
- Generate only tests for the current feature layer:
  - Domain tests
  - Application tests
  - Infrastructure tests
  - API integration tests if needed
- Review and commit.

---

## Step 6 — Documentation
- Update docs if new entities, commands, or handlers were added.
- Update ADRs if new architectural decisions were made.
- Include any explanations or assumptions relevant for future development.
- Commit documentation.

---

## Notes for AI
- Always refer to:
  - `.ai/context.md` → project-wide context
  - `.ai/current-feature.md` → feature intent
- Generate code **layer by layer**, never all layers at once.
- Respect terminology from `glossary.md`.
- Keep each layer **independent, testable, and reviewable**.
- After each step, run tests and review manually before proceeding.

---

## Optional
- For larger features, you can split Domain + Application into substeps to maintain control.
- Use `.ai/context.md` to keep AI aware of **overall project state**.