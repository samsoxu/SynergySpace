# Architecture Decision Records (ADRs)

This directory contains records of architectural decisions made for SynergySpace.

## What is an ADR?

An Architecture Decision Record (ADR) documents an important architectural decision along with its context and consequences. ADRs help us:
- Remember **why** we made decisions (not just what)
- Share knowledge with future contributors
- Review decisions as the project evolves
- Learn from our choices (both good and bad)

## ADR Format

Each ADR follows this structure:
- **Context**: What issue are we facing?
- **Decision**: What did we decide?
- **Consequences**: What are the positive/negative outcomes?
- **Alternatives Considered**: What else did we consider and why?

See [template.md](template.md) for the full template.

---

## ADR Index

### V1: Monolith Foundation

#### [ADR-001: Start with Monolith First](ADR-001-monolith-first.md)
**Status:** ✅ Accepted  
**Date:** 2025-12-13  
**Summary:** Begin with a monolithic application to learn fundamentals before adding distributed complexity.

**Key Points:**
- Single ASP.NET Core MVC app with one database
- Learn MVC patterns, EF Core, authentication first
- Will split into services in V2 when we understand domain

**Why:** "Start Simple, Justify Complexity" - split services when we can articulate **WHY** based on real problems, not trends.

---

### V2: Service Separation (Coming Soon)

#### ADR-002: When to Split Auth Service _(Planned)_
**Status:** 🟡 Proposed  
**Date:** TBD (After V1 completion)

**Questions to Answer:**
- What specific problems in V1 justify splitting Auth into separate service?
- What metrics show it's time to split?
- What will be harder after the split?

#### ADR-003: Database Separation Strategy _(Planned)_
**Status:** 🟡 Proposed  
**Date:** TBD (After V1 completion)

**Questions to Answer:**
- Why AuthDB separate from NotesDB?
- How to handle cross-database queries?
- What about transactions spanning databases?

---

### V3: Publishing & Events (Coming Soon)

#### ADR-004: Event-Driven vs Synchronous Publishing _(Planned)_
**Status:** 🔴 Not Started  
**Date:** TBD (After V2 completion)

**Decision:** Synchronous calls vs event queue for publishing flow

#### ADR-005: Redis Cache Strategy _(Planned)_
**Status:** 🔴 Not Started  
**Date:** TBD (After V2 completion)

**Decision:** What to cache, TTL, invalidation strategy

---

### V4: Production Hardening (Coming Soon)

#### ADR-006: Observability Stack Selection _(Planned)_
**Status:** 🔴 Not Started  
**Date:** TBD (After V3 completion)

**Decision:** OpenTelemetry, Serilog, metrics, dashboards

#### ADR-007: Resilience Patterns _(Planned)_
**Status:** 🔴 Not Started  
**Date:** TBD (After V3 completion)

**Decision:** Retry logic, circuit breakers, timeout policies

---

## Creating a New ADR

### When to Write an ADR

Write an ADR when making decisions that:
- **Affect system structure** (new service, database, queue)
- **Are hard to reverse** (database schema, API contracts)
- **Have significant trade-offs** (consistency vs availability)
- **Need team alignment** (technology choices)

### How to Write an ADR

1. **Copy the template:**
   ```bash
   cp template.md ADR-XXX-short-title.md
   ```

2. **Fill in the sections:**
   - Context: What problem are we solving?
   - Decision: What did we decide?
   - Consequences: Positive, negative, neutral outcomes
   - Alternatives: What else did we consider?

3. **Get feedback** (if working with team)

4. **Update status:**
   - 🟡 Proposed → 🔵 Accepted → 🟢 Implemented
   - Or: 🔴 Rejected / ⚪ Superseded

5. **Update this index**

---

## ADR Lifecycle

```
Proposed → Accepted → Implemented
    ↓           ↓
 Rejected   Deprecated
            (Superseded by ADR-YYY)
```

### Status Definitions

| Status | Meaning |
|--------|---------|
| 🟡 **Proposed** | Under consideration, not yet decided |
| ✅ **Accepted** | Decision made, implementation pending |
| 🟢 **Implemented** | Decision implemented in code |
| 🔴 **Rejected** | Considered but decided against |
| ⚪ **Deprecated** | No longer relevant, superseded |

---

## Reviewing ADRs

### When to Review

- **Scheduled:** Review all ADRs 6 months after implementation
- **Triggered:** When experiencing pain points or new requirements

### Review Questions

1. Did we achieve the expected benefits?
2. Were the negative consequences worse than expected?
3. Would we make the same decision today?
4. What did we learn?
5. Should this ADR be superseded?

### Example Review Process

```markdown
## Review (2026-06-13)

**Reviewer:** Samuel Erlangga
**Status:** Still Accepted

**Review Notes:**
- ✅ Monolith first was correct: learned domain well
- ✅ Split to services in V2 was justified by real pain
- ⚠️ Underestimated complexity of backlink parsing
- 📝 Would add caching layer earlier next time

**Decision:** Keep as-is, document learnings in ADR-002
```

---

## Resources

- [Michael Nygard - Documenting Architecture Decisions](https://cognitect.com/blog/2011/11/15/documenting-architecture-decisions)
- [ADR GitHub Organization](https://adr.github.io/)
- [Template used in this project](template.md)

---

**Questions about ADRs?** Ask yourself: "Will I remember why we made this decision in 6 months?" If no, write an ADR.
