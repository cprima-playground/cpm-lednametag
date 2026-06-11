using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace BmpBadge;

public class frmAddressSend : Form
{
	public uint Address;

	public int Option = 0;

	private IContainer components = null;

	private Button Btn_SendAddress;

	private Button Btn_SendByAddress;

	private Label lb_Address;

	private TextBox txtAddress;

	private Button Btn_IgnoreAddress;

	private Label label1;

	public frmAddressSend()
	{
		InitializeComponent();
	}

	private void frmAddressSend_Load(object sender, EventArgs e)
	{
	}

	private void Btn_SendAddress_Click(object sender, EventArgs e)
	{
		Option = 1;
		Done();
	}

	private void Btn_SendByAddress_Click(object sender, EventArgs e)
	{
		Option = 2;
		Done();
	}

	private void Btn_IgnoreAddress_Click(object sender, EventArgs e)
	{
		Option = 0;
		Done();
	}

	private void Done()
	{
		try
		{
			Address = ushort.Parse(txtAddress.Text);
		}
		catch
		{
			MessageBox.Show("请输入数值0-9999", "错误参数");
			return;
		}
		if (Address > 9999)
		{
			MessageBox.Show("请输入数值0-9999", "错误参数");
		}
		else
		{
			Close();
		}
	}

	private void frmAddressSend_FormClosing(object sender, FormClosingEventArgs e)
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
		this.Btn_SendAddress = new System.Windows.Forms.Button();
		this.Btn_SendByAddress = new System.Windows.Forms.Button();
		this.lb_Address = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Btn_IgnoreAddress = new System.Windows.Forms.Button();
		this.label1 = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.Btn_SendAddress.Location = new System.Drawing.Point(12, 85);
		this.Btn_SendAddress.Name = "Btn_SendAddress";
		this.Btn_SendAddress.Size = new System.Drawing.Size(112, 23);
		this.Btn_SendAddress.TabIndex = 0;
		this.Btn_SendAddress.Text = "Send Address";
		this.Btn_SendAddress.UseVisualStyleBackColor = true;
		this.Btn_SendAddress.Click += new System.EventHandler(Btn_SendAddress_Click);
		this.Btn_SendByAddress.Location = new System.Drawing.Point(141, 85);
		this.Btn_SendByAddress.Name = "Btn_SendByAddress";
		this.Btn_SendByAddress.Size = new System.Drawing.Size(112, 23);
		this.Btn_SendByAddress.TabIndex = 1;
		this.Btn_SendByAddress.Text = "Send By Address";
		this.Btn_SendByAddress.UseVisualStyleBackColor = true;
		this.Btn_SendByAddress.Click += new System.EventHandler(Btn_SendByAddress_Click);
		this.lb_Address.AutoSize = true;
		this.lb_Address.Location = new System.Drawing.Point(22, 38);
		this.lb_Address.Name = "lb_Address";
		this.lb_Address.Size = new System.Drawing.Size(53, 12);
		this.lb_Address.TabIndex = 2;
		this.lb_Address.Text = "Address:";
		this.txtAddress.Location = new System.Drawing.Point(101, 35);
		this.txtAddress.MaxLength = 4;
		this.txtAddress.Name = "txtAddress";
		this.txtAddress.Size = new System.Drawing.Size(152, 21);
		this.txtAddress.TabIndex = 3;
		this.Btn_IgnoreAddress.Location = new System.Drawing.Point(272, 85);
		this.Btn_IgnoreAddress.Name = "Btn_IgnoreAddress";
		this.Btn_IgnoreAddress.Size = new System.Drawing.Size(112, 23);
		this.Btn_IgnoreAddress.TabIndex = 4;
		this.Btn_IgnoreAddress.Text = "Ignore Address";
		this.Btn_IgnoreAddress.UseVisualStyleBackColor = true;
		this.Btn_IgnoreAddress.Click += new System.EventHandler(Btn_IgnoreAddress_Click);
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(279, 38);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(77, 12);
		this.label1.TabIndex = 5;
		this.label1.Text = "Range:0~9999";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(396, 139);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.Btn_IgnoreAddress);
		base.Controls.Add(this.txtAddress);
		base.Controls.Add(this.lb_Address);
		base.Controls.Add(this.Btn_SendByAddress);
		base.Controls.Add(this.Btn_SendAddress);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.Name = "frmAddressSend";
		this.Text = "frmAddressSend";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frmAddressSend_FormClosing);
		base.Load += new System.EventHandler(frmAddressSend_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
