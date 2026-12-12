# IData Model

```mermaid
flowchart TD
   IData["IData"]
   IAlloy["IAlloy"]
   IItem["IItem"]
   IOre["IOre"]
   IPlanet["IPlanet"]
   IProject["IProject"]
   IRecipe["IRecipe"]

   ICraftable["ICraftable"]
   INamed["INamed<br/>Name: string"]
   IResource["IResource<br/>Value: string"]
   IResearchable["IResearchable<br/>Requirements: IReadOnlyCollection&lt;string&gt;"]
   IUnlockable["IUnlockable<br/>Cost: string"]

   IData -->|Alloys: IReadOnlyCollection&lt;IAlloy&gt;| IAlloy
   IData -->|Items: IReadOnlyCollection&lt;IItem&gt;| IItem
   IData -->|Ores: IReadOnlyCollection&lt;IOre&gt;| IOre
   IData -->|Planets: IReadOnlyCollection&lt;IPlanet&gt;| IPlanet
   IData -->|Projects: IReadOnlyCollection&lt;IProject&gt;| IProject
   ICraftable -->|Recipes: IReadOnlyCollection&lt;IRecipe&gt;| IRecipe

   IAlloy -.->|inherits| ICraftable
   IAlloy -.->|inherits| INamed
   IAlloy -.->|inherits| IResource

   IItem -.->|inherits| ICraftable
   IItem -.->|inherits| INamed
   IItem -.->|inherits| IResource

   IOre -.->|inherits| INamed
   IOre -.->|inherits| IResource

   IPlanet -.->|inherits| IResearchable
   IPlanet -.->|inherits| IUnlockable
   IPlanet -->|Output: IReadOnlyDictionary&lt;string, string&gt;| StringPair["string → string"]

   IProject -.->|inherits| ICraftable
   IProject -.->|inherits| INamed
   IProject -.->|inherits| IResearchable

   IRecipe -.->|inherits| INamed
   IRecipe -.->|inherits| IResearchable
   IRecipe -->|Ingredients: IReadOnlyDictionary&lt;string, string&gt;| StringPair
```
