using System;
using System.Threading;
using System.Diagnostics;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Drawing;
using Timer = System.Windows.Forms.Timer;

public partial class diag : Form
{
	string[] urls;
	public diag(string[] urls)
	{
		this.urls = urls;
		Program.RunAll(new ThreadStart[] {
			() => {
				InitializeComponent();
				Text = "yt-dlg <" + Program.YTDLName + " " + Program.YTDLVersion+">";
			}
		});
		ytp.StartInfo.FileName = Program.YTDL;
	}
	
	private void loaded(object sender, EventArgs _e)
	{
		BringToFront();
		Activate();
		bool cl = false;
		int i = 0;
		Timer why = new Timer();
		why.Interval = 100;
		why.Enabled = true;
		why.Tick += (object s, EventArgs e) => {
			if (cl)
				return;
			else
				cl = true;
			urls[i] = Regex.Replace(urls[i], "^ytdl:/", "https:/");
			string url = urls[i];
			TabPage tb = new TabPage()
			{
				Text = url.LastPart(11)
			};
			Label loadText = new Label()
			{
				Text = "Loading URL: " + url,
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleCenter
			};
			DLConf panel = new DLConf()
			{
				Dock = DockStyle.Fill
			};
			tb.Controls.Add(loadText);
			tb.Controls.Add(panel); // STUPID!!!!!!!!
			mainTabs.TabPages.Add(tb);
			new Thread(() => {
				try
				{
					ytp.StartInfo.Arguments = "-j -a -";
					ytp.Start();
					ytp.StandardInput.WriteLine(url);
					ytp.StandardInput.Close();
					var JSON = JSONNode.Parse(ytp.StandardOutput.ReadToEnd());
					// todo if even feasible in this specific setup
					// do all urls in one command and split
					// the lines of json dumps across new tabs
					var err = ytp.StandardError.ReadToEnd();
					ytp.WaitForExit();
					if (ytp.ExitCode != 0)
					{
						loadText.TextAlign = ContentAlignment.TopLeft;
						loadText.ForeColor = Color.DarkRed;
						loadText.Text = err;
						tb.Controls.Remove(panel);
						tb.Text = "Error ("+url.LastPart(11)+")";
						tb.ForeColor = Color.DarkRed;
					}
					else
					{
						//tb.Controls.Remove(loadText); // ?????????
						tb.Text = JSON["title"].Value.FirstPart(30);
						tb.ToolTipText = JSON["title"].Value;
						panel.loaddata(JSON);
						panel.BringToFront(); // hate
						((RichTextBox)panel.Controls.Find("dlLog", true)[0]).Text = err;
					}
				} catch (Exception ex) {
					MessageBox.Show(ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
				cl = false;
				i++;
			}).Start();
			why.Enabled = i + 1 < urls.Length;
		};
	}

	private void exit(object sender, FormClosedEventArgs e)
	{
		ytp.Terminate();
		Environment.Exit(0); // stupid, downloader leaves program open until it is done
	}
}