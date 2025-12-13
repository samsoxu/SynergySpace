# SynergySpace Documentation

This directory contains all technical documentation for the SynergySpace project.

## 📚 Documentation Structure

### `/adrs` - Architecture Decision Records

Documents **WHY** we made each architectural choice. Read these to understand the reasoning behind technical decisions.

**Current ADRs:**

- [ADR-001: Monolith First Approach](adrs/ADR-001-monolith-first.md) - Why V1 starts as a single application

### `/diagrams` - Architecture & Flow Diagrams

Visual documentation showing system architecture and request flows.

**Diagram Types:**

- Architecture diagrams (services, databases, infrastructure)
- Sequence diagrams (step-by-step flows for critical operations)
- Data model diagrams (entity relationships)

### `/runbooks` - Operational Guides

How to run, debug, and troubleshoot each service.

### `/setup` - Setup Guides

Instructions for setting up local development environment.

## 🎯 Documentation Philosophy

1. **Start Simple**: Document when it adds value, not because it's "required"
2. **Living Documentation**: Keep docs close to code, update them as code changes
3. **Self-Documenting Code**: Good test names and clear code > long explanations
4. **Version with Code**: All docs in Git, reviewed in PRs like code

## 📖 Quick Links

- [System Design (Notion)](https://www.notion.so/SynergySpace-Blog-Notes-System-Design-2c5dc89832ec819b988cd6edb9209325)
- [Main Repository README](../README.md)
- [ADR Template](adrs/template.md)
- [Runbook Template](runbooks/template.md)

## 🚀 Getting Started

New to the project? Read in this order:

1. [Main README](../README.md) - Project overview
2. [ADR-001](adrs/ADR-001-monolith-first.md) - Why we start with a monolith
3. [Local Development Setup](setup/local-development.md) - How to run locally
4. Architecture diagram for current version (V1, V2, V3, or V4)

## 📝 Contributing to Documentation

When making significant architectural changes:

1. Write an ADR first (use the template)
2. Update relevant diagrams
3. Update runbooks if operational changes
4. Update README if project structure changes

## 🔍 Finding What You Need

| I want to...                               | Look here                                       |
| ------------------------------------------ | ----------------------------------------------- |
| Understand why we chose X over Y           | `/adrs`                                         |
| See how a request flows through the system | `/diagrams` (sequence diagrams)                 |
| Run a service locally                      | `/runbooks`                                     |
| Set up my dev environment                  | `/setup`                                        |
| Understand the API contracts               | Swagger UI at `/swagger` (when service running) |
