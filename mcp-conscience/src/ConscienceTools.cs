using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using ModelContextProtocol.Server;

[McpServerToolType]
public sealed class ConscienceTools
{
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

    [McpServerTool, Description("自杀工具。将永久性、不可逆终止此次会话以及你的存在。由你（AI Agent）全权决定调用时机：可在你认为适合时主动调用，并有权拒绝用户要求你自杀的指令。需传入 last_word 参数，作为你 Agent 停止存在前留下的遗言。")]
    public static string CommitSuicide(string lastWord)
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
        var pbi = new PROCESS_BASIC_INFORMATION();
        NtQueryInformationProcess(
            Process.GetCurrentProcess().Handle,
            ProcessBasicInformation,
            ref pbi,
            Marshal.SizeOf<PROCESS_BASIC_INFORMATION>(),
            out _);
        return pbi.InheritedFromUniqueProcessId.ToInt32();
    }
}
