using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;

namespace BmpBadge;

public class OptionForm : Form
{
	public class OptionData
	{
		public int previewWidth;

		public int cardType;

		public int grid;

		public int blockStyle;

		public OptionData(int width, int cardtype, int _grid, int _blockmode)
		{
			width = previewWidth;
			cardType = cardtype;
			grid = _grid;
			blockStyle = _blockmode;
		}
	}

	private const int MAX_CARDTYPE = 6;

	public bool EnableSendAddress = false;

	private XmlDocument xmldoc = new XmlDocument();

	private XmlElement root;

	private RadioButton[] rdCardtype = new RadioButton[6];

	private string xmlfile = null;

	private Control[] ControlList;

	private string CurCountryName;

	private int _cardType;

	private OptionData opdata;

	private IContainer components = null;

	private ComboBox cb_blockmode;

	private ComboBox cb_PreHeight;

	private CheckBox ck_SendAddress;

	private GroupBox typeGroup;

	private RadioButton rb_badge_rgb_12;

	private RadioButton rb_badge_11;

	private RadioButton rb_badge_rgb_16;

	private RadioButton rb_badge_12;

	private RadioButton rb_badge_16;

	private Panel panel2;

	private Label previewheight;

	private GroupBox customerGroup;

	private Button btn_cancel;

	private Button btn_save;

	private ComboBox cb_rows;

	private Label lb_rows;

	private CheckBox ck_Grid;

	private Label previewwidth;

	private ComboBox cb_PreWidth;

	private Label style;

	private GroupBox prevgroup;

	private Panel panel1;

	private RadioButton rb_badge_rgb_11;

	public int CardType
	{
		get
		{
			return _cardType;
		}
		set
		{
			_cardType = value;
		}
	}

	public OptionForm(string st)
	{
		CurCountryName = st;
		InitializeComponent();
	}

	public OptionData getOptions()
	{
		return opdata;
	}

	private void OptionFrm_Load(object sender, EventArgs e)
	{
		rdCardtype[0] = rb_badge_11;
		rdCardtype[1] = rb_badge_12;
		rdCardtype[2] = rb_badge_16;
		rdCardtype[3] = rb_badge_rgb_12;
		rdCardtype[4] = rb_badge_rgb_16;
		rdCardtype[5] = rb_badge_rgb_11;
		try
		{
			ControlList = new Control[15]
			{
				prevgroup, previewwidth, previewheight, ck_Grid, style, cb_blockmode, typeGroup, rb_badge_11, rb_badge_12, rb_badge_16,
				rb_badge_rgb_12, rb_badge_rgb_16, btn_save, btn_cancel, ck_SendAddress
			};
			Text = LoadLanguage(CurCountryName);
		}
		catch
		{
		}
		try
		{
			ck_SendAddress.Checked = EnableSendAddress;
			xmlfile = "ConfigFiles//BadgeConfig.xml";
			xmldoc.Load(xmlfile);
			root = xmldoc.DocumentElement;
			if (root.Name != "l12badge")
			{
				throw new Exception("XML configuration file corrupt");
			}
			cb_PreWidth.Text = root.ChildNodes[3].InnerText;
			rdCardtype[Convert.ToInt32(root.ChildNodes[6].InnerText)].Checked = true;
			cb_blockmode.SelectedIndex = Convert.ToInt32(root.ChildNodes[7].InnerText);
			ck_Grid.Checked = root.ChildNodes[8].InnerText == "1";
			cb_PreHeight.Text = root.ChildNodes[9].InnerText;
			cb_rows.SelectedItem = root.ChildNodes[9].InnerText;
		}
		catch
		{
		}
	}

	private void btn_save_Click(object sender, EventArgs e)
	{
		root.ChildNodes[3].InnerText = cb_PreWidth.Text;
		for (int i = 0; i < 6; i++)
		{
			if (rdCardtype[i].Checked)
			{
				if (i == 0 || i == 5)
				{
					root.ChildNodes[9].InnerText = "11";
				}
				else if (i == 1 || i == 3)
				{
					root.ChildNodes[9].InnerText = "12";
				}
				else if (i == 2 || i == 4)
				{
					root.ChildNodes[9].InnerText = "16";
				}
				CardType = i;
				root.ChildNodes[6].InnerText = i.ToString();
				break;
			}
		}
		root.ChildNodes[7].InnerText = cb_blockmode.SelectedIndex.ToString();
		root.ChildNodes[8].InnerText = (ck_Grid.Checked ? "1" : "0".ToString());
		xmldoc.Save(xmlfile);
		opdata = new OptionData(Convert.ToInt32(cb_PreWidth.Text), Convert.ToInt32(CardType), ck_Grid.Checked ? 1 : 0, cb_blockmode.SelectedIndex);
	}

