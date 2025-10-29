---
description: Vehicle data model definition
globs:
- "**/*"
alwaysApply: true
---
- Define a `Car` class with the following properties:  
  `VIN` (string, unique ID),  
  `EnginePower` (int),  
  `BodyType` (enum or string),  
  `Doors` (int),  
  `Manufacturer` (string),  
  `Year` (int).  
- Mark `VIN` as a unique key (or add a separate primary key property `Id`).  
- Apply validation attributes: `[Required]`, `[MaxLength(17)]` for VIN; ensure positive values for `EnginePower` and `Doors`; and validate `Year` (e.g., >= 1886).  
- Prefer an enum for `BodyType` (e.g., Sedan, Hatchback, SUV, etc.) — or a string if flexibility is needed.  
- Override `ToString()` in the `Car` class to display car information neatly in the console.
