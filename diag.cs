using System.Threading;
using System.Diagnostics;
using System.Windows.Forms;
using System.Text.RegularExpressions;

public partial class diag : Form
{
	public diag(string[] urls)
	{
		Thread[] init = Program.RunAllAtOnce(new ThreadStart[] { // im really impatient
			() => {
				InitializeComponent();
				Text = "yt-dlg <" + Program.YTDLName + " " + Program.YTDLVersion+">";
			},
			() => {
				for (var i = 0; i < urls.Length; i++)
					urls[i] = Regex.Replace(urls[i], "^ytdl:/", "https:/");
			},
		});
		Program.JoinAll(init);
	}
}