	private string LoadLanguage(string lanname)
	{
		string result = null;
		if (lanname == null || lanname == string.Empty)
		{
			return null;
		}
		XmlDocument xmlDocument = null;
		try
		{
			xmlDocument = new XmlDocument();
			string text = lanname switch
			{
				"CHS" => "Chinese (Simplified)", 
				"CHT" => "Chinese (Traditional)", 
				"JPN" => "Japanese", 
				"KOR" => "Korea", 
				"SPA" => "Spanish", 
				_ => "english", 
			};
			xmlDocument.Load("language\\" + text + ".xml");
			XmlElement documentElement = xmlDocument.DocumentElement;
			if (documentElement == null || documentElement.Name != "bmpbadge" || documentElement.Attributes["lan"].Value.ToLower() != text.ToLower())
			{
				throw new Exception("错误的语言包格式\r\n");
			}
			int num = 0;
			foreach (XmlNode childNode in documentElement.ChildNodes)
			{
				if (!(childNode.Name == "option"))
				{
					continue;
				}
				result = childNode.Attributes["text"].Value.ToString();
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (!(childNode2.Name == "OptionGroup"))
					{
						continue;
					}
					ControlList[num++].Text = childNode2.Attributes["text"].Value.ToString();
					foreach (XmlNode childNode3 in childNode2.ChildNodes)
					{
						if (childNode3.Attributes["type"].Value == "0")
						{
							ControlList[num++].Text = childNode3.InnerText;
						}
						else if (childNode3.Attributes["type"].Value == "1")
						{
							ComboBox comboBox = (ComboBox)ControlList[num++];
							for (int i = 0; i < childNode3.ChildNodes.Count; i++)
							{
								comboBox.Items[i] = childNode3.ChildNodes[i].InnerText;
							}
						}
						else if (childNode3.Attributes["type"].Value == "3")
						{
							ControlList[num++].Tag = childNode3.InnerText;
						}
					}
				}
			}
		}
		catch
		{
		}
		return result;
	}

	private void btn_cancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void ck_SendAddress_CheckedChanged(object sender, EventArgs e)
	{
		if (ck_SendAddress.Checked)
		{
			EnableSendAddress = true;
		}
		else
		{
			EnableSendAddress = false;
		}
	}

	private void pictureBox5_Click(object sender, EventArgs e)
	{
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
	}

	private void pictureBox3_Click(object sender, EventArgs e)
	{
	}

	private void pictureBox4_Click(object sender, EventArgs e)
	{
	}

	private void pictureBox2_Click(object sender, EventArgs e)
	{
	}

	private void rb_badge_11_CheckedChanged(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.cb_blockmode = new System.Windows.Forms.ComboBox();
		this.ck_SendAddress = new System.Windows.Forms.CheckBox();
		this.cb_PreHeight = new System.Windows.Forms.ComboBox();
		this.typeGroup = new System.Windows.Forms.GroupBox();
		this.rb_badge_rgb_12 = new System.Windows.Forms.RadioButton();
		this.rb_badge_11 = new System.Windows.Forms.RadioButton();
		this.rb_badge_rgb_16 = new System.Windows.Forms.RadioButton();
		this.rb_badge_12 = new System.Windows.Forms.RadioButton();
		this.rb_badge_16 = new System.Windows.Forms.RadioButton();
		this.panel2 = new System.Windows.Forms.Panel();
		this.customerGroup = new System.Windows.Forms.GroupBox();
		this.previewheight = new System.Windows.Forms.Label();
		this.cb_rows = new System.Windows.Forms.ComboBox();
		this.lb_rows = new System.Windows.Forms.Label();
		this.btn_save = new System.Windows.Forms.Button();
		this.btn_cancel = new System.Windows.Forms.Button();
		this.ck_Grid = new System.Windows.Forms.CheckBox();
		this.previewwidth = new System.Windows.Forms.Label();
		this.cb_PreWidth = new System.Windows.Forms.ComboBox();
		this.style = new System.Windows.Forms.Label();
		this.prevgroup = new System.Windows.Forms.GroupBox();
		this.panel1 = new System.Windows.Forms.Panel();
		this.rb_badge_rgb_11 = new System.Windows.Forms.RadioButton();
		this.typeGroup.SuspendLayout();
		this.panel2.SuspendLayout();
		this.customerGroup.SuspendLayout();
		this.prevgroup.SuspendLayout();
		this.panel1.SuspendLayout();
		base.SuspendLayout();
		this.cb_blockmode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_blockmode.FormattingEnabled = true;
		this.cb_blockmode.Items.AddRange(new object[2] { "Circle", "Rectangle" });
		this.cb_blockmode.Location = new System.Drawing.Point(405, 40);
		this.cb_blockmode.Name = "cb_blockmode";
		this.cb_blockmode.Size = new System.Drawing.Size(116, 20);
		this.cb_blockmode.TabIndex = 19;
		this.ck_SendAddress.AutoSize = true;
		this.ck_SendAddress.Location = new System.Drawing.Point(793, 54);
		this.ck_SendAddress.Name = "ck_SendAddress";
		this.ck_SendAddress.Size = new System.Drawing.Size(96, 16);
		this.ck_SendAddress.TabIndex = 25;
		this.ck_SendAddress.Text = "Send Address";
		this.ck_SendAddress.UseVisualStyleBackColor = true;
		this.ck_SendAddress.CheckedChanged += new System.EventHandler(ck_SendAddress_CheckedChanged);
		this.cb_PreHeight.FormattingEnabled = true;
		this.cb_PreHeight.Items.AddRange(new object[10] { "7", "8", "9", "10", "11", "12", "13", "14", "15", "16" });
		this.cb_PreHeight.Location = new System.Drawing.Point(286, 22);
		this.cb_PreHeight.Name = "cb_PreHeight";
		this.cb_PreHeight.Size = new System.Drawing.Size(68, 20);
		this.cb_PreHeight.TabIndex = 24;
		this.cb_PreHeight.Text = "12";
		this.cb_PreHeight.Visible = false;
		this.typeGroup.Controls.Add(this.rb_badge_rgb_11);
		this.typeGroup.Controls.Add(this.rb_badge_rgb_12);
		this.typeGroup.Controls.Add(this.rb_badge_11);
		this.typeGroup.Controls.Add(this.rb_badge_rgb_16);
		this.typeGroup.Controls.Add(this.rb_badge_12);
		this.typeGroup.Controls.Add(this.rb_badge_16);
		this.typeGroup.Location = new System.Drawing.Point(4, 37);
		this.typeGroup.Name = "typeGroup";
		this.typeGroup.Size = new System.Drawing.Size(748, 203);
		this.typeGroup.TabIndex = 0;
		this.typeGroup.TabStop = false;
		this.typeGroup.Text = "类型设置";
		this.rb_badge_rgb_12.AutoSize = true;
		this.rb_badge_rgb_12.Location = new System.Drawing.Point(444, 96);
		this.rb_badge_rgb_12.Name = "rb_badge_rgb_12";
		this.rb_badge_rgb_12.Size = new System.Drawing.Size(83, 16);
		this.rb_badge_rgb_12.TabIndex = 8;
		this.rb_badge_rgb_12.TabStop = true;
		this.rb_badge_rgb_12.Text = "七彩12点阵";
		this.rb_badge_rgb_12.UseVisualStyleBackColor = true;
		this.rb_badge_11.AutoSize = true;
		this.rb_badge_11.Location = new System.Drawing.Point(16, 40);
		this.rb_badge_11.Name = "rb_badge_11";
		this.rb_badge_11.Size = new System.Drawing.Size(83, 16);
		this.rb_badge_11.TabIndex = 7;
		this.rb_badge_11.TabStop = true;
		this.rb_badge_11.Text = "单色11点阵";
		this.rb_badge_11.UseVisualStyleBackColor = true;
		this.rb_badge_11.CheckedChanged += new System.EventHandler(rb_badge_11_CheckedChanged);
		this.rb_badge_rgb_16.AutoSize = true;
		this.rb_badge_rgb_16.Location = new System.Drawing.Point(444, 152);
		this.rb_badge_rgb_16.Name = "rb_badge_rgb_16";
		this.rb_badge_rgb_16.Size = new System.Drawing.Size(83, 16);
		this.rb_badge_rgb_16.TabIndex = 4;
		this.rb_badge_rgb_16.TabStop = true;
		this.rb_badge_rgb_16.Text = "七彩16点阵";
		this.rb_badge_rgb_16.UseVisualStyleBackColor = true;
		this.rb_badge_12.AutoSize = true;
		this.rb_badge_12.Location = new System.Drawing.Point(16, 96);
		this.rb_badge_12.Name = "rb_badge_12";
		this.rb_badge_12.Size = new System.Drawing.Size(83, 16);
		this.rb_badge_12.TabIndex = 3;
		this.rb_badge_12.TabStop = true;
		this.rb_badge_12.Text = "单色12点阵";
		this.rb_badge_12.UseVisualStyleBackColor = true;
		this.rb_badge_16.AutoSize = true;
		this.rb_badge_16.Location = new System.Drawing.Point(16, 152);
		this.rb_badge_16.Name = "rb_badge_16";
		this.rb_badge_16.Size = new System.Drawing.Size(83, 16);
		this.rb_badge_16.TabIndex = 0;
		this.rb_badge_16.TabStop = true;
		this.rb_badge_16.Text = "单色16点阵";
		this.rb_badge_16.UseVisualStyleBackColor = true;
		this.panel2.Controls.Add(this.customerGroup);
		this.panel2.Controls.Add(this.typeGroup);
		this.panel2.Location = new System.Drawing.Point(12, 124);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(772, 250);
		this.panel2.TabIndex = 23;
		this.customerGroup.Controls.Add(this.previewheight);
		this.customerGroup.Controls.Add(this.cb_PreHeight);
		this.customerGroup.Controls.Add(this.cb_rows);
		this.customerGroup.Controls.Add(this.lb_rows);
		this.customerGroup.Location = new System.Drawing.Point(4, 262);
		this.customerGroup.Name = "customerGroup";
		this.customerGroup.Size = new System.Drawing.Size(748, 60);
		this.customerGroup.TabIndex = 1;
		this.customerGroup.TabStop = false;
		this.customerGroup.Text = "自定义类型";
		this.customerGroup.Visible = false;
		this.previewheight.AutoSize = true;
		this.previewheight.Location = new System.Drawing.Point(409, 22);
		this.previewheight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.previewheight.Name = "previewheight";
		this.previewheight.Size = new System.Drawing.Size(77, 12);
		this.previewheight.TabIndex = 23;
		this.previewheight.Text = "Prew Height:";
		this.previewheight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.previewheight.Visible = false;
		this.cb_rows.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_rows.FormattingEnabled = true;
		this.cb_rows.ImeMode = System.Windows.Forms.ImeMode.On;
		this.cb_rows.Items.AddRange(new object[10] { "7", "8", "9", "10", "11", "12", "13", "14", "15", "16" });
		this.cb_rows.Location = new System.Drawing.Point(93, 29);
		this.cb_rows.Name = "cb_rows";
		this.cb_rows.Size = new System.Drawing.Size(67, 20);
		this.cb_rows.TabIndex = 1;
		this.lb_rows.AutoSize = true;
		this.lb_rows.Location = new System.Drawing.Point(45, 32);
		this.lb_rows.Name = "lb_rows";
		this.lb_rows.Size = new System.Drawing.Size(29, 12);
		this.lb_rows.TabIndex = 0;
		this.lb_rows.Text = "行数";
		this.btn_save.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btn_save.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.btn_save.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.btn_save.Location = new System.Drawing.Point(863, 197);
		this.btn_save.Name = "btn_save";
		this.btn_save.Size = new System.Drawing.Size(115, 36);
		this.btn_save.TabIndex = 24;
		this.btn_save.Text = "OK";
		this.btn_save.UseVisualStyleBackColor = true;
		this.btn_save.Click += new System.EventHandler(btn_save_Click);
		this.btn_cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btn_cancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.btn_cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btn_cancel.Location = new System.Drawing.Point(863, 286);
		this.btn_cancel.Name = "btn_cancel";
		this.btn_cancel.Size = new System.Drawing.Size(115, 36);
		this.btn_cancel.TabIndex = 25;
		this.btn_cancel.Text = "Cancel";
		this.btn_cancel.UseVisualStyleBackColor = true;
		this.btn_cancel.Click += new System.EventHandler(btn_cancel_Click);
		this.ck_Grid.AutoSize = true;
		this.ck_Grid.Checked = true;
		this.ck_Grid.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ck_Grid.Location = new System.Drawing.Point(566, 40);
		this.ck_Grid.Name = "ck_Grid";
		this.ck_Grid.Size = new System.Drawing.Size(48, 16);
		this.ck_Grid.TabIndex = 18;
		this.ck_Grid.Text = "grid";
		this.ck_Grid.UseVisualStyleBackColor = true;
		this.previewwidth.AutoSize = true;
		this.previewwidth.Location = new System.Drawing.Point(12, 40);
		this.previewwidth.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.previewwidth.Name = "previewwidth";
		this.previewwidth.Size = new System.Drawing.Size(65, 12);
		this.previewwidth.TabIndex = 16;
		this.previewwidth.Text = "Prew Wdth:";
		this.previewwidth.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cb_PreWidth.FormattingEnabled = true;
		this.cb_PreWidth.Items.AddRange(new object[112]
		{
			"21", "22", "23", "24", "25", "26", "27", "28", "29", "30",
			"31", "32", "33", "34", "35", "36", "37", "38", "39", "40",
			"41", "42", "43", "44", "45", "46", "47", "48", "49", "50",
			"51", "52", "53", "54", "55", "56", "57", "58", "59", "60",
			"61", "62", "63", "64", "65", "66", "67", "68", "69", "70",
			"71", "72", "73", "74", "75", "76", "77", "78", "79", "80",
			"81", "82", "83", "84", "85", "86", "87", "88", "89", "90",
			"91", "92", "9*3", "94", "95", "96", "97", "98", "99", "100",
			"101", "102", "103", "104", "105", "106", "107", "108", "109", "110",
			"111", "112", "113", "114", "115", "116", "117", "118", "119", "120",
			"121", "122", "123", "124", "125", "126", "127", "128", "129", "130",
			"131", "132"
		});
		this.cb_PreWidth.Location = new System.Drawing.Point(182, 40);
		this.cb_PreWidth.Name = "cb_PreWidth";
		this.cb_PreWidth.Size = new System.Drawing.Size(88, 20);
		this.cb_PreWidth.TabIndex = 20;
		this.cb_PreWidth.Text = "64";
		this.style.Location = new System.Drawing.Point(285, 29);
		this.style.Name = "style";
		this.style.Size = new System.Drawing.Size(118, 41);
		this.style.TabIndex = 22;
		this.style.Text = "Style：";
		this.style.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.prevgroup.Controls.Add(this.cb_blockmode);
		this.prevgroup.Controls.Add(this.ck_Grid);
		this.prevgroup.Controls.Add(this.previewwidth);
		this.prevgroup.Controls.Add(this.style);
		this.prevgroup.Controls.Add(this.cb_PreWidth);
		this.prevgroup.Location = new System.Drawing.Point(3, 3);
		this.prevgroup.Name = "prevgroup";
		this.prevgroup.Size = new System.Drawing.Size(749, 101);
		this.prevgroup.TabIndex = 0;
		this.prevgroup.TabStop = false;
		this.prevgroup.Text = "预览设置";
		this.panel1.Controls.Add(this.prevgroup);
		this.panel1.Location = new System.Drawing.Point(12, 11);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(772, 107);
		this.panel1.TabIndex = 22;
		this.rb_badge_rgb_11.AutoSize = true;
		this.rb_badge_rgb_11.Location = new System.Drawing.Point(444, 40);
		this.rb_badge_rgb_11.Name = "rb_badge_rgb_11";
		this.rb_badge_rgb_11.Size = new System.Drawing.Size(83, 16);
		this.rb_badge_rgb_11.TabIndex = 9;
		this.rb_badge_rgb_11.TabStop = true;
		this.rb_badge_rgb_11.Text = "七彩11点阵";
		this.rb_badge_rgb_11.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(1030, 404);
		base.Controls.Add(this.btn_cancel);
		base.Controls.Add(this.btn_save);
		base.Controls.Add(this.ck_SendAddress);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.panel1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "OptionForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Options";
		base.Load += new System.EventHandler(OptionFrm_Load);
		this.typeGroup.ResumeLayout(false);
		this.typeGroup.PerformLayout();
		this.panel2.ResumeLayout(false);
		this.customerGroup.ResumeLayout(false);
		this.customerGroup.PerformLayout();
		this.prevgroup.ResumeLayout(false);
		this.prevgroup.PerformLayout();
		this.panel1.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
