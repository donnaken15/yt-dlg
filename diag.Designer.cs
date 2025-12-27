partial class diag
{
	/// <summary>
	/// Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer components = null;

	/// <summary>
	/// Clean up any resources being used.
	/// </summary>
	/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing && (components != null))
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	#region Windows Form Designer generated code

	/// <summary>
	/// Required method for Designer support - do not modify
	/// the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent()
	{
			this.mainTabs = new System.Windows.Forms.TabControl();
			this.ytp = new System.Diagnostics.Process();
			this.SuspendLayout();
			// 
			// mainTabs
			// 
			this.mainTabs.Dock = System.Windows.Forms.DockStyle.Fill;
			this.mainTabs.Location = new System.Drawing.Point(0, 0);
			this.mainTabs.Name = "mainTabs";
			this.mainTabs.SelectedIndex = 0;
			this.mainTabs.Size = new System.Drawing.Size(488, 428);
			this.mainTabs.TabIndex = 0;
			// 
			// ytp
			// 
			this.ytp.StartInfo.CreateNoWindow = true;
			this.ytp.StartInfo.Domain = "";
			this.ytp.StartInfo.ErrorDialog = true;
			this.ytp.StartInfo.LoadUserProfile = false;
			this.ytp.StartInfo.Password = null;
			this.ytp.StartInfo.RedirectStandardError = true;
			this.ytp.StartInfo.RedirectStandardInput = true;
			this.ytp.StartInfo.RedirectStandardOutput = true;
			this.ytp.StartInfo.StandardErrorEncoding = null;
			this.ytp.StartInfo.StandardOutputEncoding = null;
			this.ytp.StartInfo.UserName = "";
			this.ytp.StartInfo.UseShellExecute = false;
			this.ytp.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
			this.ytp.SynchronizingObject = this;
			// 
			// diag
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(488, 428);
			this.Controls.Add(this.mainTabs);
			this.Name = "diag";
			this.ShowIcon = false;
			this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "yt-dlg";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.exit);
			this.Load += new System.EventHandler(this.loaded);
			this.ResumeLayout(false);

	}

	#endregion
	private System.Windows.Forms.TabControl mainTabs;
	private System.Diagnostics.Process ytp;
}

