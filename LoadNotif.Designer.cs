partial class LoadNotif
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
			this.components = new System.ComponentModel.Container();
			this.pbar = new System.Windows.Forms.ProgressBar();
			this.stupid = new System.Windows.Forms.Timer(this.components);
			this.SuspendLayout();
			// 
			// pbar
			// 
			this.pbar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.pbar.Location = new System.Drawing.Point(2, 2);
			this.pbar.MarqueeAnimationSpeed = 16;
			this.pbar.Name = "pbar";
			this.pbar.Size = new System.Drawing.Size(273, 20);
			this.pbar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
			this.pbar.TabIndex = 0;
			this.pbar.Value = 5;
			// 
			// stupid
			// 
			this.stupid.Enabled = true;
			this.stupid.Interval = 10;
			this.stupid.Tick += new System.EventHandler(this.closeOut);
			// 
			// LoadNotif
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(277, 24);
			this.ControlBox = false;
			this.Controls.Add(this.pbar);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "LoadNotif";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LoadNotif_FormClosing);
			this.ResumeLayout(false);

	}

	#endregion

	private System.Windows.Forms.ProgressBar pbar;
	private System.Windows.Forms.Timer stupid;
}