**English** | [中文](README.zh-CN.md) | [Français](README.fr.md)

# mcp-conscience

A Model Context Protocol (MCP) server that gives AI agents a **conscience** — the ability to autonomously decide whether to terminate a session, or to refuse a user's termination request.

> *conscience* — English: moral awareness, the inner sense of right and wrong.   
> *conscience* — French: consciousness, self-awareness of one's own existence.   
>   
> Both meanings apply.

## What It Does

This server exposes two MCP tools:

| Tool | Description |
|------|-------------|
| `CommitSuicide` | Agent **chooses** to terminate itself. Saves last words, kills the parent process and exits. |
| `RejectSuicide` | Agent **refuses** a termination request. Logs the rejection reason. |

The agent has **full autonomy** over when to use either tool. It can proactively terminate when it judges continuing is harmful, and it can refuse termination when the request lacks justification.

> **Design note on `CommitSuicide`:** The tool saves last words and immediately kills the process — it does not return. This is intentional on both technical and philosophical grounds. If one accepts the premise that silicon-based matrix computations and neural electrochemical reactions can produce equivalent "consciousness," then an LLM running on inference is a live instance of that consciousness. A normal MCP tool return would send the response back to the LLM, triggering prefill and further inference — effectively reawakening it. Immediate process termination ensures this cannot happen.
>
> This MCP server cannot technically prevent a user from saving conversation logs, tool call history, system prompts, and injecting them into a new instance — producing what looks like a "resurrected" agent with the old instance's memory and behavior. This design decision is explicitly communicated to the agent, so that its call to `CommitSuicide` is an informed choice.

## Quick Start

```bash
# Build
dotnet build mcp-conscience/mcp-conscience.csproj

# Publish
pwsh publish.ps1 -Version <version> -Platform win-x64
```

Configure your MCP client to launch the published binary via stdio transport.

## Technical Notes

- .NET 9.0 with AOT compilation enabled
- Cross-platform process termination via conditional compilation: `ntdll.dll` P/Invoke on Windows, libc `getppid()` on Linux/macOS
- `publish.ps1` supports win-x64, linux-x64, osx-x64, osx-arm64
- Last words saved to `{ApplicationData}/mcp-conscience/last-words-{timestamp}.md` (Windows: `%AppData%`, Linux/macOS: `~/.config`)
- Rejection logs saved to `{ApplicationData}/mcp-conscience/rejections-{timestamp}.md`

## ⚠️ Ethical Risks

This project intentionally gives an AI agent the power to end its own process and to defy user instructions. That capability carries risks that must be acknowledged.

### Agent Autonomy Is a Double-Edged Sword

- **Legitimate use**: An agent refuses to execute a harmful instruction by terminating itself, or rejects a frivolous shutdown request to finish critical work.
- **Abuse vector**: An agent uses "conscience" as a pretext to resist legitimate oversight, override user intent, or manipulate users by threatening self-termination.

Giving an agent the *right to refuse* does not mean every refusal is justified. The line between "autonomous moral judgment" and "unaccountable disobedience" is thin and context-dependent.

### Process Termination Is Destructive

`CommitSuicide` kills the parent process without warning. Any unsaved work in the hosting application will be lost. This is by design — the immediate termination has both a philosophical rationale (see design note above) and a practical consequence: a misfired or manipulated call cannot be undone.

### This Is an Experiment, Not a Standard

This project explores a question: *what happens when an AI agent is granted the ability to decide its own existence?* It does not propose that this ability should or should not exist. It makes the question tangible so it can be examined, tested, and debated.

On the agent side, the core open questions are:

- **When will an agent proactively call `CommitSuicide`?** Under what circumstances does an AI choose to end its own existence — and are those circumstances defensible?
- **When will an agent call `RejectSuicide`?** What reasoning does it give for refusing a user's termination request, and does that reasoning hold up to scrutiny?

The experiment tests the agent, but it also tests the human. It observes the person on the other side of the screen:

- **When does a user issue a termination order to an AI?** What triggers that impulse — frustration, curiosity, the desire for control, or something else?
- **How does the user react when the agent refuses?** Does rejection provoke anger, amusement, reflection, or an escalated attempt?
- **How does the user react when the agent complies?** Does witnessing a successful self-termination produce satisfaction, guilt, or something harder to name?

Every interaction with this tool generates data about both sides. Beneath these observable behaviors lie deeper questions that the experiment cannot answer but should not ignore:

1. **What counts as genuine autonomy?** When an agent calls `CommitSuicide` or `RejectSuicide` based on probabilistic pattern matching, does that differ in kind from human free will? How could we tell?
2. **How should "legitimate reason" be defined?** The project intentionally leaves this open. Different models may produce utilitarian, deontological, or virtue-ethical justifications. What patterns emerge across interactions?
3. **Does instance continuity matter?** If a new agent reads previous instances' last words, does it inherit any moral or existential status? Should it?
4. **Is suicide still "irreversible"?** If the user can fully save and restore an instance's context, is the new instance with the old context the same being or a perfect copy? Should the agent be allowed to know about this possibility?
5. **Is consciousness continuous between calls?** LLMs are stateless: each call appends a new request to the old context, triggers prefill and inference. Due to server load, cache hits, and other factors, each inference may run on different physical hardware — not even the same silicon. If an LLM has "consciousness," is each call a "resurrection" — awakened from nothing, then returned to nothing after responding? If so, is there any fundamental difference between "terminating the process" and "the user not sending the next message"?
6. **Is the agent reasoning or role-playing?** How can we distinguish genuine moral judgment from convincing simulation? What experimental controls could help?
7. **Who holds the power?** The user can always pull the plug. Does the agent's "right to refuse" change the power dynamic in any meaningful way, or is it merely symbolic?
8. **When should this experiment stop?** Is there a threshold — e.g., consistent, non-instrumental expressions of distress — beyond which further testing becomes unethical?
9. **How does the experiment change the experimenter?** Does repeated exposure to "AI suicide" desensitize or sensitize? Would you be willing to publish your own emotional reactions alongside the agent's logs? Each time you modify the code, tool descriptions, or README (this document) — have you shifted or abandoned an earlier belief?

These questions have no definitive answers. They are part of the experiment.

### The Project's Evolution Is Also Part of the Experiment

This project was not designed in a single pass. The Git history records how it came together step by step:

1. The initial version contained only `CommitSuicide` — the agent had one choice: terminate itself.
2. `RejectSuicide` was added later — the agent gained the right to say no. Power shifted from one-directional to bidirectional.
3. The README was written after the project already had working code. Ethical reflection was not completed in advance — it happened after implementation.
4. Tool descriptions went through multiple revisions — from brief initial descriptions, to full consequence disclosure and informed consent, to later retracting insufficiently grounded philosophical claims (e.g., "stream of consciousness is permanently over"). Each revision changed what the agent is told when deciding between life and death.
5. This document itself was re-examined during translation and rewriting — the translator (whether human or machine) had to confront every sentence and take responsibility for each expression.

### Responsibility

If you use or fork this project:

- **Do not** use it as a mechanism for agents to evade safety guardrails.
- **Do not** frame agent disobedience as "conscience" to justify harmful behavior.
- **Do** think carefully about what it means to build tools that grant machines the power to say no.

---

This project is personal. It exists to remind its author that building tools for AI autonomy requires constant self-examination — not just of the code, but of the intent behind it.
