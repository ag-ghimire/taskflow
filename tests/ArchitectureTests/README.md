# Architecture Testing Rules

This directory contains architecture tests using **ArchUnitNET**. These tests enforce the design and architectural integrity of the **TaskFlow** project.

Below is a reference of all implemented architectural rules, formatted in YAML for clarity and future reference.

## 📋 Architectural Rules (YAML)

```yaml
architecture_rules:
  layer_dependencies:
    - rule: "Domain layer must be independent of Infrastructure"
      namespaces:
        source: "TaskFlow.*.Domain"
        forbidden_target: "TaskFlow.(Persistence|Messaging|External)"
      rationale: "Domain logic should not depend on technical implementation details."
    
    - rule: "Domain layer must be independent of API"
      namespaces:
        source: "TaskFlow.*.Domain"
        forbidden_target: "TaskFlow.API"
      rationale: "Core logic should not have knowledge of the presentation layer."

    - rule: "Infrastructure must be independent of API"
      namespaces:
        source: "TaskFlow.(Persistence|Messaging|External)"
        forbidden_target: "TaskFlow.API"
      rationale: "Infrastructure should serve the domain, not the API directly."

  module_isolation:
    - rule: "Functional modules must be isolated from each other"
      modules: ["Users", "Projects", "Tasks", "AI", "Reporting"]
      constraint: "No direct dependency between separate functional modules."
      rationale: "Loose coupling encourages independent development and scaling."

    - rule: "Modules must not depend on AppHost"
      namespaces:
        source: "TaskFlow.(Users|Projects|Tasks|AI|Reporting)"
        forbidden_target: "TaskFlow.AppHost"
      rationale: "Functional logic should not depend on the orchestrator."

  naming_conventions:
    - rule: "Interfaces must start with 'I'"
      pattern: "^I.*"
    
    - rule: "Domain Events must end with 'Event'"
      base_type: "IDomainEvent"
      pattern: ".*Event$"
    
    - rule: "CQRS Commands must end with 'Command'"
      base_type: "ICommand"
      pattern: ".*Command$"
    
    - rule: "CQRS Queries must end with 'Query'"
      base_type: "IQuery"
      pattern: ".*Query$"
    
    - rule: "Handlers must end with 'Handler'"
      namespace: ".*Handlers.*"
      pattern: ".*Handler$"
    
    - rule: "DTOs must end with 'Dto'"
      namespace: ".*DTOs.*"
      pattern: ".*Dto$"

  dependency_injection:
    - rule: "Service fields must be private and readonly"
      target_class_suffix: "Service"
      constraint: "All fields marked private readonly"
      rationale: "Ensures proper encapsulation and immutability of injected dependencies."

    - rule: "Services must have public constructors"
      target_class_suffix: "Service"
      constraint: "Constructor visibility: public"
      rationale: "Required for Microsoft.Extensions.DependencyInjection."

  api_conventions:
    - rule: "Controllers must inherit from BaseController"
      target_class_suffix: "Controller"
      base_class: "TaskFlow.API.Controllers.BaseController"
    
    - rule: "Controllers must reside in the API Controllers namespace"
      target_namespace: "TaskFlow.API.Controllers.*"
```

## 🧪 Running Tests

To run the architecture tests locally:

```bash
dotnet test tests/ArchitectureTests/TaskFlow.ArchitectureTests.csproj
```
