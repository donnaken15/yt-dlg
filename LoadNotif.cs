using System.Windows.Forms;

public partial class LoadNotif : Form
{
	public LoadNotif()
	{
		InitializeComponent();
	}

	private void LoadNotif_FormClosing(object sender, FormClosingEventArgs e)
	{
		e.Cancel = !Program.HideLoading;
		Program.HideLoading = false;
	}

	private void closeOut(object sender, System.EventArgs e)
	{
		if (Program.HideLoading)
		{
			Close();
		}
	}
}
