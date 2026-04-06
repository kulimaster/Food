# ADR 001: Use Clean Architecture

## Status
Accepted

## Context
The system contains complex business rules that must remain stable
even if frameworks or persistence change.

## Decision
We adopt Clean Architecture with strict dependency rules.

## Consequences
+ Domain remains framework independent
+ Easier testing
+ Higher initial structure cost