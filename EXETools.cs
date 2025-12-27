using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

public static class EXETools
{
	//http://csharptest.net/526/how-to-search-the-environments-path-for-an-exe-or-dll/index.html
	/// <summary>
	/// Expands environment variables and, if unqualified, locates the exe in the working directory
	/// or the evironment's path.
	/// </summary>
	/// <param name="exe">The name of the executable file</param>
	/// <returns>The fully-qualified path to the file</returns>
	// <exception cref="System.IO.FileNotFoundException">Raised when the exe was not found</exception>
	public static string where(string e)
	{
		e = Environment.ExpandEnvironmentVariables(e);
		if (!File.Exists(e))
		{
			if (Path.GetDirectoryName(e) == string.Empty)
				foreach (string v in (
					Regex.Replace(
						Environment.GetEnvironmentVariable("PATH") ?? "",
							'[' + new string(Path.GetInvalidPathChars()) + ']', "")).Split(';'))
				{
					string p = v.Trim();
					if (!String.IsNullOrEmpty(p) && File.Exists(p = Path.Combine(p, e)))
						return Path.GetFullPath(p);
				}
			return "";
			//throw new FileNotFoundException(new FileNotFoundException().Message, exe);
		}
		return Path.GetFullPath(e);
	}
	public static void ___(object p, DataReceivedEventArgs a)
	{
		if (a.Data != null)
		{
			if (a.Data.Trim().Length == 0) return;
			Console.WriteLine(a.Data);
		}
	}
	public static Process cmd(string fn, string a) //new headless process
	{
		Process n = new Process();
		n.StartInfo = new ProcessStartInfo() {
			FileName = fn, Arguments = a, UseShellExecute = false, CreateNoWindow = true,
			RedirectStandardError = true, RedirectStandardOutput = true,
		};
		n.ErrorDataReceived += ___;
		n.OutputDataReceived += ___;
		return n;
	}
	public static string subst(string fn, string a)
	{
		Process p = cmd(fn, a);
		p.OutputDataReceived -= ___;
		p.Start();
		p.BeginErrorReadLine();
		return p.StandardOutput.ReadToEnd().Trim();
	}
	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool GenerateConsoleCtrlEvent(uint cE, uint pid);
	[DllImport("kernel32.dll", SetLastError = true)]
	static extern bool AttachConsole(uint dwProcessId);
	[DllImport("kernel32.dll", SetLastError = true, ExactSpelling = true)]
	static extern bool FreeConsole();
	[DllImport("kernel32.dll")]
	static extern bool SetConsoleCtrlHandler(ConsoleCtrlDelegate HandlerRoutine, bool Add);
	delegate bool ConsoleCtrlDelegate(CtrlTypes CtrlType);
	public enum CtrlTypes : uint
	{
		CTRL_C_EVENT = 0,
		CTRL_BREAK_EVENT,
		CTRL_CLOSE_EVENT,
		CTRL_LOGOFF_EVENT = 5,
		CTRL_SHUTDOWN_EVENT
	} //somewhere from stackoverflow, somehow can't just rely on one function
	public static void Terminate(this Process p)
	{
		p.Terminate(CtrlTypes.CTRL_C_EVENT);
	}
	public static void Terminate(this Process p, CtrlTypes code)
	{
		if (!AttachConsole((uint)p.Id))
			return;
		SetConsoleCtrlHandler(null, true);
		GenerateConsoleCtrlEvent(0, (uint)p.Id);
		FreeConsole();
		SetConsoleCtrlHandler(null, false);
	}
}
