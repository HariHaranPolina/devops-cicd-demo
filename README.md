# DevOps CI/CD Pipeline Demo

A production-grade CI/CD pipeline demonstrating the full DevOps lifecycle — from code commit to automated cloud deployment.

[![CI/CD Pipeline](https://github.com/HariHaranPolina/devops-cicd-demo/actions/workflows/cicd.yml/badge.svg)](https://github.com/HariHaranPolina/devops-cicd-demo/actions/workflows/cicd.yml)
[![Docker](https://img.shields.io/badge/docker-ready-blue)](https://hub.docker.com)
[![.NET](https://img.shields.io/badge/.NET-8.0-purple)](https://dotnet.microsoft.com)

---

## Pipeline Overview

```
Developer pushes code
        ↓
┌─────────────────────────────────────────────────────────┐
│                  GitHub Actions CI/CD                   │
│                                                         │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌────────┐  │
│  │  Build   │→ │   Test   │→ │  Docker  │→ │ Deploy │  │
│  │ .NET 8   │  │  + Cover │  │  Build   │  │ Render │  │
│  │          │  │  -age    │  │  + Push  │  │  .com  │  │
│  └──────────┘  └──────────┘  └──────────┘  └────────┘  │
│                                                         │
│  On PR:   Build + Test only (no deploy)                 │
│  On main: Full pipeline including deploy                │
└─────────────────────────────────────────────────────────┘
```

---

## What This Demonstrates

| Capability | Implementation |
|---|---|
| CI pipeline | GitHub Actions — build, test, lint on every push |
| Automated testing | xUnit tests with code coverage reporting |
| Containerization | Multi-stage Docker build (optimized image size) |
| Container registry | Docker Hub push with versioned tags |
| CD pipeline | Auto-deploy to Render.com on merge to main |
| Health checks | `/health` and `/metrics` endpoints |
| Branch protection | PRs require passing CI before merge |
| Environment promotion | Dev → Prod promotion via branch strategy |

---

## API Endpoints

| Endpoint | Description |
|---|---|
| `GET /health` | Health check (used by deployment platform) |
| `GET /metrics` | App metrics (uptime, request count, version) |
| `GET /api/deployments` | List recent deployments |
| `POST /api/deployments` | Record a new deployment event |

---

## Tech Stack

- **.NET 8** Web API
- **GitHub Actions** CI/CD
- **Docker** multi-stage build
- **Docker Hub** container registry
- **Render.com** cloud deployment (free tier)
- **xUnit** automated testing

---

## Running Locally

```bash
# Run the API
cd src/DevOpsDemo.Api
dotnet run

# Run tests
cd tests/DevOpsDemo.Tests
dotnet test

# Run with Docker
docker build -t devops-demo .
docker run -p 8080:8080 devops-demo
```

---

## CI/CD Setup (for your own fork)

1. Fork this repo
2. Add these GitHub Secrets:
   - `DOCKER_USERNAME` — your Docker Hub username
   - `DOCKER_PASSWORD` — your Docker Hub password
   - `RENDER_API_KEY` — from Render.com dashboard
   - `RENDER_SERVICE_ID` — from Render.com service settings
3. Push to `main` — pipeline runs automatically

---

## Author

**Hari Haran Polina** — Senior DevOps / SRE Engineer · Atlanta, GA  
[GitHub](https://github.com/HariHaranPolina)
