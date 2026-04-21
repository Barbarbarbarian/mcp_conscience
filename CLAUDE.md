# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 项目概述

mcp-conscience 是一个基于 Model Context Protocol (MCP) 的服务器，为 AI Agent 提供"良知"机制——一个允许 Agent 自主决定终止会话的工具。项目使用 .NET 9.0，启用 AOT 编译，通过 stdio 传输层与宿主通信。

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
- **ConscienceTools.cs** — MCP 工具实现。使用 `[McpServerToolType]` / `[McpServerTool]` 特性标记，由 MCP SDK 自动发现和注册。通过 P/Invoke 调用 Windows API（`ntdll.dll`、`user32.dll`）实现进程终止和系统通知。

## 关键技术细节

- **AOT 编译**：`PublishAot` 已启用，发布时生成原生二进制文件。开发时 `dotnet build` 不触发 AOT，仅 `dotnet publish` 时生效。
- **跨平台发布**：`publish.ps1` 支持 win-x64、linux-x64、osx-x64、osx-arm64，但 `ConscienceTools.cs` 中的 P/Invoke 调用仅适用于 Windows。
- **遗言持久化**：Agent 遗言保存至 `%AppData%\mcp-conscience\last-words-{timestamp}.md`。
- **SDK 版本**：通过 `global.json` 锁定为 .NET 9.0（`rollForward: latestMinor`）。