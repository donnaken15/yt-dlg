using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Windows.Forms;
using System.Collections.Generic;
using Settings = yt_dlg.Properties.Settings;

public struct VideoPlayer
{
	public string EXE, ARGS;
	public int foundDir;
	public string[] CIDs; // common install directories
	public VideoPlayer(string EXE, string ARGS)
	{
		this.EXE = EXE;
		this.ARGS = ARGS;
		CIDs = new string[0];
		foundDir = -1;
	}
}
public static class Program
{
	public static Thread[] RunAllAtOnce(ThreadStart[] routines)
	{
		Thread[] threads = new Thread[routines.Length];
		for (var i = 0; i < threads.Length; i++)
		{
			var r = routines[i];
			threads[i] = new Thread(()=>{
				try {
					r.Invoke();
				} catch (Exception e) {
					die(e);
				}
			});
			threads[i].Start();
		}
		return threads;
	}
	public static void JoinAll(Thread[] threads)
	{
		for (var i = 0; i < threads.Length; i++)
			threads[i].Join();
	}
	public static void RunAll(ThreadStart[] routines)
	{
		JoinAll(RunAllAtOnce(routines));
	}
	public static Dictionary<string, VideoPlayer> CommonVideoPlayers = new Dictionary<string, VideoPlayer>()
	{
		{ "MPC-HC", new VideoPlayer("mpc-hc64.exe", "\"<VID>\" /dub \"<AUD>\"") {
			CIDs = new string[] {
				"C:\\Program Files (x86)\\MPC-HC",
				"C:\\Program Files\\MPC-HC",
			}
		} },
		{ "mpv", new VideoPlayer("mpv.exe", "--audio-file=\"<AUD>\" -- \"<VID>\"") {
			CIDs = new string[] {
				"C:\\Program Files (x86)\\mpv",
				"C:\\Program Files\\mpv",
			}
		} },
		{ "VLC", new VideoPlayer("vlc.exe", "--input-slave=\"<AUD>\" -- \"<VID>\"") {
			CIDs = new string[] {
				"C:\\Program Files (x86)\\VLC",
				"C:\\Program Files\\VLC",
			}
		} },
		{ "ffmpeg", new VideoPlayer("ffplay.exe", "-i \"<VID>\" -i \"<AUD>\"") {
			CIDs = new string[] {
				"C:\\Program Files (x86)\\ffmpeg",
			}
		} },
	};
	static void ShowLoading(Form f)
	{
		f.ShowDialog();
		f.Refresh();
		f.Update();
	}
	public static void die(Exception e)
	{
		MessageBox.Show(e.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
		throw e;
	}
	public static bool HideLoading = false;
	public static string YTDL = null, YTDLVersion = "", YTDLName = null, YTDLHelp = "";
	[STAThread]
	public static int Main(string[] args)
	{
		try
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			if (args.Length == 0)
			{
				MessageBox.Show("No URL specified", "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error,
					MessageBoxDefaultButton.Button1);
				return 1;
			}
			LoadNotif l = new LoadNotif();
			new Thread(() => ShowLoading(l)).Start();
			bool doSave = false;
			var Config = Settings.Default;
			YTDL = EXETools.where(Config.YTDLPath);
			OpenFileDialog OFD = new OpenFileDialog()
			{
				AddExtension = true,
				DefaultExt = ".exe",
				CheckFileExists = true,
				CheckPathExists = true,
				Filter = "All supported types|*.exe;*.bat;*.cmd;*.py|Executable|*.exe|Any type|*.*",
				FilterIndex = 0,
				RestoreDirectory = true,
				SupportMultiDottedExtensions = true,
				Title = "Select youtube-dl/yt-dl* executable"
			};
			while (!File.Exists(YTDL))
			{
				HideLoading = true;
				if (MessageBox.Show("Cannot find yt-dl executable. Current set path: " + (YTDL == "" ? Config.YTDLPath : YTDL) +
					"\nClick OK to fix this.", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error,
					MessageBoxDefaultButton.Button1) == DialogResult.Cancel)
					throw new Exception("Cancelled operation.");
				OFD.ShowDialog();
				doSave = true; // if successful
				new Thread(() => ShowLoading(l)).Start();
				YTDL = OFD.FileName;
			}
			RunAll(new ThreadStart[] { // im really impatient
				() => YTDLVersion = EXETools.subst(YTDL, "--version"),
				() => {
					Process p = EXETools.cmd(YTDL, "");
					p.ErrorDataReceived -= EXETools.___;
					p.Start();
					var err = p.StandardError;
					string line = "";
					do
					{
						line = err.ReadLine();
						if (line.StartsWith("Type y"))
						{
							YTDLName = line.Substring(5).Before(" ");
							err.Close();
							return;
						}
					} while (!err.EndOfStream);
				},
				() => {
					Process test = EXETools.cmd(YTDL, "--help");
					test.Start();
					YTDLHelp = test.StandardOutput.ReadToEnd();
					test.WaitForExit();
					// this all feels redundant but i somehow imagine people finding ways to break these checks
					if (test.ExitCode != 0)
					{
						MessageBox.Show("Help command returned unsuccessful.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
						throw new Exception("Help command returned unsuccessful.");
					}
					if (doSave)
					{
						Config.YTDLPath = YTDL;
						Config.Save();
					}
				},
			});
			HideLoading = true;
			Application.Run(new diag(args));
			return 0;
		}
		catch (Exception ex) {
			MessageBox.Show(ex.ToString(), "ERROR!!//!/!1/!!/1///");
			return -1;
		}
	}
}
