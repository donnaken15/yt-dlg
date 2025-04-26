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
			this.ytp = new System.Diagnostics.Process();
			this.SuspendLayout();
			// 
			// ytp
			// 
			this.ytp.StartInfo.CreateNoWindow = true;
			this.ytp.StartInfo.Domain = "";
			this.ytp.StartInfo.ErrorDialog = true;
			this.ytp.StartInfo.LoadUserProfile = false;
			this.ytp.StartInfo.Password = null;
			this.ytp.StartInfo.StandardErrorEncoding = null;
			this.ytp.StartInfo.StandardOutputEncoding = null;
			this.ytp.StartInfo.UserName = "";
			this.ytp.SynchronizingObject = this;
			// 
			// diag
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(354, 223);
			this.Name = "diag";
			this.ShowIcon = false;
			this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "yt-dlg";
			this.ResumeLayout(false);

	}

	#endregion

	private System.Diagnostics.Process ytp;
}

