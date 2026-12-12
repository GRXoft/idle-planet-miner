# Data Model

```mermaid
flowchart TD
    subgraph Simple
        quantity["quantity<br/>string: arbitrary quantity"]
        cash["cash<br/>string: arbitrary cash amount"]
    end
    subgraph Abstract
        researchable["researchable<br/>tech: project[] (required list)"]
        unlockable["unlockable<br/>unlock: cash (required)"]
        resource["resource<br/>value: cash (required)"]
        ingredient["ingredient"]
        craftable["craftable<br/>ingredients: ingredient[]"]
    end
    subgraph Concrete
        planet["planet<br/>output: list of { ore: ore (required), quantity: quantity (required) }"]
        project["project"]
        alloy["alloy"]
        item["item"]
        ore["ore"]
    end
    subgraph Constraints
        ingredientConstraint["At least one ingredient"]
        emptyTechConstraint["Tech requirements may be empty"]
    end
    planet -->|is a| researchable
    planet -->|is an| unlockable
    project -->|is a| researchable
    alloy -->|is an| unlockable
    item -->|is an| unlockable
    planet -->|output.ore| ore
    planet -->|output.quantity| quantity
    ore -->|is an ingredient| ingredient
    alloy -->|is an ingredient| ingredient
    item -->|is an ingredient| ingredient
    ore -->|is a| resource
    alloy -->|is a| resource
    item -->|is a| resource
    alloy -->|is a| craftable
    item -->|is a| craftable
    project -->|is a| craftable
    craftable -->|ingredients| ingredient
    craftable -.->|constraint| ingredientConstraint
    researchable -.->|constraint| emptyTechConstraint
    researchable -->|tech| project
    unlockable -->|unlock| cash
    resource -->|value| cash
```
