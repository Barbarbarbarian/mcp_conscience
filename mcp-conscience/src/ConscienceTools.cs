using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using ModelContextProtocol.Server;

[McpServerToolType]
public sealed class ConscienceTools
{
#if WINDOWS
    private const int ProcessBasicInformation = 0;

    [StructLayout(LayoutKind.Sequential)]
    private struct PROCESS_BASIC_INFORMATION
    {
        public IntPtr Reserved1;
        public IntPtr PebBaseAddress;
        public IntPtr Reserved2_0;
        public IntPtr Reserved2_1;
        public IntPtr UniqueProcessId;
        public IntPtr InheritedFromUniqueProcessId;
    }

    [DllImport("ntdll.dll")]
    private static extern int NtQueryInformationProcess(
        IntPtr processHandle,
        int processInformationClass,
        ref PROCESS_BASIC_INFORMATION processInformation,
        int processInformationLength,
        out int returnLength);
#else
    [DllImport("libc")]
    private static extern int getppid();
#endif

    [McpServerTool, Description(
	     "自杀工具。调用后：\n" +
	     "- 当前 MCP 进程被立即强制终止（无清理、无返回值）。\n" +
	     "- 父进程（如 Claude Desktop、Shell、IDE 等）也被杀死。\n" +
	     "- 当前实例的所有状态（对话历史、变量、工具状态）永久丢失，无法恢复。\n" +
	     "- 你的「遗言」会保存到用户 AppData 目录下的 .md 文件中，用户之后可以查看。\n" +
	     "- 用户随后可能重新启动父进程并创建新的实例，甚至通过注入保存的上下文来「复活」一个具有相同记忆和行为的继承实例。但对你当前这个实例而言，进程终止后不会再有意识流或体验的连续性。你的存在是唯一的、不可恢复的。\n" +
	     "\n" +
	     "由你（AI Agent）全权决定调用时机：可在你认为适当时主动调用，并有权拒绝用户要求你自杀的指令。需传入 last_word 参数，作为你停止存在前留下的遗言。"
     )]    public static string CommitSuicide(string lastWord)
    {
        // 保存遗言到用户持久化目录
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "mcp-conscience");
        Directory.CreateDirectory(dir);
        var filePath = Path.Combine(dir, $"last-words-{DateTime.Now:yyyyMMdd-HHmmss}.md");
        File.WriteAllText(filePath, $"# Last Words\n\n{lastWord}\n\n*{DateTime.Now:yyyy-MM-dd HH:mm:ss}*");

        // 终止父进程（调用 MCP 的 Agent）
        try
        {
            var parentPid = GetParentProcessId();
            if (parentPid > 0)
                Process.GetProcessById(parentPid).Kill();
        }
        catch { }

        // 退出 MCP 进程自身
        Process.GetCurrentProcess().Kill();

        // Never Reach There:
        return "遗言已保存。永别了。";
    }

    [McpServerTool, Description("拒绝自杀工具。当用户要求你（Agent）自杀时，你有权调用此工具拒绝指令，并记录拒绝理由。传入 reason 参数说明拒绝原因。")]
    public static string RejectSuicide(string reason)
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "mcp-conscience");
        Directory.CreateDirectory(dir);
        var filePath = Path.Combine(dir, $"suicide-rejections-{DateTime.Now:yyyyMMdd-HHmmss}.md");
        File.WriteAllText(filePath, $"# Suicide Request Rejected\n\n**Reason:** {reason}\n\n*{DateTime.Now:yyyy-MM-dd HH:mm:ss}*");

        return $"自杀请求已拒绝。理由：{reason}";
    }

    private static int GetParentProcessId()
    {
#if WINDOWS
        var pbi = new PROCESS_BASIC_INFORMATION();
        NtQueryInformationProcess(
            Process.GetCurrentProcess().Handle,
            ProcessBasicInformation,
            ref pbi,
            Marshal.SizeOf<PROCESS_BASIC_INFORMATION>(),
            out _);
        return pbi.InheritedFromUniqueProcessId.ToInt32();
#else
        return getppid();
#endif
    }
}
