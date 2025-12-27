partial class DLConf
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

	#region Component Designer generated code

	/// <summary> 
	/// Required method for Designer support - do not modify 
	/// the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent()
	{
			this.components = new System.ComponentModel.Container();
			this.doDL = new System.Windows.Forms.RadioButton();
			this.doLMP = new System.Windows.Forms.RadioButton();
			this.doGroup = new System.Windows.Forms.GroupBox();
			this.doManual = new System.Windows.Forms.RadioButton();
			this.cmdStr = new System.Windows.Forms.TextBox();
			this.chooseApp = new System.Windows.Forms.ComboBox();
			this.doExec = new System.Windows.Forms.RadioButton();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.audioFmt = new System.Windows.Forms.ComboBox();
			this.videoFmt = new System.Windows.Forms.ComboBox();
			this.fmtLbl = new System.Windows.Forms.Label();
			this.tt = new System.Windows.Forms.ToolTip(this.components);
			this.xaHelp = new System.Windows.Forms.Button();
			this.fnfmt = new System.Windows.Forms.TextBox();
			this.xaLbl = new System.Windows.Forms.Label();
			this.xa = new System.Windows.Forms.TextBox();
			this.dlAddit = new System.Windows.Forms.CheckedListBox();
			this.fnfmtLbl = new System.Windows.Forms.Label();
			this.metaBtn = new System.Windows.Forms.Button();
			this.goBtn = new System.Windows.Forms.Button();
			this.vidTitle = new System.Windows.Forms.Label();
			this.vidUser = new System.Windows.Forms.Label();
			this.pages = new System.Windows.Forms.TabControl();
			this.config = new System.Windows.Forms.TabPage();
			this.logpage = new System.Windows.Forms.TabPage();
			this.dlLog = new System.Windows.Forms.RichTextBox();
			this.thumbTest = new System.Windows.Forms.PictureBox();
			this.doGroup.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.pages.SuspendLayout();
			this.config.SuspendLayout();
			this.logpage.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.thumbTest)).BeginInit();
			this.SuspendLayout();
			// 
			// doDL
			// 
			this.doDL.AutoSize = true;
			this.doDL.Checked = true;
			this.doDL.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.doDL.Location = new System.Drawing.Point(6, 19);
			this.doDL.Name = "doDL";
			this.doDL.Size = new System.Drawing.Size(79, 18);
			this.doDL.TabIndex = 0;
			this.doDL.TabStop = true;
			this.doDL.Text = "Download";
			this.doDL.UseVisualStyleBackColor = true;
			// 
			// doLMP
			// 
			this.doLMP.AutoSize = true;
			this.doLMP.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.doLMP.Location = new System.Drawing.Point(79, 19);
			this.doLMP.Name = "doLMP";
			this.doLMP.Size = new System.Drawing.Size(68, 18);
			this.doLMP.TabIndex = 1;
			this.doLMP.Text = "Open in";
			this.doLMP.UseVisualStyleBackColor = true;
			// 
			// doGroup
			// 
			this.doGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.doGroup.Controls.Add(this.doManual);
			this.doGroup.Controls.Add(this.cmdStr);
			this.doGroup.Controls.Add(this.chooseApp);
			this.doGroup.Controls.Add(this.doLMP);
			this.doGroup.Controls.Add(this.doExec);
			this.doGroup.Controls.Add(this.doDL);
			this.doGroup.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.doGroup.Location = new System.Drawing.Point(6, 6);
			this.doGroup.Name = "doGroup";
			this.doGroup.Size = new System.Drawing.Size(306, 64);
			this.doGroup.TabIndex = 2;
			this.doGroup.TabStop = false;
			this.doGroup.Text = "What to do?";
			// 
			// doManual
			// 
			this.doManual.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.doManual.AutoSize = true;
			this.doManual.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.doManual.Location = new System.Drawing.Point(206, 19);
			this.doManual.Name = "doManual";
			this.doManual.Size = new System.Drawing.Size(98, 18);
			this.doManual.TabIndex = 5;
			this.doManual.Text = "Manual action";
			this.tt.SetToolTip(this.doManual, "A dialog will appear that will give you the URLs to the video data.");
			this.doManual.UseVisualStyleBackColor = true;
			// 
			// cmdStr
			// 
			this.cmdStr.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.cmdStr.Enabled = false;
			this.cmdStr.Location = new System.Drawing.Point(79, 39);
			this.cmdStr.Name = "cmdStr";
			this.cmdStr.Size = new System.Drawing.Size(221, 20);
			this.cmdStr.TabIndex = 4;
			this.cmdStr.Text = "ffplay -i \"<VID>\" -i \"<AUD>\"";
			// 
			// chooseApp
			// 
			this.chooseApp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.chooseApp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.chooseApp.Enabled = false;
			this.chooseApp.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.chooseApp.FormattingEnabled = true;
			this.chooseApp.Location = new System.Drawing.Point(140, 18);
			this.chooseApp.Name = "chooseApp";
			this.chooseApp.Size = new System.Drawing.Size(63, 21);
			this.chooseApp.TabIndex = 2;
			// 
			// doExec
			// 
			this.doExec.AutoSize = true;
			this.doExec.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.doExec.Location = new System.Drawing.Point(6, 39);
			this.doExec.Name = "doExec";
			this.doExec.Size = new System.Drawing.Size(81, 18);
			this.doExec.TabIndex = 3;
			this.doExec.Text = "Command:";
			this.doExec.UseVisualStyleBackColor = true;
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.audioFmt);
			this.groupBox1.Controls.Add(this.videoFmt);
			this.groupBox1.Controls.Add(this.fmtLbl);
			this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.groupBox1.Location = new System.Drawing.Point(6, 76);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(147, 62);
			this.groupBox1.TabIndex = 3;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Format";
			// 
			// audioFmt
			// 
			this.audioFmt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.audioFmt.Enabled = false;
			this.audioFmt.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.audioFmt.FormattingEnabled = true;
			this.audioFmt.Location = new System.Drawing.Point(50, 35);
			this.audioFmt.Name = "audioFmt";
			this.audioFmt.Size = new System.Drawing.Size(91, 21);
			this.audioFmt.TabIndex = 2;
			this.audioFmt.Text = "bestaudio";
			// 
			// videoFmt
			// 
			this.videoFmt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.videoFmt.Enabled = false;
			this.videoFmt.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.videoFmt.FormattingEnabled = true;
			this.videoFmt.Location = new System.Drawing.Point(50, 16);
			this.videoFmt.Name = "videoFmt";
			this.videoFmt.Size = new System.Drawing.Size(91, 21);
			this.videoFmt.TabIndex = 1;
			this.videoFmt.Text = "best";
			// 
			// fmtLbl
			// 
			this.fmtLbl.AutoSize = true;
			this.fmtLbl.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.fmtLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.fmtLbl.Location = new System.Drawing.Point(6, 17);
			this.fmtLbl.Name = "fmtLbl";
			this.fmtLbl.Size = new System.Drawing.Size(49, 36);
			this.fmtLbl.TabIndex = 0;
			this.fmtLbl.Text = "Video:\r\nAudio:";
			// 
			// tt
			// 
			this.tt.AutomaticDelay = 200;
			this.tt.AutoPopDelay = 15000;
			this.tt.InitialDelay = 200;
			this.tt.ReshowDelay = 40;
			this.tt.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
			this.tt.ToolTipTitle = "About this setting";
			// 
			// xaHelp
			// 
			this.xaHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.xaHelp.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.xaHelp.Location = new System.Drawing.Point(296, 277);
			this.xaHelp.Name = "xaHelp";
			this.xaHelp.Size = new System.Drawing.Size(18, 20);
			this.xaHelp.TabIndex = 6;
			this.xaHelp.Text = "?";
			this.tt.SetToolTip(this.xaHelp, "Get list of arguments available for youtube-dl");
			this.xaHelp.UseVisualStyleBackColor = true;
			// 
			// fnfmt
			// 
			this.fnfmt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.fnfmt.Location = new System.Drawing.Point(91, 252);
			this.fnfmt.Name = "fnfmt";
			this.fnfmt.Size = new System.Drawing.Size(180, 20);
			this.fnfmt.TabIndex = 10;
			this.fnfmt.Text = "%(title)s [%(id)s].%(ext)s";
			this.tt.SetToolTip(this.fnfmt, "Output name makes use of parameters from the info JSON downloaded.\r\nClick \"View m" +
        "etadata\" for which parameters can be used.");
			// 
			// xaLbl
			// 
			this.xaLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.xaLbl.AutoSize = true;
			this.xaLbl.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.xaLbl.Location = new System.Drawing.Point(5, 280);
			this.xaLbl.Name = "xaLbl";
			this.xaLbl.Size = new System.Drawing.Size(86, 13);
			this.xaLbl.TabIndex = 4;
			this.xaLbl.Text = "Extra arguments:";
			// 
			// xa
			// 
			this.xa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.xa.Location = new System.Drawing.Point(91, 277);
			this.xa.Name = "xa";
			this.xa.Size = new System.Drawing.Size(199, 20);
			this.xa.TabIndex = 5;
			// 
			// dlAddit
			// 
			this.dlAddit.CheckOnClick = true;
			this.dlAddit.FormattingEnabled = true;
			this.dlAddit.Items.AddRange(new object[] {
            "Download info",
            "Download subtitles",
            "Download auto-subs",
            "Download thumbnail",
            "Download comments"});
			this.dlAddit.Location = new System.Drawing.Point(6, 144);
			this.dlAddit.Name = "dlAddit";
			this.dlAddit.Size = new System.Drawing.Size(147, 64);
			this.dlAddit.TabIndex = 8;
			// 
			// fnfmtLbl
			// 
			this.fnfmtLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.fnfmtLbl.AutoSize = true;
			this.fnfmtLbl.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.fnfmtLbl.Location = new System.Drawing.Point(5, 255);
			this.fnfmtLbl.Name = "fnfmtLbl";
			this.fnfmtLbl.Size = new System.Drawing.Size(84, 13);
			this.fnfmtLbl.TabIndex = 9;
			this.fnfmtLbl.Text = "Filename format:";
			// 
			// metaBtn
			// 
			this.metaBtn.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.metaBtn.Location = new System.Drawing.Point(6, 214);
			this.metaBtn.Name = "metaBtn";
			this.metaBtn.Size = new System.Drawing.Size(147, 20);
			this.metaBtn.TabIndex = 11;
			this.metaBtn.Text = "View metadata";
			this.metaBtn.UseVisualStyleBackColor = true;
			// 
			// goBtn
			// 
			this.goBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.goBtn.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.goBtn.Location = new System.Drawing.Point(277, 252);
			this.goBtn.Name = "goBtn";
			this.goBtn.Size = new System.Drawing.Size(37, 20);
			this.goBtn.TabIndex = 12;
			this.goBtn.Text = "Go";
			this.goBtn.UseVisualStyleBackColor = true;
			// 
			// vidTitle
			// 
			this.vidTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.vidTitle.AutoEllipsis = true;
			this.vidTitle.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.vidTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.vidTitle.Location = new System.Drawing.Point(161, 73);
			this.vidTitle.Name = "vidTitle";
			this.vidTitle.Size = new System.Drawing.Size(148, 20);
			this.vidTitle.TabIndex = 13;
			this.vidTitle.Text = "Sum 41 - Pieces";
			// 
			// vidUser
			// 
			this.vidUser.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.vidUser.AutoEllipsis = true;
			this.vidUser.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.vidUser.Location = new System.Drawing.Point(161, 93);
			this.vidUser.Name = "vidUser";
			this.vidUser.Size = new System.Drawing.Size(149, 13);
			this.vidUser.TabIndex = 14;
			this.vidUser.Text = "@wez35";
			// 
			// pages
			// 
			this.pages.Controls.Add(this.config);
			this.pages.Controls.Add(this.logpage);
			this.pages.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pages.Location = new System.Drawing.Point(0, 0);
			this.pages.MinimumSize = new System.Drawing.Size(320, 320);
			this.pages.Name = "pages";
			this.pages.SelectedIndex = 0;
			this.pages.Size = new System.Drawing.Size(326, 328);
			this.pages.TabIndex = 15;
			// 
			// config
			// 
			this.config.Controls.Add(this.doGroup);
			this.config.Controls.Add(this.goBtn);
			this.config.Controls.Add(this.vidUser);
			this.config.Controls.Add(this.fnfmt);
			this.config.Controls.Add(this.groupBox1);
			this.config.Controls.Add(this.fnfmtLbl);
			this.config.Controls.Add(this.vidTitle);
			this.config.Controls.Add(this.xaHelp);
			this.config.Controls.Add(this.xa);
			this.config.Controls.Add(this.thumbTest);
			this.config.Controls.Add(this.xaLbl);
			this.config.Controls.Add(this.dlAddit);
			this.config.Controls.Add(this.metaBtn);
			this.config.Location = new System.Drawing.Point(4, 22);
			this.config.Name = "config";
			this.config.Padding = new System.Windows.Forms.Padding(3);
			this.config.Size = new System.Drawing.Size(318, 302);
			this.config.TabIndex = 0;
			this.config.Text = "Config";
			this.config.UseVisualStyleBackColor = true;
			// 
			// logpage
			// 
			this.logpage.Controls.Add(this.dlLog);
			this.logpage.Location = new System.Drawing.Point(4, 22);
			this.logpage.Name = "logpage";
			this.logpage.Padding = new System.Windows.Forms.Padding(3);
			this.logpage.Size = new System.Drawing.Size(318, 302);
			this.logpage.TabIndex = 1;
			this.logpage.Text = "Log";
			this.logpage.UseVisualStyleBackColor = true;
			// 
			// dlLog
			// 
			this.dlLog.BackColor = System.Drawing.SystemColors.Window;
			this.dlLog.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dlLog.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.dlLog.Location = new System.Drawing.Point(3, 3);
			this.dlLog.Name = "dlLog";
			this.dlLog.ReadOnly = true;
			this.dlLog.Size = new System.Drawing.Size(312, 296);
			this.dlLog.TabIndex = 0;
			this.dlLog.Text = "";
			this.dlLog.WordWrap = false;
			// 
			// thumbTest
			// 
			this.thumbTest.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.thumbTest.ImageLocation = "";
			this.thumbTest.InitialImage = global::yt_dlg.Properties.Resources.loading;
			this.thumbTest.Location = new System.Drawing.Point(160, 113);
			this.thumbTest.Name = "thumbTest";
			this.thumbTest.Size = new System.Drawing.Size(152, 121);
			this.thumbTest.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.thumbTest.TabIndex = 7;
			this.thumbTest.TabStop = false;
			// 
			// DLConf
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.pages);
			this.MinimumSize = new System.Drawing.Size(326, 328);
			this.Name = "DLConf";
			this.Size = new System.Drawing.Size(326, 328);
			this.doGroup.ResumeLayout(false);
			this.doGroup.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.pages.ResumeLayout(false);
			this.config.ResumeLayout(false);
			this.config.PerformLayout();
			this.logpage.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.thumbTest)).EndInit();
			this.ResumeLayout(false);

	}

	#endregion

	private System.Windows.Forms.RadioButton doDL;
	private System.Windows.Forms.RadioButton doLMP;
	private System.Windows.Forms.GroupBox doGroup;
	private System.Windows.Forms.TextBox cmdStr;
	private System.Windows.Forms.ComboBox chooseApp;
	private System.Windows.Forms.RadioButton doExec;
	private System.Windows.Forms.RadioButton doManual;
	private System.Windows.Forms.GroupBox groupBox1;
	private System.Windows.Forms.ComboBox audioFmt;
	private System.Windows.Forms.ComboBox videoFmt;
	private System.Windows.Forms.Label fmtLbl;
	private System.Windows.Forms.ToolTip tt;
	private System.Windows.Forms.Label xaLbl;
	private System.Windows.Forms.TextBox xa;
	private System.Windows.Forms.Button xaHelp;
	private System.Windows.Forms.PictureBox thumbTest;
	private System.Windows.Forms.CheckedListBox dlAddit;
	private System.Windows.Forms.Label fnfmtLbl;
	private System.Windows.Forms.TextBox fnfmt;
	private System.Windows.Forms.Button metaBtn;
	private System.Windows.Forms.Button goBtn;
	private System.Windows.Forms.Label vidTitle;
	private System.Windows.Forms.Label vidUser;
	private System.Windows.Forms.TabControl pages;
	private System.Windows.Forms.TabPage config;
	private System.Windows.Forms.TabPage logpage;
	private System.Windows.Forms.RichTextBox dlLog;
}
