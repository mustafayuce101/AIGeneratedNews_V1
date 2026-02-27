<div align="center">

# NewsplatformV1

**An open-source, production-ready news publishing platform built on clean architecture principles.**

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![Next.js](https://img.shields.io/badge/Next.js-15.1-000000?style=flat-square&logo=nextdotjs)](https://nextjs.org/)
[![React](https://img.shields.io/badge/React-19.0-61DAFB?style=flat-square&logo=react)](https://react.dev/)
[![TypeScript](https://img.shields.io/badge/TypeScript-5.0-3178C6?style=flat-square&logo=typescript)](https://www.typescriptlang.org/)
[![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)](LICENSE)

[Getting Started](#getting-started) • [Architecture](#architecture) • [API Reference](#api-reference) • [Contributing](#contributing)

</div>

---

## Overview

NewsplatformV1 is a fully-featured, headless news content management platform designed for editorial teams. It ships with a public-facing web portal, a role-based CMS dashboard, a RESTful API, and an AI-powered news aggregation pipeline — all built on a clean architecture foundation that separates domain logic from infrastructure concerns.

The project is intended as both a production-ready starting point for news organizations and a reference implementation of clean architecture in the .NET ecosystem.

---

## Features

### Content Management
- **Article lifecycle management** — Draft → Pending Review → Published workflow with role-based gating
- **Scheduled publishing** — Set future publish dates; a background service auto-publishes on time
- **Article versioning** — Every publish creates an immutable snapshot for audit and rollback
- **Multiple content types** — Standard article, video post, gallery, and live blog formats
- **Live blogging** — Real-time entry updates with pin and breaking-news flags
- **Rich text editor** — TipTap-powered WYSIWYG editor in the CMS with image, link, and formatting support

### AI-Powered Aggregation
- **Feed extraction** — Parses RSS/Atom feeds and raw HTML pages; fetches full article body when feed content is truncated
- **LLM rewriting** — Synthesizes multiple sources via OpenAI GPT-4o-mini into an original draft; never copy-pastes source material
- **Uncertainty flagging** — Unverified claims are automatically marked `[UNVERIFIED: ...]` in generated drafts
- **Safe-by-default** — AI pipeline only creates drafts; a human editor must approve before publication
- **Rate-limit resilience** — Exponential backoff on OpenAI 429 responses (up to 4 retries)

### SEO & Discovery
- **Built-in SEO analysis** — Scores articles 0–100 with actionable hints (Info / Warning / Critical severity)
- **Per-article SEO fields** — Meta title, meta description, canonical URL, focus keyword
- **Auto slug generation** — URL-safe slugs generated from titles, sanitized and length-capped
- **Category SEO** — Separate meta fields per category

### Media Management
- **File upload** — Images (JPEG, PNG, WebP, GIF), video (MP4, WebM), and documents (PDF); 50 MB cap
- **Metadata editing** — Alt text and caption editable after upload
- **Public URL generation** — Uploaded assets served from `wwwroot/media` via static file middleware

### Users & Security
- **Role-based access control** — `Admin` and `Editor` roles with fine-grained endpoint authorization
- **JWT authentication** — Stateless Bearer token auth with configurable expiry, issuer, and audience
- **User management** — Create, deactivate, and assign/remove roles from the CMS
- **Audit logging** — Every create/update/delete action is logged with user, IP, user-agent, and before/after values

### Page Builder
- **Flexible layouts** — Drag-and-drop-ready content blocks per page (stored as ordered JSON config)
- **Block types** — Hero, Featured Articles, Category Feed, Latest News, Advertisement, Custom HTML, Newsletter, Breaking News
- **Home page flag** — Designate any layout as the site home page

### Platform
- **Hierarchical categories** — Unlimited nesting depth with navigation item support
- **Background job queue** — `System.Threading.Channels`-backed bounded queue (capacity 200) for async workloads
- **Response caching** — Public endpoints cached at the HTTP layer (articles: 5 min, categories: 10 min)
- **CORS** — Configurable allowed origins for multi-frontend deployments
- **Swagger UI** — Full interactive API documentation in development mode

---

## In Development

The following features are planned or actively in progress for upcoming releases:

| Feature | Status | Notes |
|---|---|---|
| Full test coverage | In Progress | Placeholder test projects exist; unit and integration tests pending |
| Public web portal | In Progress | Home page and article detail pages exist; category browsing, pagination, and search UI in progress |
| Navigation management UI | Planned | CMS page for managing `NavigationItem` hierarchy |
| Category feed pages | Planned | Dynamic `/{category}` route on the web portal |
| Media library UI | Planned | Grid view, search, and bulk delete in the CMS |
| Site settings UI | Planned | Key-value editor for `SiteSettings` in the CMS |
| Page layout builder UI | Planned | Drag-and-drop `ContentBlock` editor in the CMS |
| Live blog UI | Planned | Real-time entry stream on the public portal |
| PostgreSQL migration guide | Planned | Documented switch from SQLite to PostgreSQL for production |
| Docker / Docker Compose | Planned | Containerised local and production setup |
| Refresh token support | Planned | Extend JWT flow with refresh token rotation |
| Email notifications | Planned | Notify editors on article review/rejection |
| Full-text search | Planned | Integration with a search index (Meilisearch or Elasticsearch) |
| Webhooks | Planned | Outbound events on article publish |

---

## Architecture

NewsplatformV1 follows **Clean Architecture** with four layers. Dependencies point inward: Infrastructure and API depend on Application; Application depends on Domain; Domain has no outward dependencies.

```
┌─────────────────────────────────────────────────────┐
│                    Presentation                      │
│         NewsPlatform.API  (ASP.NET Core)             │
│   Controllers · Middleware · Swagger · JWT Auth      │
└───────────────────────┬─────────────────────────────┘
                        │
┌───────────────────────▼─────────────────────────────┐
│                   Application                        │
│            NewsPlatform.Application                  │
│    Services · DTOs · Validators · Interfaces         │
└───────────────────────┬─────────────────────────────┘
                        │
┌───────────────────────▼─────────────────────────────┐
│                 Infrastructure                       │
│           NewsPlatform.Infrastructure                │
│  EF Core · Repositories · Identity · Background Jobs │
│                                                      │
│           NewsPlatform.AIAgent                       │
│        Feed Extractor · LLM Rewriter · Pipeline      │
└───────────────────────┬─────────────────────────────┘
                        │
┌───────────────────────▼─────────────────────────────┐
│                     Domain                           │
│              NewsPlatform.Domain                     │
│      Entities · Enums · Events · Interfaces          │
└─────────────────────────────────────────────────────┘
```

### Directory Structure

```
NewsplatformV1/
├── src/
│   ├── NewsPlatform.API/                  # Entry point — controllers, middleware, DI setup
│   │   ├── Controllers/
│   │   │   ├── AuthController.cs
│   │   │   ├── CMS/                       # Protected CMS endpoints
│   │   │   │   ├── ArticlesController.cs
│   │   │   │   ├── CategoriesController.cs
│   │   │   │   ├── UsersController.cs
│   │   │   │   ├── MediaController.cs
│   │   │   │   ├── AgentController.cs
│   │   │   │   └── JobQueueController.cs
│   │   │   └── Public/                    # Unauthenticated read endpoints
│   │   │       ├── ArticlesController.cs
│   │   │       └── CategoriesController.cs
│   │   ├── Middleware/
│   │   ├── Properties/launchSettings.json
│   │   ├── appsettings.json
│   │   └── Program.cs
│   │
│   ├── NewsPlatform.Application/          # Business logic, no infrastructure concerns
│   │   ├── Services/                      # Service interfaces
│   │   ├── DTOs/                          # Request / response models
│   │   └── Validators/                    # FluentValidation rules
│   │
│   ├── NewsPlatform.Infrastructure/       # EF Core, Identity, file storage, background jobs
│   │   ├── Data/
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── DbSeeder.cs
│   │   │   └── Migrations/
│   │   ├── Repositories/
│   │   ├── Services/                      # Service implementations
│   │   ├── Identity/
│   │   └── BackgroundJobs/
│   │       ├── BackgroundJobQueue.cs
│   │       ├── QueuedHostedService.cs
│   │       └── ScheduledPublishingService.cs
│   │
│   ├── NewsPlatform.Domain/               # Pure domain — no framework dependencies
│   │   ├── Entities/
│   │   │   ├── Article.cs
│   │   │   ├── ArticleVersion.cs
│   │   │   ├── Category.cs
│   │   │   ├── Tag.cs
│   │   │   ├── Media.cs
│   │   │   ├── LiveBlogEntry.cs
│   │   │   ├── PageLayout.cs
│   │   │   ├── NavigationItem.cs
│   │   │   ├── SiteSetting.cs
│   │   │   └── AuditLog.cs
│   │   ├── Enums/
│   │   ├── Events/
│   │   └── Interfaces/
│   │
│   └── NewsPlatform.AIAgent/              # Self-contained AI pipeline
│       ├── Extractors/FeedExtractor.cs
│       ├── Rewriters/LlmRewriter.cs
│       └── Pipeline/AiAgentService.cs
│
├── frontend/
│   ├── web/                               # Public news portal (Next.js 15)
│   │   └── src/app/
│   │       ├── page.tsx                   # Home
│   │       └── articles/[slug]/page.tsx   # Article detail
│   │
│   └── cms/                              # Editor/Admin dashboard (Next.js 15)
│       └── src/app/
│           ├── login/page.tsx
│           └── (cms)/
│               ├── dashboard/
│               ├── articles/
│               ├── categories/
│               ├── users/
│               ├── media/
│               ├── agent/
│               └── settings/
│
├── tests/
│   ├── NewsPlatform.Application.Tests/
│   ├── NewsPlatform.Domain.Tests/
│   └── NewsPlatform.Infrastructure.Tests/
│
└── NewsPlatform.slnx
```

### AI Aggregation Pipeline

```
AgentController
      │
      ▼
AiAgentService.AggregateAndCreateDraftAsync()
      │
      ├─── FeedExtractor ──► Fetch RSS / Atom / HTML
      │         │
      │         └──► Enrich: fetch full article body if summary-only
      │
      ├─── LlmRewriter ───► GPT-4o-mini synthesis
      │         │            (temperature 0.3, JSON response)
      │         └──► Flag uncertainty, suggest slug + tags
      │
      └─── ArticleService.CreateAsync()
                │
                └──► Draft saved (IsAiGenerated=true, never auto-published)
```

---

## Tech Stack

| Layer | Technology |
|---|---|
| Runtime | .NET 10.0 |
| Web framework | ASP.NET Core 10 |
| ORM | Entity Framework Core 10.0.2 |
| Database (dev) | SQLite |
| Database (prod) | PostgreSQL (Npgsql provider) |
| Auth | ASP.NET Core Identity + JWT Bearer |
| Validation | FluentValidation |
| Object mapping | AutoMapper |
| AI | OpenAI API (gpt-4o-mini) |
| Feed parsing | System.ServiceModel.Syndication |
| HTML parsing | HtmlAgilityPack |
| Job queue | System.Threading.Channels |
| Frontend | Next.js 15.1 · React 19 · TypeScript 5 |
| Styling | Tailwind CSS 3.4 |
| Rich text | TipTap (CMS only) |
| Icons | Lucide React |
| API docs | Swashbuckle / Swagger UI |

---

## Getting Started

### Prerequisites

| Tool | Minimum version |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0 |
| [Node.js](https://nodejs.org/) | 18.0 |
| npm | 9.0 |

Ports **5147**, **3000**, and **3001** must be free on your machine.

### 1. Clone the repository

```bash
git clone https://github.com/your-org/newsplatform-v1.git
cd newsplatform-v1
```

### 2. Configure the API

Open `src/NewsPlatform.API/appsettings.json` and set your values:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=newsplatform.db"
  },
  "Jwt": {
    "Key": "your-secret-key-at-least-32-characters-long!",
    "Issuer": "newsplatform-api",
    "Audience": "newsplatform-clients"
  },
  "OpenAI": {
    "ApiKey": "sk-...",
    "Model": "gpt-4o-mini"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:3000",
      "http://localhost:3001"
    ]
  }
}
```

> **Security note:** Never commit real secrets to version control. Use environment variables or a secrets manager in production.

### 3. Start the API

The API automatically runs database migrations and seeds initial data on first start.

```bash
dotnet run --project src/NewsPlatform.API/NewsPlatform.API.csproj
```

The API will be available at `http://localhost:5147`.
Swagger UI: `http://localhost:5147/swagger`

### 4. Start the frontends

Open two separate terminals:

**Public web portal** (port 3000):
```bash
cd frontend/web
npm install
npm run dev
```

**CMS dashboard** (port 3001):
```bash
cd frontend/cms
npm install
npm run dev -- -p 3001
```

> **npm workspaces note:** If your global `~/.npmrc` has `workspaces=true`, run with the `--no-workspaces` flag:
> ```bash
> npm run dev --no-workspaces
> ```

### 5. Log in

Navigate to `http://localhost:3001/login` and use the seeded credentials:

| Role | Email | Password |
|---|---|---|
| Admin | `admin@newsplatform.local` | `Admin@1234!` |
| Editor | `editor@newsplatform.local` | `Editor@1234!` |

---

## Running Tests

```bash
dotnet test
```

Test projects are located in `tests/`. Coverage is in progress; contributions are welcome.

---

## API Reference

All CMS endpoints require a `Bearer` token obtained from `POST /api/auth/login`.

### Authentication

| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/login` | None | Authenticate and receive a JWT |

### Public

| Method | Route | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/articles` | None | Latest published articles (`?limit=`) |
| GET | `/api/v1/articles/{slug}` | None | Single article by slug |
| GET | `/api/v1/categories` | None | All active categories |
| GET | `/api/v1/categories/{slug}` | None | Category by slug |

### CMS — Articles

| Method | Route | Role | Description |
|---|---|---|---|
| GET | `/api/cms/articles` | Any | Paged article list (editors see own only) |
| GET | `/api/cms/articles/{id}` | Any | Article by ID |
| POST | `/api/cms/articles` | Any | Create draft |
| PUT | `/api/cms/articles/{id}` | Any | Update article |
| POST | `/api/cms/articles/{id}/submit-review` | Editor | Submit for review |
| POST | `/api/cms/articles/{id}/publish` | Admin | Publish immediately |
| POST | `/api/cms/articles/{id}/schedule` | Admin | Schedule publication |
| POST | `/api/cms/articles/{id}/reject` | Admin | Reject with reason |
| DELETE | `/api/cms/articles/{id}` | Admin | Delete article |

### CMS — Categories

| Method | Route | Role | Description |
|---|---|---|---|
| GET | `/api/cms/categories` | None | All categories |
| GET | `/api/cms/categories/{id}` | Admin | Category by ID |
| POST | `/api/cms/categories` | Admin | Create category |
| PUT | `/api/cms/categories/{id}` | Admin | Update category |
| DELETE | `/api/cms/categories/{id}` | Admin | Delete category |

### CMS — Users

| Method | Route | Role | Description |
|---|---|---|---|
| GET | `/api/cms/users` | Admin | All users |
| GET | `/api/cms/users/{id}` | Admin | User by ID |
| POST | `/api/cms/users` | Admin | Create user |
| POST | `/api/cms/users/{id}/roles/{role}` | Admin | Assign role |
| DELETE | `/api/cms/users/{id}/roles/{role}` | Admin | Remove role |
| POST | `/api/cms/users/{id}/deactivate` | Admin | Deactivate user |

### CMS — Media

| Method | Route | Role | Description |
|---|---|---|---|
| POST | `/api/cms/media/upload` | Any | Upload file (max 50 MB) |
| PATCH | `/api/cms/media/{id}` | Any | Update alt text / caption |
| DELETE | `/api/cms/media/{id}` | Admin | Delete media |

### CMS — AI Agent

| Method | Route | Role | Description |
|---|---|---|---|
| POST | `/api/cms/agent/run` | Admin | Trigger AI aggregation pipeline |

**Request body:**
```json
{
  "sourceUrls": ["https://example.com/feed.rss"],
  "topicHint": "electric vehicles",
  "categoryId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "editorialStyle": "neutral"
}
```

### CMS — Job Queue

| Method | Route | Role | Description |
|---|---|---|---|
| GET | `/api/cms/queue/status` | Admin | Background job queue health |

---

## Configuration Reference

| Key | Description | Default |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | SQLite connection string | `Data Source=newsplatform.db` |
| `ConnectionStrings:PostgreSQL` | PostgreSQL connection string | — |
| `Jwt:Key` | HMAC signing key (min 32 chars) | — |
| `Jwt:Issuer` | JWT issuer claim | `newsplatform-api` |
| `Jwt:Audience` | JWT audience claim | `newsplatform-clients` |
| `OpenAI:ApiKey` | OpenAI API key | — |
| `OpenAI:Model` | Model name | `gpt-4o-mini` |
| `Cors:AllowedOrigins` | Array of allowed CORS origins | — |

---

## Domain Model

```
Article ──────────────┬── Category (many-to-one)
   │                  ├── Media (featured image, many-to-one)
   │                  ├── ArticleTag ── Tag (many-to-many)
   │                  ├── ArticleVersion (one-to-many, immutable snapshots)
   │                  └── LiveBlogEntry (one-to-many)
   │
User (AspNetUser)─────┬── Article (author)
                      ├── Media (uploader)
                      └── AuditLog (actor)

PageLayout ───────────── ContentBlock (one-to-many, ordered JSON config)

Category ─────────────── NavigationItem (optional link)
Category ─────────────── Category (parent/child hierarchy)
```

**Article status flow:**
```
Draft ──► PendingReview ──► Published
  │                │
  │                └──► Rejected ──► Draft (re-edit)
  │
  └──► Scheduled ──► Published (auto, via background service)
  └──► Archived
```

---

## Contributing

Contributions are welcome. Please follow these steps:

1. Fork the repository and create a feature branch from `main`.
2. Write code that follows the existing architecture conventions:
   - Business logic belongs in `Application` services, not controllers.
   - Domain entities must not depend on infrastructure types.
   - New endpoints require both a service interface and an implementation.
3. Add or update tests in the relevant `tests/` project.
4. Open a pull request with a clear description of the change and the motivation behind it.

For large changes, open an issue first to discuss the approach.

### Code Style

- C#: follow standard .NET conventions; use `async`/`await` throughout.
- TypeScript: strict mode; prefer named exports; no `any`.
- Commits: use conventional commit messages (`feat:`, `fix:`, `docs:`, `chore:`).

---

## Roadmap

See the [In Development](#in-development) section for the current sprint.
Long-term goals include multi-tenancy support, a plugin system for content block types, and a WebSocket-based live blog feed.

---

## License

This project is licensed under the [MIT License](LICENSE).

---

<div align="center">

**NewsplatformV1** — Built with clean architecture. Designed for editorial teams.

</div>
