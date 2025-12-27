using System;
using System.Collections.Generic;
using System.Windows.Forms;

public partial class JSONView : Form
{
	static TreeNode json2tree(object key, JSONNode value)
	{
		int icon = 0;
		bool single = true;
		// awful
		if (value.IsArray)
		{
			icon = 6;
			single = false;
		}
		else if (value.IsBoolean)
			icon = 2;
		else if (value.IsNull)
			icon = 1;
		else if (value.IsNumber)
			icon = 3;
		else if (value.IsObject)
		{
			icon = 5;
			single = false;
		}
		else if (value.IsString)
			icon = 4;
		else
			throw new Exception("Unknown type");
		string itemname = key.ToString();
		if (key.GetType() == typeof(int))
			itemname = '[' + itemname + ']';
		if (single)
			itemname = itemname.PadRight(20) + " : " + value.Value.FirstPart(40).Replace("\n", "\\n");
		TreeNode treeitem = new TreeNode(itemname, icon, icon);
		if (!single)
			RenderNodes(treeitem, (value.IsArray ? (JSONNode)value.AsArray : value.AsObject));
		else
			treeitem.ToolTipText = value.Value;
		return treeitem;
	}
	public static void RenderNodes(TreeNode parent, JSONNode node)
	{
		if (node.IsArray)
		{
			int i = 0;
			foreach (JSONNode value in node.AsArray)
			{
				parent.Nodes.Add(json2tree(i, value));
				i++;
			}
		}
		else if (node.IsObject)
			foreach (KeyValuePair<string, JSONNode> kv in node)
				parent.Nodes.Add(json2tree(kv.Key, kv.Value));
	}

	public JSONView(JSONNode node, string title)
	{
		InitializeComponent();
		if (title != "")
		{
			Text += " - " + title;
			items.Nodes[0].Text += " ("+title+')';
		}
		RenderNodes(items.Nodes[0], node);
		items.Nodes[0].Expand();
	}
}
