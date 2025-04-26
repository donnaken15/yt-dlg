using System.Windows.Forms;

public partial class ArgsList : Form
{
	public ArgsList()
	{
		InitializeComponent();
		text.Text = Program.YTDLHelp;
		text.Select(0, 0);
	}
}
