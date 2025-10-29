---
description: Rules for building the console user interface
globs:
- "**/*"
alwaysApply: true
---
- Design a main menu with numbered options (e.g., Register, Login, Search Vehicle, Exit, etc.).  
- After login, display role-specific menus:  
  - Administrator → full CRUD menu  
  - User → view/search-only menu  
- Keep the menu running in a loop until the user chooses to exit.  
- Always print clear instructions for input (e.g., “Enter VIN” or “Select an option”).  
- Handle invalid input gracefully (wrong menu number, wrong format, etc.).  
- Use `Console.Clear()` when switching screens or updating menus for better UX.
