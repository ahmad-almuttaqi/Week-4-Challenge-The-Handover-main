# Week 4 Challenge: The Handover

## The Scenario

It's Monday morning. A developer has left the team. Their parting gift: a Flight Handover Dashboard that pulls live flight data for the Australian region and displays alerts for ops teams.

The README is empty. There are no tests. The code "works" — sort of — but something feels off. Multiple things, actually.

Your job is to take ownership of this codebase using GitHub Copilot: understand it, find what's broken, fix it, prove it works, and leave it better documented than you found it.

---

## What You'll Need

- **GitHub Copilot** active in your IDE (VS Code or Visual Studio)
- **.NET 8 SDK** installed
- **The repo** — clone from: `https://github.com/fctg-supply/week4-challenge`
- **Atlassian MCP** configured in your IDE (see setup note below)
- A Confluence page ready at: `https://fctg-pme.atlassian.net/wiki/spaces/PMELS/pages/38171770893/Week+4+Challenge`

### Atlassian MCP Setup

If you haven't configured the Atlassian MCP server yet:

1. In VS Code, open your MCP config (`~/.vscode/mcp.json` or `.vscode/mcp.json` in your workspace)
2. Add the following:
```json
{
  "mcpServers": {
    "atlassian": {
      "command": "npx",
      "args": ["-y", "@modelcontextprotocol/server-atlassian"],
      "env": {
        "ATLASSIAN_EMAIL": "your.email@flightcentre.com",
        "ATLASSIAN_TOKEN": "your-api-token",
        "ATLASSIAN_URL": "https://fctg-pme.atlassian.net"
      }
    }
  }
}
```
3. Generate your API token at: `https://id.atlassian.com/manage-profile/security/api-tokens`
4. Restart VS Code and confirm Copilot can see the MCP tool

If you're having trouble, Wade or Chris can help — or use the dummy repo path (ask Sam).

---

## Running the App

```bash
cd FlightHandover
dotnet run
```

Open `http://localhost:5000` in your browser.

The dashboard pulls live flight data from the [OpenSky Network](https://opensky-network.org/) — no API key required.

---

## Your Tasks

### 1. Understand the Codebase
Use Copilot to explore and understand what the system does:
- What does each file do?
- What is the data flow from API call to UI?
- What external dependencies does it have?

> **Tip:** Use Copilot Chat with `@workspace` to ask questions across the whole codebase. Try: *"Explain the overall architecture of this application"* or *"How does flight data get from OpenSky to the browser?"*

---

### 2. Find and Fix the Bugs

Something is wrong. Several things, actually. We're not telling you how many.

Use Copilot to:
- Identify issues in the code (logic errors, incorrect values, missing behaviour)
- Understand *why* each issue is a problem
- Fix them

> **Tip:** Try Copilot Chat prompts like: *"Review this service for potential bugs"*, *"Are there any issues with this API route?"*, or *"What's wrong with this status determination logic?"*

**Keep a log of every bug you find** — you'll need it for your Confluence docs and the showcase.

---

### 3. Write Tests

Write unit tests that prove your fixes work. At minimum, cover:
- The happy path (correct data flows through correctly)
- At least 3 edge cases or failure scenarios

Use Copilot to:
- Generate test scaffolding
- Suggest edge cases you might not have considered
- Write assertions

> **Tip:** Ask Copilot: *"Generate xUnit tests for the FlightService class"* or *"What edge cases should I test for this method?"*

Create a test project:
```bash
dotnet new xunit -n FlightHandover.Tests
cd FlightHandover.Tests
dotnet add reference ../FlightHandover/FlightHandover.csproj
```

---

### 4. Document in Confluence

Use Copilot + the **Atlassian MCP** to publish documentation to your Confluence page under:
`Week 4 Challenge > [Your Name] - The Handover`

**Pick any 2 of the following:**

| Option | What to include |
|--------|----------------|
| **System Overview** | What the system does, how it fits together, who uses it |
| **Architecture & Design** | Components, data flow, key decisions, diagram if possible |
| **How to Run & Test** | Setup steps, how to run, how to run tests, gotchas |
| **Edge Cases & Behaviour** | What happens when things go wrong — timeouts, bad data, provider failures |
| **Bug Report** | What was broken, why it was a problem, what you fixed (incident-report style) |
| **API Reference** | Endpoints, request/response shapes, error responses |

> **Tip:** Ask Copilot to draft the content first, then use the Atlassian MCP tool to create/update your Confluence page. Try: *"Use the Atlassian MCP to create a Confluence page under page ID 38171770893 with this content: [paste content]"*

---

## Showcase (Thursday 13:00)

Be ready to:
1. Show your Confluence page(s)
2. Demo the fixed, working dashboard
3. Walk through 2-3 bugs you found and how Copilot helped
4. Share one thing that surprised you about using Copilot for this kind of work

---

## Submission

Push your changes (fixes + tests) to a branch named `week4/[your-name]` in the repo by **Thursday 12:00**.

Your Confluence pages should be live before the showcase.

---

*Questions? Office hours Tuesday 13:00–14:00, or ping Sam in Teams.*
