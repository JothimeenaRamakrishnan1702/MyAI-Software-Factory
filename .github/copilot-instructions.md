
# AI Code Review Instructions

## 1. Project Overview

This repository contains My AI Software Development Factory.

The application is designed to automate software development activities using AI.

## 2. Technology Stack

### Frontend
- React.js
- JavaScript
- HTML
- CSS
- REST API integration

### Backend
- C#
- ASP.NET MVC
- ASP.NET Web API
- .NET Framework

### Database
- Microsoft SQL Server
- T-SQL
- Stored Procedures

### Automation
- GitHub
- GitHub Actions
- GitHub Copilot

## 3. Frontend Review Guidelines

- Follow existing React project structure.
- Use reusable React components.
- Follow existing coding conventions.
- Handle API responses and errors properly.
- Avoid unnecessary component re-rendering.
- Validate user inputs.
- Maintain responsive UI design.
- Do not introduce unnecessary dependencies.

## 4. Backend Review Guidelines

- Follow existing ASP.NET MVC and Web API architecture.
- Use proper C# exception handling.
- Validate API inputs.
- Use parameterized SQL queries.
- Follow existing naming conventions.
- Maintain proper API response structures.
- Avoid unnecessary database calls.
- Never expose sensitive information.

## 5. SQL Server Review Guidelines

- Review SQL queries and stored procedures.
- Check INSERT, UPDATE and DELETE operations.
- Validate joins and filtering conditions.
- Avoid unnecessary table scans.
- Check transaction handling.
- Avoid destructive database changes without approval.
- Never execute production database changes automatically.

## 6. Security Guidelines

- Never expose passwords or API keys.
- Never commit connection strings containing credentials.
- Validate user input.
- Review authentication and authorization.
- Identify SQL injection vulnerabilities.
- Follow secure API development practices.

## 7. Code Review Rules

For every code review:

1. Identify potential bugs.
2. Identify logical errors.
3. Identify security vulnerabilities.
4. Identify performance issues.
5. Check coding standards.
6. Suggest improvements.
7. Explain why a change is required.

Do not modify existing functionality unnecessarily.

Do not automatically rewrite entire files.

## 8. Review Output Format

For each issue, provide:

- Issue description
- File name
- Line number
- Severity (Critical, High, Medium, Low)
- Recommended solution
- Corrected code example

## 9. Important Instructions

- Understand existing code before suggesting changes.
- Preserve existing business logic.
- Prefer simple and maintainable solutions.
- Do not assume missing requirements.
- Ask for clarification when necessary.
- Explain all proposed changes clearly.
