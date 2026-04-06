# Domain Glossary — Invest Rule Engine

This glossary defines key terms used across the project.  
All developers and AI agents MUST use these terms consistently.

---

## Core Concepts

**Investment Rule**  
A deterministic business rule that evaluates input data and produces a result.  
- Pure logic, side-effect free  
- May reference multiple domain entities

**Condition**  
A single boolean expression or predicate evaluated as part of a rule.  
- Example: Account balance > 1000  
- Should be reusable across rules

**Evaluation**  
The process of applying an Investment Rule to a given set of data.  
- Produces a `Result` object  
- Must be deterministic

**Result**  
The output of an Evaluation.  
- Typically: Pass/Fail, Score, or Recommendation

**Rule Engine**  
The core system that executes all Investment Rules.  
- Coordinates Domain and Application layers  
- Does not contain external integration logic

**Entity**  
A domain object with identity and lifecycle.  
- Contains core business logic

**Value Object**  
An immutable domain object that represents a concept without identity.  
- Examples: Money, Percentage, DateRange

**Domain Service**  
A stateless service containing domain logic not belonging to a single entity.  
- Example: RuleEvaluatorService

**Application Command / Query**  
- Command: performs an action that may change state  
- Query: retrieves data, does not change state

**Handler**  
The class that executes a Command or Query.  
- Calls Domain objects  
- Coordinates Application workflow

---

## Conventions

- Always use these terms for class and method names.  
- Avoid synonyms that may confuse AI or team members.  
- Commands, Handlers, Entities, and Value Objects should follow these names.  
- Example: `EvaluateInvestmentRuleCommand`, `EvaluateInvestmentRuleCommandHandler`

---

## Forbidden

- Do not create ad-hoc names for similar concepts.  
- Do not mix domain language with technical terms in Domain layer.  
- Always consult this glossary before adding new terms.