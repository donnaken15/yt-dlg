partial class ArgsList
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
			this.text = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// text
			// 
			this.text.BackColor = System.Drawing.SystemColors.Window;
			this.text.Dock = System.Windows.Forms.DockStyle.Fill;
			this.text.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.text.Location = new System.Drawing.Point(0, 0);
			this.text.Multiline = true;
			this.text.Name = "text";
			this.text.ReadOnly = true;
			this.text.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.text.Size = new System.Drawing.Size(602, 354);
			this.text.TabIndex = 0;
			this.text.Text = "Monospace text Monospace text Monospace text\r\n Monospace text Monospace text Mono" +
    "space text\r\n  Monospace text Monospace text Monospace text\r\n   Monospace text Mo" +
    "nospace text Monospace text\r\n\r\n";
			this.text.WordWrap = false;
			// 
			// ArgsList
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(602, 354);
			this.Controls.Add(this.text);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "ArgsList";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "List of arguments";
			this.ResumeLayout(false);
			this.PerformLayout();

	}

	#endregion

	private System.Windows.Forms.TextBox text;
}