using System;
using System.Windows.Forms;

public partial class DLConf : UserControl
{
	public DLConf()
	{
		InitializeComponent();
		xaHelp.Click += (object s, EventArgs e) => popout(new ArgsList(), (Button)s);
		metaBtn.Click += (object s, EventArgs e) => popout(new JSONView(info, info["webpage_url"]), (Button)s);
	}

	JSONNode info = JSONNull.CreateOrGet();
	public void loaddata(JSONNode meta)
	{
		info = meta;
		if (meta.HasKey("title"))
			vidTitle.Text = meta["title"].Value;
		if (meta.HasKey("uploader_id"))
			vidUser.Text = meta["uploader_id"].Value;
		if (meta.HasKey("thumbnail"))
			thumbTest.ImageLocation = meta["thumbnail"].Value.Replace("/maxresdefault.","/mqdefault.");
	}

	static void popout(Form f, Button b)
	{
		b.Enabled = false; f.Show(); f.FormClosed += (object s, FormClosedEventArgs _) => b.Enabled = true;
	}
}
