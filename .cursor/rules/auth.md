---
description: Authentication and authorization implementation
globs:
- "**/*"
alwaysApply: true
---
- Implement secure authentication: store passwords as hashes (e.g., using BCrypt or built-in ASP.NET Identity).  
- Create a `User` entity with fields: Id, Username, PasswordHash, and Role.  
- Implement user registration and login through the console (prompting for username and password).  
- Define two roles: **Administrator** and **User**.  
  - Administrator: can create, update, and delete vehicles.  
  - User: can only view and search.  
- After login, adjust the displayed menu and allowed actions according to the user’s role.
