namespace yt_dlg
{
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
			this.doDL = new System.Windows.Forms.RadioButton();
			this.doLMP = new System.Windows.Forms.RadioButton();
			this.doGroup = new System.Windows.Forms.GroupBox();
			this.chooseApp = new System.Windows.Forms.ComboBox();
			this.doExec = new System.Windows.Forms.RadioButton();
			this.cmdStr = new System.Windows.Forms.TextBox();
			this.doManual = new System.Windows.Forms.RadioButton();
			this.doGroup.SuspendLayout();
			this.SuspendLayout();
			// 
			// doDL
			// 
			this.doDL.AutoSize = true;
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
			this.doLMP.TabStop = true;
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
			this.doGroup.Location = new System.Drawing.Point(3, 3);
			this.doGroup.Name = "doGroup";
			this.doGroup.Size = new System.Drawing.Size(378, 64);
			this.doGroup.TabIndex = 2;
			this.doGroup.TabStop = false;
			this.doGroup.Text = "What to do?";
			// 
			// chooseApp
			// 
			this.chooseApp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.chooseApp.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.chooseApp.FormattingEnabled = true;
			this.chooseApp.Location = new System.Drawing.Point(140, 18);
			this.chooseApp.Name = "chooseApp";
			this.chooseApp.Size = new System.Drawing.Size(135, 21);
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
			this.doExec.TabStop = true;
			this.doExec.Text = "Command:";
			this.doExec.UseVisualStyleBackColor = true;
			// 
			// cmdStr
			// 
			this.cmdStr.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.cmdStr.Location = new System.Drawing.Point(79, 39);
			this.cmdStr.Name = "cmdStr";
			this.cmdStr.Size = new System.Drawing.Size(293, 20);
			this.cmdStr.TabIndex = 4;
			// 
			// doManual
			// 
			this.doManual.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.doManual.AutoSize = true;
			this.doManual.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.doManual.Location = new System.Drawing.Point(278, 19);
			this.doManual.Name = "doManual";
			this.doManual.Size = new System.Drawing.Size(98, 18);
			this.doManual.TabIndex = 5;
			this.doManual.TabStop = true;
			this.doManual.Text = "Manual action";
			this.doManual.UseVisualStyleBackColor = true;
			// 
			// DLConf
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.doGroup);
			this.Name = "DLConf";
			this.Size = new System.Drawing.Size(384, 374);
			this.doGroup.ResumeLayout(false);
			this.doGroup.PerformLayout();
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
	}
}
