partial class JSONView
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
			System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Root");
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JSONView));
			this.items = new System.Windows.Forms.TreeView();
			this.dataicons = new System.Windows.Forms.ImageList(this.components);
			this.SuspendLayout();
			// 
			// items
			// 
			this.items.Dock = System.Windows.Forms.DockStyle.Fill;
			this.items.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.items.ImageIndex = 0;
			this.items.ImageList = this.dataicons;
			this.items.Location = new System.Drawing.Point(0, 0);
			this.items.Name = "items";
			treeNode1.Name = "Root";
			treeNode1.Text = "Root";
			this.items.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1});
			this.items.SelectedImageIndex = 0;
			this.items.ShowNodeToolTips = true;
			this.items.Size = new System.Drawing.Size(552, 469);
			this.items.TabIndex = 0;
			// 
			// dataicons
			// 
			this.dataicons.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("dataicons.ImageStream")));
			this.dataicons.TransparentColor = System.Drawing.Color.Magenta;
			this.dataicons.Images.SetKeyName(0, "root");
			this.dataicons.Images.SetKeyName(1, "null");
			this.dataicons.Images.SetKeyName(2, "bool");
			this.dataicons.Images.SetKeyName(3, "num");
			this.dataicons.Images.SetKeyName(4, "text");
			this.dataicons.Images.SetKeyName(5, "obj");
			this.dataicons.Images.SetKeyName(6, "array");
			// 
			// JSONView
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(552, 469);
			this.Controls.Add(this.items);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			this.MaximizeBox = false;
			this.Name = "JSONView";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "JSON View";
			this.ResumeLayout(false);

	}

	#endregion

	private System.Windows.Forms.TreeView items;
	private System.Windows.Forms.ImageList dataicons;
}