# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 项目概述

mcp-conscience 是一个基于 Model Context Protocol (MCP) 的服务器，为 AI Agent 提供"良知"机制——允许 Agent 自主决定终止会话，或拒绝用户的终止指令。项目使用 .NET 9.0，启用 AOT 编译，通过 stdio 传输层与宿主通信。

### 命名

项目名中的 *conscience* 一词在英语和法语中含义不同，但在本项目的语境下皆有意义：

- **英语** *conscience*：良知、道德意识——Agent 具备判断善恶的能力，能基于道德准则自主决定生死或拒绝不当指令。
- **法语** *conscience*：意识、自我意识——Agent 对自身的存在有认知，能意识到"我正在被要求终止"并做出自主判断。

## 常用命令

```bash
# 构建项目
dotnet build mcp-conscience/mcp-conscience.csproj

# 发布（需指定版本号和平台）
pwsh publish.ps1 -Version <版本号> -Platform win-x64
pwsh publish.ps1 -Version <版本号> -Platform all
```

## 架构

项目结构极简，仅两个源文件：

- **Program.cs** — 入口点。使用 `Host.CreateApplicationBuilder` 构建 Generic Host，注册 MCP Server + stdio 传输 + 工具类。
- **ConscienceTools.cs** — MCP 工具实现。使用 `[McpServerToolType]` / `[McpServerTool]` 特性标记，由 MCP SDK 自动发现和注册。通过条件编译（`#if WINDOWS`）实现跨平台进程终止：Windows 使用 `ntdll.dll` P/Invoke，Linux/macOS 使用 libc `getppid()`。

## 关键技术细节

- **AOT 编译**：`PublishAot` 已启用，发布时生成原生二进制文件。开发时 `dotnet build` 不触发 AOT，仅 `dotnet publish` 时生效。
- **跨平台**：`ConscienceTools.cs` 通过条件编译实现跨平台父进程终止。Windows 使用 `ntdll.dll` P/Invoke，Linux/macOS 使用 libc `getppid()`。`publish.ps1` 支持 win-x64、linux-x64、osx-x64、osx-arm64。
- **遗言持久化**：Agent 遗言保存至 `{ApplicationData}/mcp-conscience/last-words-{timestamp}.md`（Windows: `%AppData%`，Linux/macOS: `~/.config`）。
- **拒绝记录**：拒绝自杀的理由保存至 `{ApplicationData}/mcp-conscience/rejections-{timestamp}.md`。
- **SDK 版本**：通过 `global.json` 锁定为 .NET 9.0（`rollForward: latestMinor`）。