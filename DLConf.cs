using System;
using System.Windows.Forms;

public partial class DLConf : UserControl
{
	public DLConf()
	{
		InitializeComponent();
	}

	public void loaddata(JSONNode meta)
	{
		if (meta.HasKey("title"))
			vidTitle.Text = meta["title"].Value;
		if (meta.HasKey("uploader_id"))
			vidUser.Text = meta["uploader_id"].Value;
		if (meta.HasKey("thumbnail"))
			thumbTest.ImageLocation = meta["thumbnail"].Value.Replace("/maxresdefault.","/mqdefault.");
	}

	private void openHelp(object sender, EventArgs e)
	{
		xaHelp.Enabled = false;
		ArgsList AL = (ArgsList)(xaHelp.Tag = (object)new ArgsList()); // unironic stupidity
		AL.Show();
		AL.FormClosed += (object s, FormClosedEventArgs _) => xaHelp.Enabled = true;
	}
}
