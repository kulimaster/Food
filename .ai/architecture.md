# Architecture Summary

The project uses Clean Architecture.

Layers:
- Domain: business logic
- Application: use cases
- Infrastructure: integrations
- API: HTTP interface

Dependency direction:

API → Application → Domain
Infrastructure → Application/Domain