# ADR 001: Overall architecture

Status: Accepted
Date: 2026-12-21

## Context
Suppliers need to submit a security checklist and get a risk score. The system must be secure by default and show compliance-minded design.

## Options considered
1. One app that does everything
2. A C# API plus a separate worker connected by a queue

## Decision
Start with option 1 (scoring inside the API) to ship fast, then move scoring to an event-driven Python worker on Azure Service Bus.

## Consequences
The first version ships sooner. The later migration shows a zero-downtime replacement, and a queue lets scoring scale and retry on its own.
