#define DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.IO.Ports;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using BmpBadge.Properties;
using ConfigManager;
using LanLoader;
using RTF2ColPair;
using SplashDialog;
using Sunisoft.IrisSkin;
using TxtBmpImageShower;

namespace BmpBadge;

public class MainForm : Form
{
	public enum CardType
	{
		LED_11,
		LED_12,
		LED_16,
		LED_RGB_12,
		LED_RGB_16
	}

	private delegate void SerIntegerValue(int val);

	private enum SendOption
	{
		IgnoreAddress,
		WriteAddress,
		SendToAddress
	}

	private enum ColorSel
	{
		R,
		G,
		B,
		RG,
		RB,
		GB,
		W
	}

	private delegate void dlgClearObjectItem(object obj);

	private delegate void dlgAddObjectItem(object obj, object item);

	private delegate void dlgSelectObjectItem(object obj, object index);

	private delegate void dlgOpenDevicePort();

	private delegate void dlgCloseDevicePort();

	public const int WM_DEVICECHANGE = 537;

	public const int DBT_DEVICEARRIVAL = 32768;

	public const int DBT_CONFIGCHANGECANCELED = 25;

	public const int DBT_CONFIGCHANGED = 24;

	public const int DBT_CUSTOMEVENT = 32774;

	public const int DBT_DEVICEQUERYREMOVE = 32769;

	public const int DBT_DEVICEQUERYREMOVEFAILED = 32770;

	public const int DBT_DEVICEREMOVECOMPLETE = 32772;

	public const int DBT_DEVICEREMOVEPENDING = 32771;

	public const int DBT_DEVICETYPESPECIFIC = 32773;

	public const int DBT_DEVNODES_CHANGED = 7;

	public const int DBT_QUERYCHANGECONFIG = 23;

	public const int DBT_USERDEFINED = 65535;

	private IContainer components = null;

	private GroupBox MessageGropup;

	private global::TxtBmpImageShower.TxtBmpImageShower BmpPixelShower;

	private System.Windows.Forms.Timer MovingTimer;

	private HScrollBar hImageScorll;

	private Label lb_port;

	private ComboBox cb_SerialPortName;

	private ProgressBar pg_SendProcess;

	private Button Btn_Exit;

	private Button Btn_Send;

	private Label Usage;

	private Label lb_brightness;

	private ComboBox cb_Brightness;

	private MenuStrip menuStrip1;

	private ToolStripMenuItem Btn_File;

	private ToolStripMenuItem Btn_Save;

	private ToolStripMenuItem Btn_Open;

	private ToolStripMenuItem Btn_Quit;

	private ToolStripMenuItem Btn_Help;

	private ToolStripMenuItem Btn_About;

	private ToolStripMenuItem Btn_Saveas;

	private ToolStripMenuItem Btn_New;

	private Panel panel1;

	private ToolStrip toolStrip1;

	private ToolStripButton toolStripButton1;

	private ToolStripButton toolStripButton2;

	private ToolStripButton toolStripButton3;

	private ToolStripSeparator toolStripSeparator1;

	private ToolStripButton toolStripButton4;

	private ToolStripButton toolStripButton5;

	private ToolStripButton toolStripButton6;

	private ToolStripButton toolStripButton7;

	private ToolStripButton toolStripButton8;

	private ToolStripButton toolStripButton9;

	private ToolStripButton toolStripButton10;

	private ToolStripButton toolStripButton11;

	private ToolStripButton toolStripButton12;

	private ToolStripButton toolStripButton13;

	private ToolStripButton toolStripButton14;

	private ToolStripButton toolStripButton15;

	private ToolStripButton toolStripButton16;

	private CheckBox ck_vFat7;

	private CheckBox ck_select7;

	private CheckBox ck_vFat6;

	private CheckBox ck_select6;

	private CheckBox ck_vFat5;

	private CheckBox ck_select5;

	private CheckBox ck_vFatl4;

	private CheckBox ck_select4;

	private CheckBox ck_vFat3;

	private CheckBox ck_select3;

	private CheckBox ck_vFat2;

	private CheckBox ck_select2;

	private CheckBox ck_vFat1;

	private CheckBox ck_select1;

	private CheckBox ck_vFat0;

	private CheckBox ck_select0;

	private Label lb_fall;

	private Label lb_select;

	private ToolStripMenuItem Btn_Config;

	private ToolStripMenuItem Btn_Option;

	private ToolStripMenuItem Btn_Lan;

	private ToolStripButton toolStripButton17;

	private ToolStripButton toolStripButton18;

	private ToolStripButton toolStripButton19;

	private Label lb_Document;

	private Label lb_message;

	private PictureBox pb_SpaceUsed;

	private Button btn_font_no;

	private Button btn_font_yes;

	private Button Btn_Preview;

	private Button Btn_ClearImage;

	private TextBox tb_Adjust;

	private ComboBox cb_FontName;

	private Button Btn_Down;

	private Button Btn_Up;

	private CheckBox ck_Italic;

	private CheckBox ck_Bold;

	private Button Btn_LoadPic;

	private Button Btn_SavePic;

	private ComboBox cb_FontSize;

	private Label size;

	private Label TopOff;

	private Button Btn_UpPasteText;

	private Label font;

	private RichTextBox txt_message1;

	private RichTextBox txt_message0;

	private RichTextBox txt_message7;

	private RichTextBox txt_message6;

	private RichTextBox txt_message5;

	private RichTextBox txt_message4;

	private RichTextBox txt_message3;

	private RichTextBox txt_message2;

	private Label lb_Used;

	private Label lb_filepath;

	private Button Btn_W;

	private Button Btn_GB;

	private Button Btn_RB;

	private Button Btn_RG;

	private Button Btn_B;

	private Button Btn_G;

	private Button Btn_R;

	private ToolStripMenuItem Btn_Send_Menu;

	private ToolStripMenuItem Btn_IgnAddr;

	private ToolStripMenuItem Btn_WrAddr;

	private ToolStripMenuItem Btn_SendAddr;

	private ToolStripMenuItem Btn_HelpDoc;

	private RadioButton rb_manual;

	private RadioButton rb_auto;

	private ComboBox cb_addr;

	private SkinEngine skinEngine1;

	private ToolStripMenuItem Btn_Skin;

	private ToolStripMenuItem Btn_Original;

	private RadioButton rb_red;

	private RadioButton rb_green;

	private RadioButton rb_blue;

	private RadioButton rb_rg;

	private RadioButton rb_rb;

	private RadioButton rb_gb;

	private RadioButton rb_white;

	private Panel panel3;

	private GroupBox TextGroup;

	private GroupBox ParametersGroup;

	private Button btn_font2;

	private Button btn_font1;

	private Button btn_font0;

	private Label lb_font;

	private Button btn_font7;

	private Label lb_showmode;

	private Label lb_speed;

	private Button btn_font6;

	private Label lb_flash;

	private Button btn_font5;

	private Label lb_lamp;

	private Button btn_font4;

	private ComboBox cb_speed0;

	private Button btn_font3;

	private ComboBox cb_showmode0;

	private CheckBox ck_flash0;

	private CheckBox ck_lamp0;

	private ComboBox cb_speed1;

	private ComboBox cb_showmode1;

	private CheckBox ck_flash1;

	private CheckBox ck_lamp1;

	private CheckBox ck_lamp7;

	private ComboBox cb_speed2;

	private CheckBox ck_flash7;

	private ComboBox cb_showmode2;

	private ComboBox cb_showmode7;

	private CheckBox ck_flash2;

	private ComboBox cb_speed7;

	private CheckBox ck_lamp2;

	private ComboBox cb_speed3;

	private ComboBox cb_showmode3;

	private CheckBox ck_flash3;

	private CheckBox ck_lamp6;

	private CheckBox ck_lamp3;

	private CheckBox ck_flash6;

	private ComboBox cb_speed4;

	private ComboBox cb_showmode6;

	private ComboBox cb_showmode4;

	private ComboBox cb_speed6;

	private CheckBox ck_flash4;

	private CheckBox ck_lamp4;

	private ComboBox cb_speed5;

	private ComboBox cb_showmode5;

	private CheckBox ck_lamp5;

	private CheckBox ck_flash5;

	private GroupBox FontsGroup;

	private Button btnUsbSend;

	private ImageList imgList;

	private ToolStripMenuItem Btn_SendAddress;

	private ToolStripButton toolStripButton20;

	private OpenFileDialog ofdFace;

	private Button btnSendAddress;

	private ComboBox cmbAddress;

	private PictureBox pictureBox1;

	private PictureBox pictureBox2;

	private PictureBox pic_Address;

	private PictureBox pictureBox4;

	private PictureBox pictureBox5;

	private Button btn_usb;

	private ToolStripButton toolStripButton21;

	private XmlDocument xmldoc = null;

	public byte[] Picarray = new byte[384]
	{
		15, 0, 48, 192, 64, 32, 80, 160, 169, 80,
		128, 16, 128, 16, 128, 16, 73, 32, 70, 32,
		48, 192, 15, 0, 28, 0, 20, 0, 20, 0,
		55, 240, 224, 16, 0, 240, 0, 16, 0, 240,
		0, 16, 0, 240, 240, 16, 31, 240, 1, 0,
		2, 0, 31, 224, 96, 64, 64, 128, 128, 128,
		128, 128, 128, 64, 64, 32, 64, 16, 39, 32,
		24, 192, 192, 16, 192, 112, 193, 240, 199, 240,
		223, 240, 255, 240, 223, 240, 199, 240, 193, 240,
		192, 112, 192, 16, 0, 0, 63, 192, 32, 64,
		32, 64, 255, 240, 73, 32, 73, 32, 73, 32,
		73, 32, 73, 32, 73, 32, 73, 32, 127, 224,
		0, 0, 0, 0, 255, 224, 192, 96, 160, 160,
		145, 32, 155, 32, 164, 160, 192, 96, 255, 224,
		0, 0, 0, 0, 4, 128, 14, 128, 31, 128,
		63, 128, 127, 192, 255, 224, 127, 192, 113, 192,
		113, 192, 113, 192, 127, 192, 127, 192, 4, 0,
		68, 64, 46, 128, 17, 0, 32, 128, 224, 224,
		32, 128, 17, 0, 46, 128, 68, 64, 4, 0,
		0, 0, 0, 192, 1, 128, 3, 128, 7, 0,
		15, 0, 31, 224, 63, 192, 7, 128, 7, 0,
		14, 0, 12, 0, 24, 0, 14, 0, 49, 128,
		68, 64, 68, 64, 132, 32, 135, 32, 128, 32,
		64, 64, 64, 64, 49, 128, 14, 0, 0, 0,
		127, 224, 128, 16, 128, 16, 182, 208, 182, 208,
		128, 16, 128, 16, 127, 32, 2, 64, 5, 128,
		14, 0, 0, 0, 0, 0, 194, 0, 66, 16,
		66, 16, 42, 160, 39, 32, 18, 64, 24, 192,
		15, 128, 0, 0, 24, 192, 24, 192, 32, 128,
		81, 64, 32, 128, 32, 128, 255, 224, 170, 160,
		255, 224, 255, 224, 145, 32, 160, 160, 192, 96,
		128, 32, 255, 192, 128, 64, 191, 64, 171, 64,
		181, 64, 191, 64, 128, 64, 255, 192, 127, 224,
		127, 224, 63, 240, 0, 0, 63, 192, 64, 32,
		64, 32, 64, 32, 64, 32, 127, 224, 121, 224,
		118, 224, 118, 224, 121, 224, 127, 224, 63, 192,
		49, 128, 123, 192, 238, 224, 196, 96, 192, 96,
		192, 96, 96, 192, 49, 128, 27, 0, 14, 0,
		4, 0, 0, 0
	};

	public byte[] Picarray16 = new byte[512]
	{
		7, 192, 24, 48, 32, 8, 64, 4, 72, 36,
		148, 82, 128, 2, 128, 2, 128, 2, 131, 130,
		68, 68, 67, 132, 32, 8, 24, 48, 7, 192,
		0, 0, 7, 0, 5, 0, 5, 0, 5, 252,
		8, 2, 16, 2, 32, 254, 192, 2, 0, 2,
		0, 254, 0, 2, 0, 2, 0, 254, 224, 2,
		28, 2, 3, 252, 0, 96, 0, 224, 1, 192,
		1, 128, 28, 56, 63, 252, 63, 248, 127, 248,
		127, 248, 127, 248, 127, 248, 63, 252, 63, 254,
		31, 252, 31, 248, 14, 112, 192, 2, 192, 6,
		192, 30, 192, 126, 193, 254, 199, 254, 223, 254,
		255, 254, 223, 254, 199, 254, 193, 254, 192, 126,
		192, 30, 192, 6, 192, 2, 0, 0, 31, 240,
		16, 16, 16, 16, 16, 16, 255, 254, 42, 168,
		42, 168, 42, 168, 42, 168, 42, 168, 42, 168,
		42, 168, 42, 168, 42, 168, 42, 168, 63, 248,
		0, 0, 0, 0, 0, 0, 255, 254, 192, 6,
		160, 10, 144, 18, 136, 34, 140, 98, 146, 146,
		161, 10, 192, 6, 255, 254, 0, 0, 0, 0,
		0, 0, 1, 16, 3, 144, 7, 208, 15, 240,
		31, 240, 63, 248, 127, 252, 255, 254, 63, 248,
		63, 248, 60, 120, 60, 120, 60, 120, 63, 248,
		63, 248, 63, 248, 1, 0, 1, 0, 33, 8,
		19, 144, 12, 96, 8, 32, 16, 16, 240, 30,
		16, 16, 8, 32, 12, 96, 19, 144, 33, 8,
		1, 0, 1, 0, 0, 0, 0, 32, 0, 96,
		0, 192, 1, 192, 3, 128, 7, 128, 15, 0,
		31, 248, 63, 240, 1, 224, 3, 192, 3, 128,
		7, 0, 6, 0, 12, 0, 8, 0, 7, 192,
		24, 48, 33, 8, 65, 4, 65, 4, 129, 2,
		129, 2, 129, 242, 128, 2, 128, 2, 64, 4,
		64, 4, 32, 8, 24, 48, 7, 192, 0, 0,
		0, 0, 127, 252, 128, 2, 128, 2, 128, 2,
		182, 218, 182, 218, 128, 2, 128, 2, 128, 2,
		127, 132, 1, 24, 2, 32, 4, 192, 11, 0,
		28, 0, 192, 0, 64, 128, 64, 128, 32, 130,
		32, 130, 32, 130, 16, 132, 16, 132, 18, 164,
		9, 200, 8, 136, 8, 8, 15, 240, 0, 0,
		24, 24, 24, 24, 16, 16, 40, 40, 16, 16,
		16, 16, 16, 16, 16, 16, 255, 254, 170, 170,
		255, 254, 255, 254, 248, 62, 224, 14, 192, 6,
		192, 6, 128, 2, 128, 2, 0, 0, 0, 0,
		255, 248, 128, 40, 191, 168, 191, 168, 170, 168,
		191, 168, 192, 40, 255, 248, 127, 252, 63, 254,
		31, 255, 0, 0, 0, 0, 0, 0, 15, 240,
		16, 8, 16, 8, 16, 8, 16, 8, 16, 8,
		16, 8, 16, 8, 16, 8, 16, 8, 16, 8,
		16, 8, 31, 248, 30, 120, 30, 120, 15, 240,
		24, 48, 36, 72, 66, 132, 129, 2, 128, 2,
		128, 2, 128, 2, 128, 2, 128, 2, 64, 4,
		32, 8, 16, 16, 8, 32, 4, 64, 2, 128,
		1, 0
	};

	public byte[] Picarray11 = new byte[352]
	{
		14, 0, 49, 128, 64, 64, 81, 64, 170, 160,
		128, 32, 128, 32, 81, 64, 78, 64, 49, 128,
		14, 0, 28, 0, 20, 0, 23, 224, 32, 32,
		192, 224, 0, 32, 0, 224, 0, 32, 0, 224,
		224, 32, 31, 224, 2, 0, 4, 0, 31, 192,
		32, 128, 65, 0, 129, 0, 128, 128, 128, 64,
		64, 32, 39, 64, 24, 128, 192, 32, 192, 224,
		195, 224, 199, 224, 223, 224, 255, 224, 223, 224,
		199, 224, 195, 224, 192, 224, 192, 32, 63, 128,
		32, 128, 255, 224, 85, 64, 85, 64, 85, 64,
		85, 64, 85, 64, 85, 64, 85, 64, 127, 192,
		0, 0, 0, 0, 255, 224, 192, 96, 160, 160,
		145, 32, 170, 160, 196, 96, 255, 224, 0, 0,
		0, 0, 4, 128, 14, 128, 31, 128, 63, 128,
		127, 192, 255, 224, 63, 128, 49, 128, 49, 128,
		49, 128, 63, 128, 4, 0, 68, 64, 46, 128,
		17, 0, 32, 128, 224, 224, 32, 128, 17, 0,
		46, 128, 68, 64, 4, 0, 2, 0, 4, 0,
		12, 0, 24, 0, 56, 0, 127, 128, 7, 0,
		6, 0, 12, 0, 8, 0, 16, 0, 14, 0,
		49, 128, 68, 64, 68, 64, 132, 32, 135, 32,
		128, 32, 64, 64, 64, 64, 49, 128, 14, 0,
		127, 192, 128, 32, 128, 32, 155, 32, 155, 32,
		128, 32, 128, 32, 120, 192, 9, 0, 22, 0,
		56, 0, 196, 0, 68, 32, 68, 64, 85, 64,
		78, 64, 36, 128, 32, 128, 31, 0, 0, 0,
		49, 128, 49, 128, 32, 128, 81, 64, 32, 128,
		32, 128, 32, 128, 255, 224, 255, 224, 241, 224,
		192, 96, 192, 96, 128, 32, 0, 0, 255, 0,
		163, 0, 149, 0, 217, 0, 157, 0, 163, 0,
		255, 0, 127, 128, 31, 224, 0, 0, 31, 0,
		32, 128, 32, 128, 32, 128, 32, 128, 32, 128,
		32, 128, 32, 128, 63, 128, 59, 128, 31, 0,
		49, 128, 74, 64, 132, 32, 128, 32, 128, 32,
		128, 32, 64, 64, 32, 128, 17, 0, 10, 0,
		4, 0
	};

	public byte[] Picarray1 = new byte[112]
	{
		112, 136, 216, 136, 168, 136, 112, 96, 184, 8,
		56, 56, 136, 120, 16, 124, 136, 136, 136, 180,
		72, 136, 152, 184, 248, 184, 152, 136, 112, 80,
		248, 136, 136, 136, 248, 0, 248, 216, 168, 248,
		0, 0, 32, 112, 248, 112, 80, 112, 0, 0,
		32, 32, 216, 32, 32, 0, 16, 48, 96, 248,
		48, 96, 64, 0, 112, 168, 184, 136, 112, 0,
		112, 136, 216, 136, 112, 32, 64, 168, 168, 248,
		168, 112, 80, 0, 80, 80, 248, 168, 248, 216,
		136, 0, 240, 144, 240, 120, 0, 0, 112, 136,
		136, 136, 248, 216, 248, 0, 80, 168, 136, 80,
		32, 0
	};

	private Color[] SpaceColors = new Color[9]
	{
		Color.Orange,
		Color.YellowGreen,
		Color.Salmon,
		Color.Aqua,
		Color.Lime,
		Color.Olive,
		Color.Orange,
		Color.Yellow,
		Color.DeepPink
	};

	private Color CurrentColor = Color.Red;

	private int[] SpeedArray = new int[8] { 10, 15, 20, 25, 30, 35, 40, 45 };

	private string strlang = "";

	private byte[] ModeArray = new byte[9] { 0, 1, 2, 3, 4, 6, 7, 5, 8 };

	private bool IsColor = false;

	private Bitmap CurrentBmp = null;

	private string CurrentSystemlanuage = "";

	private bool[] IsFontBtn = new bool[8];

	private string FixedName = "";

	private List<SerialSendingData> SerialDataList = new List<SerialSendingData>();

	private int CurrentMessageSend;

	private Semaphore DataSemaphore = new Semaphore(0, 20);

	private int CurrentMessageIndex = -1;

	private int CurrentImageHeight = 12;

	private int CurrentPreWidth = 54;

	private Thread sendthread = null;

	private string countryname = null;

	private string TitleText = string.Empty;

	private string CurCardType = string.Empty;

	private ToolStripMenuItem[] MenuItemList;

	private Control[] ControlList;

	private bool Initializing = false;

	private RichTextBox curTextbox = new RichTextBox();

	private string presentWorkFile = string.Empty;

	private string ledFilePath = string.Empty;

	private int selectionStart = 0;

	private int selectionLength = 0;

	private InstalledFontCollection myFont = new InstalledFontCollection();

	private FontFamily[] myFontFamily;

	public byte[] myData11 = new byte[819200];

	public byte[] myData11V = new byte[819200];

	public byte[] myData12 = new byte[819200];

	public byte[] myData12V = new byte[819200];

	public byte[] myData16 = new byte[819200];

	public byte[] myData16V = new byte[819200];

	public byte[] myDataJ11 = new byte[819200];

	public byte[] myDataJ11V = new byte[819200];

	public byte[] myDataJ12 = new byte[819200];

	public byte[] myDataJ12V = new byte[819200];

	public byte[] myDataJ16 = new byte[819200];

	public byte[] myDataJ16V = new byte[819200];

	public byte[] myDataH11 = new byte[819200];

	public byte[] myDataH11V = new byte[819200];

	public byte[] myDataH12 = new byte[819200];

	public byte[] myDataH12V = new byte[819200];

	public byte[] myDataH16 = new byte[819200];

	public byte[] myDataH16V = new byte[819200];

	public byte[] myDataT11 = new byte[819200];

	public byte[] myDataT11V = new byte[819200];

	public byte[] myDataT12 = new byte[819200];

	public byte[] myDataT12V = new byte[819200];

	public byte[] myDataT16 = new byte[819200];

	public byte[] myDataT16V = new byte[819200];

	public byte[] myAsc12 = new byte[8192];

	public byte[] myAsc11 = new byte[819200];

	public byte[] myAsc16 = new byte[8192];

	private byte[] myTem = new byte[200];

	private byte[] mytemp = new byte[200];

	private byte[] myBuf = new byte[128];

	private RTFConverter ColorTextConverter = new RTFConverter();

	private CheckBox[] ck_select = new CheckBox[8];

	private CheckBox[] ck_image = new CheckBox[8];

	private CheckBox[] ck_vFat = new CheckBox[8];

	private RichTextBox[] messageTextBoxes = new RichTextBox[8];

	private ComboBox[] cb_speed = new ComboBox[8];

	private ComboBox[] cb_showmode = new ComboBox[8];

	private CheckBox[] ck_flash = new CheckBox[8];

	private CheckBox[] ck_lamp = new CheckBox[8];

	private Button[] btn_font = new Button[8];

	private SerialPort CurrentPort = null;

	private SendOption CurrentSendOption = SendOption.IgnoreAddress;

	private ushort Address;

	private byte[] FileHead = new byte[10] { 255, 240, 15, 0, 0, 15, 240, 255, 240, 15 };

	private byte[] FileTail = new byte[4] { 255, 0, 0, 255 };

	private byte[] sel = new byte[8];

	public MyUsbClasscs MyUsbs;

	private dlgClearObjectItem ClearUsbPortItems;

	private dlgAddObjectItem AddUsbPortItems;

	private dlgSelectObjectItem SelectUsbPortItems;

	private dlgOpenDevicePort OpenUsbPort;

	private dlgCloseDevicePort CloseUsbPort;

	public MyUsbDevice CurDevice;

	private byte bTipSendAddress = 3;

	private byte SecurityCode;

	public TcpClient Client;

	public List<byte> SendBuff;

	public byte[] NetRecvBuff = new byte[1500];

	private NetworkInterface[] nif;

	private string FirstRunDay;

	private bool EnSendAddress = false;

	public string Version = "150702";

	private Thread usbsendthread = null;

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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BmpBadge.MainForm));
		this.MessageGropup = new System.Windows.Forms.GroupBox();
		this.hImageScorll = new System.Windows.Forms.HScrollBar();
		this.BmpPixelShower = new global::TxtBmpImageShower.TxtBmpImageShower();
		this.lb_brightness = new System.Windows.Forms.Label();
		this.cb_Brightness = new System.Windows.Forms.ComboBox();
		this.MovingTimer = new System.Windows.Forms.Timer(this.components);
		this.cb_addr = new System.Windows.Forms.ComboBox();
		this.pg_SendProcess = new System.Windows.Forms.ProgressBar();
		this.lb_port = new System.Windows.Forms.Label();
		this.cb_SerialPortName = new System.Windows.Forms.ComboBox();
		this.Btn_Exit = new System.Windows.Forms.Button();
		this.Btn_Send = new System.Windows.Forms.Button();
		this.Usage = new System.Windows.Forms.Label();
		this.menuStrip1 = new System.Windows.Forms.MenuStrip();
		this.Btn_File = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_New = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_Open = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_Save = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_Saveas = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_Quit = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_Config = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_Option = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_Lan = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_Send_Menu = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_IgnAddr = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_WrAddr = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_SendAddr = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_SendAddress = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_Skin = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_Original = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_Help = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_About = new System.Windows.Forms.ToolStripMenuItem();
		this.Btn_HelpDoc = new System.Windows.Forms.ToolStripMenuItem();
		this.panel1 = new System.Windows.Forms.Panel();
		this.toolStrip1 = new System.Windows.Forms.ToolStrip();
		this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton6 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton7 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton8 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton9 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton10 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton11 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton12 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton13 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton14 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton15 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton16 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton17 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton18 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton19 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton20 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton21 = new System.Windows.Forms.ToolStripButton();
		this.txt_message7 = new System.Windows.Forms.RichTextBox();
		this.txt_message6 = new System.Windows.Forms.RichTextBox();
		this.txt_message5 = new System.Windows.Forms.RichTextBox();
		this.txt_message4 = new System.Windows.Forms.RichTextBox();
		this.txt_message3 = new System.Windows.Forms.RichTextBox();
		this.txt_message2 = new System.Windows.Forms.RichTextBox();
		this.txt_message1 = new System.Windows.Forms.RichTextBox();
		this.txt_message0 = new System.Windows.Forms.RichTextBox();
		this.lb_message = new System.Windows.Forms.Label();
		this.ck_vFat7 = new System.Windows.Forms.CheckBox();
		this.ck_select7 = new System.Windows.Forms.CheckBox();
		this.ck_vFat6 = new System.Windows.Forms.CheckBox();
		this.ck_select6 = new System.Windows.Forms.CheckBox();
		this.ck_vFat5 = new System.Windows.Forms.CheckBox();
		this.ck_select5 = new System.Windows.Forms.CheckBox();
		this.ck_vFatl4 = new System.Windows.Forms.CheckBox();
		this.ck_select4 = new System.Windows.Forms.CheckBox();
		this.ck_vFat3 = new System.Windows.Forms.CheckBox();
		this.ck_select3 = new System.Windows.Forms.CheckBox();
		this.ck_vFat2 = new System.Windows.Forms.CheckBox();
		this.ck_select2 = new System.Windows.Forms.CheckBox();
		this.ck_vFat1 = new System.Windows.Forms.CheckBox();
		this.ck_select1 = new System.Windows.Forms.CheckBox();
		this.ck_vFat0 = new System.Windows.Forms.CheckBox();
		this.ck_select0 = new System.Windows.Forms.CheckBox();
		this.lb_fall = new System.Windows.Forms.Label();
		this.lb_select = new System.Windows.Forms.Label();
		this.rb_manual = new System.Windows.Forms.RadioButton();
		this.rb_auto = new System.Windows.Forms.RadioButton();
		this.btn_font_yes = new System.Windows.Forms.Button();
		this.Btn_Preview = new System.Windows.Forms.Button();
		this.Btn_ClearImage = new System.Windows.Forms.Button();
		this.tb_Adjust = new System.Windows.Forms.TextBox();
		this.cb_FontName = new System.Windows.Forms.ComboBox();
		this.Btn_Down = new System.Windows.Forms.Button();
		this.Btn_Up = new System.Windows.Forms.Button();
		this.ck_Italic = new System.Windows.Forms.CheckBox();
		this.ck_Bold = new System.Windows.Forms.CheckBox();
		this.Btn_LoadPic = new System.Windows.Forms.Button();
		this.Btn_SavePic = new System.Windows.Forms.Button();
		this.cb_FontSize = new System.Windows.Forms.ComboBox();
		this.size = new System.Windows.Forms.Label();
		this.TopOff = new System.Windows.Forms.Label();
		this.Btn_UpPasteText = new System.Windows.Forms.Button();
		this.font = new System.Windows.Forms.Label();
		this.btn_font_no = new System.Windows.Forms.Button();
		this.lb_Document = new System.Windows.Forms.Label();
		this.lb_Used = new System.Windows.Forms.Label();
		this.lb_filepath = new System.Windows.Forms.Label();
		this.skinEngine1 = new Sunisoft.IrisSkin.SkinEngine(this);
		this.rb_red = new System.Windows.Forms.RadioButton();
		this.rb_green = new System.Windows.Forms.RadioButton();
		this.rb_blue = new System.Windows.Forms.RadioButton();
		this.rb_rg = new System.Windows.Forms.RadioButton();
		this.rb_rb = new System.Windows.Forms.RadioButton();
		this.rb_gb = new System.Windows.Forms.RadioButton();
		this.rb_white = new System.Windows.Forms.RadioButton();
		this.panel3 = new System.Windows.Forms.Panel();
		this.pictureBox4 = new System.Windows.Forms.PictureBox();
		this.btn_usb = new System.Windows.Forms.Button();
		this.pictureBox2 = new System.Windows.Forms.PictureBox();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.btnUsbSend = new System.Windows.Forms.Button();
		this.pb_SpaceUsed = new System.Windows.Forms.PictureBox();
		this.pic_Address = new System.Windows.Forms.PictureBox();
		this.cmbAddress = new System.Windows.Forms.ComboBox();
		this.btnSendAddress = new System.Windows.Forms.Button();
		this.TextGroup = new System.Windows.Forms.GroupBox();
		this.ParametersGroup = new System.Windows.Forms.GroupBox();
		this.btn_font2 = new System.Windows.Forms.Button();
		this.btn_font1 = new System.Windows.Forms.Button();
		this.btn_font0 = new System.Windows.Forms.Button();
		this.lb_font = new System.Windows.Forms.Label();
		this.btn_font7 = new System.Windows.Forms.Button();
		this.lb_showmode = new System.Windows.Forms.Label();
		this.lb_speed = new System.Windows.Forms.Label();
		this.btn_font6 = new System.Windows.Forms.Button();
		this.lb_flash = new System.Windows.Forms.Label();
		this.btn_font5 = new System.Windows.Forms.Button();
		this.lb_lamp = new System.Windows.Forms.Label();
		this.btn_font4 = new System.Windows.Forms.Button();
		this.cb_speed0 = new System.Windows.Forms.ComboBox();
		this.btn_font3 = new System.Windows.Forms.Button();
		this.cb_showmode0 = new System.Windows.Forms.ComboBox();
		this.ck_flash0 = new System.Windows.Forms.CheckBox();
		this.ck_lamp0 = new System.Windows.Forms.CheckBox();
		this.cb_speed1 = new System.Windows.Forms.ComboBox();
		this.cb_showmode1 = new System.Windows.Forms.ComboBox();
		this.ck_flash1 = new System.Windows.Forms.CheckBox();
		this.ck_lamp1 = new System.Windows.Forms.CheckBox();
		this.ck_lamp7 = new System.Windows.Forms.CheckBox();
		this.cb_speed2 = new System.Windows.Forms.ComboBox();
		this.ck_flash7 = new System.Windows.Forms.CheckBox();
		this.cb_showmode2 = new System.Windows.Forms.ComboBox();
		this.cb_showmode7 = new System.Windows.Forms.ComboBox();
		this.ck_flash2 = new System.Windows.Forms.CheckBox();
		this.cb_speed7 = new System.Windows.Forms.ComboBox();
		this.ck_lamp2 = new System.Windows.Forms.CheckBox();
		this.cb_speed3 = new System.Windows.Forms.ComboBox();
		this.cb_showmode3 = new System.Windows.Forms.ComboBox();
		this.ck_flash3 = new System.Windows.Forms.CheckBox();
		this.ck_lamp6 = new System.Windows.Forms.CheckBox();
		this.ck_lamp3 = new System.Windows.Forms.CheckBox();
		this.ck_flash6 = new System.Windows.Forms.CheckBox();
		this.cb_speed4 = new System.Windows.Forms.ComboBox();
		this.cb_showmode6 = new System.Windows.Forms.ComboBox();
		this.cb_showmode4 = new System.Windows.Forms.ComboBox();
		this.cb_speed6 = new System.Windows.Forms.ComboBox();
		this.ck_flash4 = new System.Windows.Forms.CheckBox();
		this.ck_lamp4 = new System.Windows.Forms.CheckBox();
		this.cb_speed5 = new System.Windows.Forms.ComboBox();
		this.cb_showmode5 = new System.Windows.Forms.ComboBox();
		this.ck_lamp5 = new System.Windows.Forms.CheckBox();
		this.ck_flash5 = new System.Windows.Forms.CheckBox();
		this.FontsGroup = new System.Windows.Forms.GroupBox();
		this.imgList = new System.Windows.Forms.ImageList(this.components);
		this.ofdFace = new System.Windows.Forms.OpenFileDialog();
		this.Btn_W = new System.Windows.Forms.Button();
		this.Btn_GB = new System.Windows.Forms.Button();
		this.Btn_RB = new System.Windows.Forms.Button();
		this.Btn_RG = new System.Windows.Forms.Button();
		this.Btn_B = new System.Windows.Forms.Button();
		this.Btn_G = new System.Windows.Forms.Button();
		this.Btn_R = new System.Windows.Forms.Button();
		this.pictureBox5 = new System.Windows.Forms.PictureBox();
		this.MessageGropup.SuspendLayout();
		this.menuStrip1.SuspendLayout();
		this.panel1.SuspendLayout();
		this.toolStrip1.SuspendLayout();
		this.panel3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pb_SpaceUsed).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pic_Address).BeginInit();
		this.TextGroup.SuspendLayout();
		this.ParametersGroup.SuspendLayout();
		this.FontsGroup.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).BeginInit();
		base.SuspendLayout();
		this.MessageGropup.Controls.Add(this.hImageScorll);
		this.MessageGropup.Controls.Add(this.BmpPixelShower);
		this.MessageGropup.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.MessageGropup.Font = new System.Drawing.Font("新宋体", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.MessageGropup.Location = new System.Drawing.Point(26, 118);
		this.MessageGropup.Margin = new System.Windows.Forms.Padding(8);
		this.MessageGropup.Name = "MessageGropup";
		this.MessageGropup.Padding = new System.Windows.Forms.Padding(8);
		this.MessageGropup.Size = new System.Drawing.Size(1336, 280);
		this.MessageGropup.TabIndex = 4;
		this.MessageGropup.TabStop = false;
		this.MessageGropup.Text = "Message Preview";
		this.hImageScorll.LargeChange = 90;
		this.hImageScorll.Location = new System.Drawing.Point(40, 240);
		this.hImageScorll.Maximum = 4095;
		this.hImageScorll.Name = "hImageScorll";
		this.hImageScorll.Size = new System.Drawing.Size(1274, 16);
		this.hImageScorll.TabIndex = 1;
		this.hImageScorll.ValueChanged += new System.EventHandler(hImageScorll_ValueChanged);
		this.BmpPixelShower.BlockHeight = 12;
		this.BmpPixelShower.BlockWidth = 512;
		this.BmpPixelShower.ColorIndex = 0;
		this.BmpPixelShower.Location = new System.Drawing.Point(26, 30);
		this.BmpPixelShower.Margin = new System.Windows.Forms.Padding(16);
		this.BmpPixelShower.MaxLen = 0;
		this.BmpPixelShower.Name = "BmpPixelShower";
		this.BmpPixelShower.PreviewLength = 40;
		this.BmpPixelShower.ShowGrid = true;
		this.BmpPixelShower.Size = new System.Drawing.Size(1294, 210);
		this.BmpPixelShower.TabIndex = 0;
		this.lb_brightness.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_brightness.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lb_brightness.Location = new System.Drawing.Point(646, 40);
		this.lb_brightness.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
		this.lb_brightness.Name = "lb_brightness";
		this.lb_brightness.Size = new System.Drawing.Size(178, 40);
		this.lb_brightness.TabIndex = 6;
		this.lb_brightness.Text = "Brightness:";
		this.lb_brightness.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lb_brightness.Visible = false;
		this.cb_Brightness.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_Brightness.FormattingEnabled = true;
		this.cb_Brightness.Items.AddRange(new object[4] { "100%", "75%", "50%", "25%" });
		this.cb_Brightness.Location = new System.Drawing.Point(328, 3);
		this.cb_Brightness.Margin = new System.Windows.Forms.Padding(6);
		this.cb_Brightness.Name = "cb_Brightness";
		this.cb_Brightness.Size = new System.Drawing.Size(118, 36);
		this.cb_Brightness.TabIndex = 9;
		this.cb_Brightness.SelectedIndexChanged += new System.EventHandler(cb_Brightness_SelectedIndexChanged);
		this.MovingTimer.Tick += new System.EventHandler(MovingTimer_Tick);
		this.cb_addr.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 2);
		this.cb_addr.FormatString = "N0";
		this.cb_addr.FormattingEnabled = true;
		this.cb_addr.Location = new System.Drawing.Point(990, 42);
		this.cb_addr.Margin = new System.Windows.Forms.Padding(6);
		this.cb_addr.Name = "cb_addr";
		this.cb_addr.Size = new System.Drawing.Size(86, 39);
		this.cb_addr.TabIndex = 11;
		this.cb_addr.Text = "0";
		this.cb_addr.Visible = false;
		this.pg_SendProcess.Location = new System.Drawing.Point(462, 3);
		this.pg_SendProcess.Margin = new System.Windows.Forms.Padding(6);
		this.pg_SendProcess.Maximum = 55;
		this.pg_SendProcess.Name = "pg_SendProcess";
		this.pg_SendProcess.Size = new System.Drawing.Size(558, 45);
		this.pg_SendProcess.TabIndex = 10;
		this.lb_port.AutoSize = true;
		this.lb_port.Location = new System.Drawing.Point(893, 61);
		this.lb_port.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
		this.lb_port.Name = "lb_port";
		this.lb_port.Size = new System.Drawing.Size(82, 28);
		this.lb_port.TabIndex = 6;
		this.lb_port.Text = "Port:";
		this.lb_port.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lb_port.Visible = false;
		this.cb_SerialPortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_SerialPortName.FormattingEnabled = true;
		this.cb_SerialPortName.Location = new System.Drawing.Point(90, 3);
		this.cb_SerialPortName.Margin = new System.Windows.Forms.Padding(6);
		this.cb_SerialPortName.Name = "cb_SerialPortName";
		this.cb_SerialPortName.Size = new System.Drawing.Size(162, 36);
		this.cb_SerialPortName.TabIndex = 9;
		this.Btn_Exit.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Btn_Exit.Location = new System.Drawing.Point(1314, 2);
		this.Btn_Exit.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_Exit.Name = "Btn_Exit";
		this.Btn_Exit.Size = new System.Drawing.Size(128, 45);
		this.Btn_Exit.TabIndex = 8;
		this.Btn_Exit.Text = "Exit";
		this.Btn_Exit.UseVisualStyleBackColor = true;
		this.Btn_Exit.Click += new System.EventHandler(Btn_Exit_Click);
		this.Btn_Send.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Btn_Send.Location = new System.Drawing.Point(826, 38);
		this.Btn_Send.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_Send.Name = "Btn_Send";
		this.Btn_Send.Size = new System.Drawing.Size(131, 45);
		this.Btn_Send.TabIndex = 8;
		this.Btn_Send.Tag = "1";
		this.Btn_Send.Text = "Send";
		this.Btn_Send.UseVisualStyleBackColor = true;
		this.Btn_Send.Visible = false;
		this.Btn_Send.Click += new System.EventHandler(Btn_Send_Click);
		this.Usage.Font = new System.Drawing.Font("宋体", 9f);
		this.Usage.Location = new System.Drawing.Point(90, 51);
		this.Usage.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
		this.Usage.Name = "Usage";
		this.Usage.Size = new System.Drawing.Size(166, 45);
		this.Usage.TabIndex = 14;
		this.Usage.Text = "1U/8192F";
		this.Usage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.menuStrip1.BackColor = System.Drawing.Color.Transparent;
		this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.Btn_File, this.Btn_Config, this.Btn_Send_Menu, this.Btn_Skin, this.Btn_Help });
		this.menuStrip1.Location = new System.Drawing.Point(0, 0);
		this.menuStrip1.Name = "menuStrip1";
		this.menuStrip1.Padding = new System.Windows.Forms.Padding(13, 3, 0, 3);
		this.menuStrip1.Size = new System.Drawing.Size(1503, 34);
		this.menuStrip1.TabIndex = 15;
		this.menuStrip1.Text = "menuStrip1";
		this.Btn_File.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.Btn_New, this.Btn_Open, this.Btn_Save, this.Btn_Saveas, this.Btn_Quit });
		this.Btn_File.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.Btn_File.Name = "Btn_File";
		this.Btn_File.ShortcutKeys = System.Windows.Forms.Keys.F | System.Windows.Forms.Keys.Alt;
		this.Btn_File.Size = new System.Drawing.Size(106, 28);
		this.Btn_File.Text = "File(&F)";
		this.Btn_New.Name = "Btn_New";
		this.Btn_New.ShortcutKeys = System.Windows.Forms.Keys.N | System.Windows.Forms.Keys.Control;
		this.Btn_New.Size = new System.Drawing.Size(246, 28);
		this.Btn_New.Text = "New(&N)";
		this.Btn_New.Click += new System.EventHandler(Btn_New_Click);
		this.Btn_Open.Name = "Btn_Open";
		this.Btn_Open.ShortcutKeys = System.Windows.Forms.Keys.O | System.Windows.Forms.Keys.Alt;
		this.Btn_Open.Size = new System.Drawing.Size(246, 28);
		this.Btn_Open.Text = "Open(&O)";
		this.Btn_Open.Click += new System.EventHandler(Btn_Open_Click);
		this.Btn_Save.Name = "Btn_Save";
		this.Btn_Save.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
		this.Btn_Save.Size = new System.Drawing.Size(246, 28);
		this.Btn_Save.Text = "Save(&S)";
		this.Btn_Save.Click += new System.EventHandler(Btn_Save_Click);
		this.Btn_Saveas.Name = "Btn_Saveas";
		this.Btn_Saveas.Size = new System.Drawing.Size(246, 28);
		this.Btn_Saveas.Text = "Save As";
		this.Btn_Saveas.Click += new System.EventHandler(Btn_Saveas_Click);
		this.Btn_Quit.Name = "Btn_Quit";
		this.Btn_Quit.ShortcutKeys = System.Windows.Forms.Keys.E | System.Windows.Forms.Keys.Alt;
		this.Btn_Quit.Size = new System.Drawing.Size(246, 28);
		this.Btn_Quit.Text = "Exit(&E)";
		this.Btn_Quit.Click += new System.EventHandler(Btn_Quit_Click);
		this.Btn_Config.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.Btn_Option, this.Btn_Lan });
		this.Btn_Config.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.Btn_Config.Name = "Btn_Config";
		this.Btn_Config.Size = new System.Drawing.Size(142, 28);
		this.Btn_Config.Text = "Config(&C)]";
		this.Btn_Config.Click += new System.EventHandler(Btn_Config_Click);
		this.Btn_Option.Name = "Btn_Option";
		this.Btn_Option.Size = new System.Drawing.Size(212, 28);
		this.Btn_Option.Text = "Option";
		this.Btn_Option.Click += new System.EventHandler(optionToolStripMenuItem_Click);
		this.Btn_Lan.Name = "Btn_Lan";
		this.Btn_Lan.Size = new System.Drawing.Size(212, 28);
		this.Btn_Lan.Text = "Language(&U)";
		this.Btn_Lan.Click += new System.EventHandler(Btn_Lan_Click);
		this.Btn_Send_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.Btn_IgnAddr, this.Btn_WrAddr, this.Btn_SendAddr, this.Btn_SendAddress });
		this.Btn_Send_Menu.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.Btn_Send_Menu.Name = "Btn_Send_Menu";
		this.Btn_Send_Menu.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Alt;
		this.Btn_Send_Menu.Size = new System.Drawing.Size(106, 28);
		this.Btn_Send_Menu.Text = "Send(&S)";
		this.Btn_Send_Menu.Visible = false;
		this.Btn_IgnAddr.Name = "Btn_IgnAddr";
		this.Btn_IgnAddr.Size = new System.Drawing.Size(224, 28);
		this.Btn_IgnAddr.Tag = "1";
		this.Btn_IgnAddr.Text = "忽略地址发送";
		this.Btn_IgnAddr.Click += new System.EventHandler(Btn_IgnAddr_Click);
		this.Btn_WrAddr.Name = "Btn_WrAddr";
		this.Btn_WrAddr.Size = new System.Drawing.Size(224, 28);
		this.Btn_WrAddr.Tag = "2";
		this.Btn_WrAddr.Text = "写地址";
		this.Btn_WrAddr.Click += new System.EventHandler(Btn_WrAddr_Click);
		this.Btn_SendAddr.Name = "Btn_SendAddr";
		this.Btn_SendAddr.Size = new System.Drawing.Size(224, 28);
		this.Btn_SendAddr.Tag = "3";
		this.Btn_SendAddr.Text = "按地址发送";
		this.Btn_SendAddr.Click += new System.EventHandler(Btn_SendAddr_Click);
		this.Btn_SendAddress.Name = "Btn_SendAddress";
		this.Btn_SendAddress.Size = new System.Drawing.Size(224, 28);
		this.Btn_SendAddress.Text = "发送地址";
		this.Btn_SendAddress.Click += new System.EventHandler(Btn_SendAddress_Click);
		this.Btn_Skin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.Btn_Original });
		this.Btn_Skin.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.Btn_Skin.Name = "Btn_Skin";
		this.Btn_Skin.ShortcutKeys = System.Windows.Forms.Keys.K | System.Windows.Forms.Keys.Alt;
		this.Btn_Skin.Size = new System.Drawing.Size(106, 28);
		this.Btn_Skin.Text = "Skin(&K)";
		this.Btn_Skin.Click += new System.EventHandler(Btn_Skin_Click);
		this.Btn_Original.Name = "Btn_Original";
		this.Btn_Original.Size = new System.Drawing.Size(176, 28);
		this.Btn_Original.Text = "Original";
		this.Btn_Original.Click += new System.EventHandler(Btn_Original_Click);
		this.Btn_Help.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.Btn_About, this.Btn_HelpDoc });
		this.Btn_Help.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.Btn_Help.Name = "Btn_Help";
		this.Btn_Help.Size = new System.Drawing.Size(106, 28);
		this.Btn_Help.Text = "Help(&H)";
		this.Btn_About.Name = "Btn_About";
		this.Btn_About.Size = new System.Drawing.Size(176, 28);
		this.Btn_About.Text = "About";
		this.Btn_About.Click += new System.EventHandler(Btn_About_Click);
		this.Btn_HelpDoc.Name = "Btn_HelpDoc";
		this.Btn_HelpDoc.Size = new System.Drawing.Size(176, 28);
		this.Btn_HelpDoc.Text = "帮助文档";
		this.Btn_HelpDoc.Click += new System.EventHandler(Btn_HelpDoc_Click);
		this.panel1.AccessibleRole = System.Windows.Forms.AccessibleRole.MenuBar;
		this.panel1.Controls.Add(this.toolStrip1);
		this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
		this.panel1.Location = new System.Drawing.Point(0, 34);
		this.panel1.Margin = new System.Windows.Forms.Padding(6);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(1503, 64);
		this.panel1.TabIndex = 16;
		this.toolStrip1.BackColor = System.Drawing.Color.Transparent;
		this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.toolStrip1.GripMargin = new System.Windows.Forms.Padding(0);
		this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
		this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[22]
		{
			this.toolStripButton1, this.toolStripButton2, this.toolStripButton3, this.toolStripSeparator1, this.toolStripButton4, this.toolStripButton5, this.toolStripButton6, this.toolStripButton7, this.toolStripButton8, this.toolStripButton9,
			this.toolStripButton10, this.toolStripButton11, this.toolStripButton12, this.toolStripButton13, this.toolStripButton14, this.toolStripButton15, this.toolStripButton16, this.toolStripButton17, this.toolStripButton18, this.toolStripButton19,
			this.toolStripButton20, this.toolStripButton21
		});
		this.toolStrip1.Location = new System.Drawing.Point(0, 0);
		this.toolStrip1.Name = "toolStrip1";
		this.toolStrip1.Padding = new System.Windows.Forms.Padding(0);
		this.toolStrip1.Size = new System.Drawing.Size(1503, 64);
		this.toolStrip1.TabIndex = 0;
		this.toolStrip1.Tag = "18";
		this.toolStrip1.Text = "toolStrip1";
		this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton1.Image = (System.Drawing.Image)resources.GetObject("toolStripButton1.Image");
		this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton1.Name = "toolStripButton1";
		this.toolStripButton1.Size = new System.Drawing.Size(36, 61);
		this.toolStripButton1.Text = "toolStripButton1";
		this.toolStripButton1.Click += new System.EventHandler(Btn_New_Click);
		this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton2.Image = (System.Drawing.Image)resources.GetObject("toolStripButton2.Image");
		this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton2.Name = "toolStripButton2";
		this.toolStripButton2.Size = new System.Drawing.Size(36, 61);
		this.toolStripButton2.Text = "toolStripButton2";
		this.toolStripButton2.Click += new System.EventHandler(Btn_Open_Click);
		this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton3.Image = (System.Drawing.Image)resources.GetObject("toolStripButton3.Image");
		this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton3.Name = "toolStripButton3";
		this.toolStripButton3.Size = new System.Drawing.Size(36, 61);
		this.toolStripButton3.Text = "toolStripButton3";
		this.toolStripButton3.Click += new System.EventHandler(Btn_Save_Click);
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(6, 64);
		this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton4.Image = (System.Drawing.Image)resources.GetObject("toolStripButton4.Image");
		this.toolStripButton4.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.White;
		this.toolStripButton4.Name = "toolStripButton4";
		this.toolStripButton4.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton4.Tag = "0";
		this.toolStripButton4.Text = "toolStripButton4";
		this.toolStripButton4.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton5.Image = (System.Drawing.Image)resources.GetObject("toolStripButton5.Image");
		this.toolStripButton5.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.White;
		this.toolStripButton5.Name = "toolStripButton5";
		this.toolStripButton5.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton5.Tag = "1";
		this.toolStripButton5.Text = "toolStripButton5";
		this.toolStripButton5.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton6.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton6.Image = (System.Drawing.Image)resources.GetObject("toolStripButton6.Image");
		this.toolStripButton6.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton6.ImageTransparentColor = System.Drawing.Color.White;
		this.toolStripButton6.Name = "toolStripButton6";
		this.toolStripButton6.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton6.Tag = "2";
		this.toolStripButton6.Text = "toolStripButton6";
		this.toolStripButton6.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton7.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton7.Image = (System.Drawing.Image)resources.GetObject("toolStripButton7.Image");
		this.toolStripButton7.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton7.ImageTransparentColor = System.Drawing.Color.White;
		this.toolStripButton7.Name = "toolStripButton7";
		this.toolStripButton7.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton7.Tag = "3";
		this.toolStripButton7.Text = "toolStripButton7";
		this.toolStripButton7.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton8.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton8.Image = (System.Drawing.Image)resources.GetObject("toolStripButton8.Image");
		this.toolStripButton8.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton8.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton8.Name = "toolStripButton8";
		this.toolStripButton8.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton8.Tag = "4";
		this.toolStripButton8.Text = "toolStripButton8";
		this.toolStripButton8.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton9.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton9.Image = (System.Drawing.Image)resources.GetObject("toolStripButton9.Image");
		this.toolStripButton9.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton9.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton9.Name = "toolStripButton9";
		this.toolStripButton9.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton9.Tag = "5";
		this.toolStripButton9.Text = "toolStripButton9";
		this.toolStripButton9.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton10.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton10.Image = (System.Drawing.Image)resources.GetObject("toolStripButton10.Image");
		this.toolStripButton10.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton10.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton10.Name = "toolStripButton10";
		this.toolStripButton10.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton10.Tag = "6";
		this.toolStripButton10.Text = "toolStripButton10";
		this.toolStripButton10.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton11.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton11.Image = (System.Drawing.Image)resources.GetObject("toolStripButton11.Image");
		this.toolStripButton11.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton11.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton11.Name = "toolStripButton11";
		this.toolStripButton11.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton11.Tag = "7";
		this.toolStripButton11.Text = "toolStripButton11";
		this.toolStripButton11.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton12.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton12.Image = (System.Drawing.Image)resources.GetObject("toolStripButton12.Image");
		this.toolStripButton12.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton12.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton12.Name = "toolStripButton12";
		this.toolStripButton12.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton12.Tag = "8";
		this.toolStripButton12.Text = "toolStripButton12";
		this.toolStripButton12.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton13.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton13.Image = (System.Drawing.Image)resources.GetObject("toolStripButton13.Image");
		this.toolStripButton13.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton13.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton13.Name = "toolStripButton13";
		this.toolStripButton13.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton13.Tag = "9";
		this.toolStripButton13.Text = "toolStripButton13";
		this.toolStripButton13.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton14.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton14.Image = (System.Drawing.Image)resources.GetObject("toolStripButton14.Image");
		this.toolStripButton14.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton14.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton14.Name = "toolStripButton14";
		this.toolStripButton14.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton14.Tag = "a";
		this.toolStripButton14.Text = "toolStripButton14";
		this.toolStripButton14.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton15.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton15.Image = (System.Drawing.Image)resources.GetObject("toolStripButton15.Image");
		this.toolStripButton15.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton15.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton15.Name = "toolStripButton15";
		this.toolStripButton15.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton15.Tag = "b";
		this.toolStripButton15.Text = "toolStripButton15";
		this.toolStripButton15.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton16.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton16.Image = (System.Drawing.Image)resources.GetObject("toolStripButton16.Image");
		this.toolStripButton16.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton16.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton16.Name = "toolStripButton16";
		this.toolStripButton16.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton16.Tag = "c";
		this.toolStripButton16.Text = "toolStripButton16";
		this.toolStripButton16.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton17.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton17.Image = (System.Drawing.Image)resources.GetObject("toolStripButton17.Image");
		this.toolStripButton17.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton17.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton17.Name = "toolStripButton17";
		this.toolStripButton17.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton17.Tag = "d";
		this.toolStripButton17.Text = "toolStripButton17";
		this.toolStripButton17.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton18.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton18.Image = (System.Drawing.Image)resources.GetObject("toolStripButton18.Image");
		this.toolStripButton18.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton18.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton18.Name = "toolStripButton18";
		this.toolStripButton18.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton18.Tag = "e";
		this.toolStripButton18.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton19.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton19.Image = (System.Drawing.Image)resources.GetObject("toolStripButton19.Image");
		this.toolStripButton19.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripButton19.ImageTransparentColor = System.Drawing.Color.Transparent;
		this.toolStripButton19.Name = "toolStripButton19";
		this.toolStripButton19.Size = new System.Drawing.Size(28, 61);
		this.toolStripButton19.Tag = "f";
		this.toolStripButton19.Click += new System.EventHandler(toolStripButton_Click);
		this.toolStripButton20.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton20.Image = BmpBadge.Properties.Resources.Animation;
		this.toolStripButton20.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton20.Name = "toolStripButton20";
		this.toolStripButton20.Size = new System.Drawing.Size(36, 61);
		this.toolStripButton20.Text = "toolStripButton20";
		this.toolStripButton20.Visible = false;
		this.toolStripButton21.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolStripButton21.Image = (System.Drawing.Image)resources.GetObject("toolStripButton21.Image");
		this.toolStripButton21.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton21.Name = "toolStripButton21";
		this.toolStripButton21.Size = new System.Drawing.Size(36, 61);
		this.toolStripButton21.Text = "toolStripButton21";
		this.txt_message7.BackColor = System.Drawing.Color.White;
		this.txt_message7.Font = new System.Drawing.Font("宋体", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txt_message7.ForeColor = System.Drawing.Color.Black;
		this.txt_message7.Location = new System.Drawing.Point(182, 413);
		this.txt_message7.Margin = new System.Windows.Forms.Padding(6);
		this.txt_message7.MaxLength = 512;
		this.txt_message7.Multiline = false;
		this.txt_message7.Name = "txt_message7";
		this.txt_message7.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
		this.txt_message7.Size = new System.Drawing.Size(662, 46);
		this.txt_message7.TabIndex = 91;
		this.txt_message7.Text = "";
		this.txt_message6.BackColor = System.Drawing.Color.White;
		this.txt_message6.Font = new System.Drawing.Font("宋体", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txt_message6.ForeColor = System.Drawing.Color.Black;
		this.txt_message6.Location = new System.Drawing.Point(182, 362);
		this.txt_message6.Margin = new System.Windows.Forms.Padding(6);
		this.txt_message6.MaxLength = 512;
		this.txt_message6.Multiline = false;
		this.txt_message6.Name = "txt_message6";
		this.txt_message6.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
		this.txt_message6.Size = new System.Drawing.Size(662, 46);
		this.txt_message6.TabIndex = 90;
		this.txt_message6.Text = "";
		this.txt_message5.BackColor = System.Drawing.Color.White;
		this.txt_message5.Font = new System.Drawing.Font("宋体", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txt_message5.ForeColor = System.Drawing.Color.Black;
		this.txt_message5.Location = new System.Drawing.Point(182, 310);
		this.txt_message5.Margin = new System.Windows.Forms.Padding(6);
		this.txt_message5.MaxLength = 512;
		this.txt_message5.Multiline = false;
		this.txt_message5.Name = "txt_message5";
		this.txt_message5.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
		this.txt_message5.Size = new System.Drawing.Size(662, 46);
		this.txt_message5.TabIndex = 89;
		this.txt_message5.Text = "";
		this.txt_message4.BackColor = System.Drawing.Color.White;
		this.txt_message4.Font = new System.Drawing.Font("宋体", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txt_message4.ForeColor = System.Drawing.Color.Black;
		this.txt_message4.Location = new System.Drawing.Point(182, 261);
		this.txt_message4.Margin = new System.Windows.Forms.Padding(6);
		this.txt_message4.MaxLength = 512;
		this.txt_message4.Multiline = false;
		this.txt_message4.Name = "txt_message4";
		this.txt_message4.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
		this.txt_message4.Size = new System.Drawing.Size(662, 46);
		this.txt_message4.TabIndex = 88;
		this.txt_message4.Text = "";
		this.txt_message3.BackColor = System.Drawing.Color.White;
		this.txt_message3.Font = new System.Drawing.Font("宋体", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txt_message3.ForeColor = System.Drawing.Color.Black;
		this.txt_message3.Location = new System.Drawing.Point(182, 211);
		this.txt_message3.Margin = new System.Windows.Forms.Padding(6);
		this.txt_message3.MaxLength = 512;
		this.txt_message3.Multiline = false;
		this.txt_message3.Name = "txt_message3";
		this.txt_message3.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
		this.txt_message3.Size = new System.Drawing.Size(662, 46);
		this.txt_message3.TabIndex = 87;
		this.txt_message3.Text = "";
		this.txt_message2.BackColor = System.Drawing.Color.White;
		this.txt_message2.Font = new System.Drawing.Font("宋体", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txt_message2.ForeColor = System.Drawing.Color.Black;
		this.txt_message2.Location = new System.Drawing.Point(182, 160);
		this.txt_message2.Margin = new System.Windows.Forms.Padding(6);
		this.txt_message2.MaxLength = 512;
		this.txt_message2.Multiline = false;
		this.txt_message2.Name = "txt_message2";
		this.txt_message2.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
		this.txt_message2.Size = new System.Drawing.Size(662, 46);
		this.txt_message2.TabIndex = 86;
		this.txt_message2.Text = "";
		this.txt_message1.BackColor = System.Drawing.Color.White;
		this.txt_message1.Font = new System.Drawing.Font("宋体", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txt_message1.ForeColor = System.Drawing.Color.Black;
		this.txt_message1.Location = new System.Drawing.Point(182, 109);
		this.txt_message1.Margin = new System.Windows.Forms.Padding(6);
		this.txt_message1.MaxLength = 512;
		this.txt_message1.Multiline = false;
		this.txt_message1.Name = "txt_message1";
		this.txt_message1.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
		this.txt_message1.Size = new System.Drawing.Size(662, 46);
		this.txt_message1.TabIndex = 85;
		this.txt_message1.Text = "";
		this.txt_message0.BackColor = System.Drawing.Color.White;
		this.txt_message0.Font = new System.Drawing.Font("宋体", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txt_message0.ForeColor = System.Drawing.Color.Black;
		this.txt_message0.Location = new System.Drawing.Point(182, 56);
		this.txt_message0.Margin = new System.Windows.Forms.Padding(6);
		this.txt_message0.MaxLength = 512;
		this.txt_message0.Multiline = false;
		this.txt_message0.Name = "txt_message0";
		this.txt_message0.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
		this.txt_message0.Size = new System.Drawing.Size(662, 46);
		this.txt_message0.TabIndex = 84;
		this.txt_message0.Text = "";
		this.txt_message0.TextChanged += new System.EventHandler(txt_message0_TextChanged);
		this.txt_message0.Enter += new System.EventHandler(txt_message_Enter);
		this.lb_message.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lb_message.AutoEllipsis = true;
		this.lb_message.AutoSize = true;
		this.lb_message.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_message.Location = new System.Drawing.Point(442, 24);
		this.lb_message.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
		this.lb_message.Name = "lb_message";
		this.lb_message.Size = new System.Drawing.Size(108, 27);
		this.lb_message.TabIndex = 76;
		this.lb_message.Text = "Message";
		this.lb_message.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.ck_vFat7.AutoSize = true;
		this.ck_vFat7.Location = new System.Drawing.Point(128, 418);
		this.ck_vFat7.Margin = new System.Windows.Forms.Padding(6);
		this.ck_vFat7.Name = "ck_vFat7";
		this.ck_vFat7.Size = new System.Drawing.Size(28, 27);
		this.ck_vFat7.TabIndex = 66;
		this.ck_vFat7.UseVisualStyleBackColor = true;
		this.ck_select7.AutoSize = true;
		this.ck_select7.Location = new System.Drawing.Point(30, 418);
		this.ck_select7.Margin = new System.Windows.Forms.Padding(6);
		this.ck_select7.Name = "ck_select7";
		this.ck_select7.Size = new System.Drawing.Size(28, 27);
		this.ck_select7.TabIndex = 64;
		this.ck_select7.UseVisualStyleBackColor = true;
		this.ck_select7.CheckedChanged += new System.EventHandler(ck_select_CheckedChanged);
		this.ck_vFat6.AutoSize = true;
		this.ck_vFat6.Location = new System.Drawing.Point(128, 368);
		this.ck_vFat6.Margin = new System.Windows.Forms.Padding(6);
		this.ck_vFat6.Name = "ck_vFat6";
		this.ck_vFat6.Size = new System.Drawing.Size(28, 27);
		this.ck_vFat6.TabIndex = 58;
		this.ck_vFat6.UseVisualStyleBackColor = true;
		this.ck_select6.AutoSize = true;
		this.ck_select6.Location = new System.Drawing.Point(30, 368);
		this.ck_select6.Margin = new System.Windows.Forms.Padding(6);
		this.ck_select6.Name = "ck_select6";
		this.ck_select6.Size = new System.Drawing.Size(28, 27);
		this.ck_select6.TabIndex = 56;
		this.ck_select6.UseVisualStyleBackColor = true;
		this.ck_select6.CheckedChanged += new System.EventHandler(ck_select_CheckedChanged);
		this.ck_vFat5.AutoSize = true;
		this.ck_vFat5.Location = new System.Drawing.Point(128, 318);
		this.ck_vFat5.Margin = new System.Windows.Forms.Padding(6);
		this.ck_vFat5.Name = "ck_vFat5";
		this.ck_vFat5.Size = new System.Drawing.Size(28, 27);
		this.ck_vFat5.TabIndex = 50;
		this.ck_vFat5.UseVisualStyleBackColor = true;
		this.ck_select5.AutoSize = true;
		this.ck_select5.Location = new System.Drawing.Point(30, 318);
		this.ck_select5.Margin = new System.Windows.Forms.Padding(6);
		this.ck_select5.Name = "ck_select5";
		this.ck_select5.Size = new System.Drawing.Size(28, 27);
		this.ck_select5.TabIndex = 48;
		this.ck_select5.UseVisualStyleBackColor = true;
		this.ck_select5.CheckedChanged += new System.EventHandler(ck_select_CheckedChanged);
		this.ck_vFatl4.AutoSize = true;
		this.ck_vFatl4.Location = new System.Drawing.Point(128, 269);
		this.ck_vFatl4.Margin = new System.Windows.Forms.Padding(6);
		this.ck_vFatl4.Name = "ck_vFatl4";
		this.ck_vFatl4.Size = new System.Drawing.Size(28, 27);
		this.ck_vFatl4.TabIndex = 42;
		this.ck_vFatl4.UseVisualStyleBackColor = true;
		this.ck_select4.AutoSize = true;
		this.ck_select4.Location = new System.Drawing.Point(30, 269);
		this.ck_select4.Margin = new System.Windows.Forms.Padding(6);
		this.ck_select4.Name = "ck_select4";
		this.ck_select4.Size = new System.Drawing.Size(28, 27);
		this.ck_select4.TabIndex = 40;
		this.ck_select4.UseVisualStyleBackColor = true;
		this.ck_select4.CheckedChanged += new System.EventHandler(ck_select_CheckedChanged);
		this.ck_vFat3.AutoSize = true;
		this.ck_vFat3.Location = new System.Drawing.Point(128, 218);
		this.ck_vFat3.Margin = new System.Windows.Forms.Padding(6);
		this.ck_vFat3.Name = "ck_vFat3";
		this.ck_vFat3.Size = new System.Drawing.Size(28, 27);
		this.ck_vFat3.TabIndex = 34;
		this.ck_vFat3.UseVisualStyleBackColor = true;
		this.ck_select3.AutoSize = true;
		this.ck_select3.Location = new System.Drawing.Point(30, 218);
		this.ck_select3.Margin = new System.Windows.Forms.Padding(6);
		this.ck_select3.Name = "ck_select3";
		this.ck_select3.Size = new System.Drawing.Size(28, 27);
		this.ck_select3.TabIndex = 32;
		this.ck_select3.UseVisualStyleBackColor = true;
		this.ck_select3.CheckedChanged += new System.EventHandler(ck_select_CheckedChanged);
		this.ck_vFat2.AutoSize = true;
		this.ck_vFat2.Location = new System.Drawing.Point(128, 168);
		this.ck_vFat2.Margin = new System.Windows.Forms.Padding(6);
		this.ck_vFat2.Name = "ck_vFat2";
		this.ck_vFat2.Size = new System.Drawing.Size(28, 27);
		this.ck_vFat2.TabIndex = 26;
		this.ck_vFat2.UseVisualStyleBackColor = true;
		this.ck_select2.AutoSize = true;
		this.ck_select2.Location = new System.Drawing.Point(30, 168);
		this.ck_select2.Margin = new System.Windows.Forms.Padding(6);
		this.ck_select2.Name = "ck_select2";
		this.ck_select2.Size = new System.Drawing.Size(28, 27);
		this.ck_select2.TabIndex = 24;
		this.ck_select2.UseVisualStyleBackColor = true;
		this.ck_select2.CheckedChanged += new System.EventHandler(ck_select_CheckedChanged);
		this.ck_vFat1.AutoSize = true;
		this.ck_vFat1.Location = new System.Drawing.Point(128, 118);
		this.ck_vFat1.Margin = new System.Windows.Forms.Padding(6);
		this.ck_vFat1.Name = "ck_vFat1";
		this.ck_vFat1.Size = new System.Drawing.Size(28, 27);
		this.ck_vFat1.TabIndex = 18;
		this.ck_vFat1.UseVisualStyleBackColor = true;
		this.ck_select1.AutoSize = true;
		this.ck_select1.Location = new System.Drawing.Point(30, 118);
		this.ck_select1.Margin = new System.Windows.Forms.Padding(6);
		this.ck_select1.Name = "ck_select1";
		this.ck_select1.Size = new System.Drawing.Size(28, 27);
		this.ck_select1.TabIndex = 16;
		this.ck_select1.UseVisualStyleBackColor = true;
		this.ck_select1.CheckedChanged += new System.EventHandler(ck_select_CheckedChanged);
		this.ck_vFat0.AutoSize = true;
		this.ck_vFat0.Location = new System.Drawing.Point(128, 67);
		this.ck_vFat0.Margin = new System.Windows.Forms.Padding(6);
		this.ck_vFat0.Name = "ck_vFat0";
		this.ck_vFat0.Size = new System.Drawing.Size(28, 27);
		this.ck_vFat0.TabIndex = 10;
		this.ck_vFat0.UseVisualStyleBackColor = true;
		this.ck_select0.AutoSize = true;
		this.ck_select0.Location = new System.Drawing.Point(30, 67);
		this.ck_select0.Margin = new System.Windows.Forms.Padding(6);
		this.ck_select0.Name = "ck_select0";
		this.ck_select0.Size = new System.Drawing.Size(28, 27);
		this.ck_select0.TabIndex = 8;
		this.ck_select0.UseVisualStyleBackColor = true;
		this.ck_select0.CheckedChanged += new System.EventHandler(ck_select_CheckedChanged);
		this.lb_fall.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lb_fall.AutoEllipsis = true;
		this.lb_fall.AutoSize = true;
		this.lb_fall.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_fall.Location = new System.Drawing.Point(122, 24);
		this.lb_fall.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
		this.lb_fall.Name = "lb_fall";
		this.lb_fall.Size = new System.Drawing.Size(66, 27);
		this.lb_fall.TabIndex = 2;
		this.lb_fall.Text = "Fall  ";
		this.lb_fall.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lb_select.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lb_select.AutoEllipsis = true;
		this.lb_select.AutoSize = true;
		this.lb_select.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_select.Location = new System.Drawing.Point(13, 24);
		this.lb_select.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
		this.lb_select.Name = "lb_select";
		this.lb_select.Size = new System.Drawing.Size(79, 27);
		this.lb_select.TabIndex = 0;
		this.lb_select.Text = "Select";
		this.lb_select.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rb_manual.AutoSize = true;
		this.rb_manual.Location = new System.Drawing.Point(442, 256);
		this.rb_manual.Margin = new System.Windows.Forms.Padding(6);
		this.rb_manual.Name = "rb_manual";
		this.rb_manual.Size = new System.Drawing.Size(99, 32);
		this.rb_manual.TabIndex = 18;
		this.rb_manual.TabStop = true;
		this.rb_manual.Text = "手动";
		this.rb_manual.UseVisualStyleBackColor = true;
		this.rb_manual.CheckedChanged += new System.EventHandler(rb_manual_CheckedChanged);
		this.rb_auto.AutoSize = true;
		this.rb_auto.Location = new System.Drawing.Point(442, 198);
		this.rb_auto.Margin = new System.Windows.Forms.Padding(6);
		this.rb_auto.Name = "rb_auto";
		this.rb_auto.Size = new System.Drawing.Size(99, 32);
		this.rb_auto.TabIndex = 17;
		this.rb_auto.TabStop = true;
		this.rb_auto.Text = "自动";
		this.rb_auto.UseVisualStyleBackColor = true;
		this.rb_auto.CheckedChanged += new System.EventHandler(rb_auto_CheckedChanged);
		this.btn_font_yes.Location = new System.Drawing.Point(424, 368);
		this.btn_font_yes.Margin = new System.Windows.Forms.Padding(6);
		this.btn_font_yes.Name = "btn_font_yes";
		this.btn_font_yes.Size = new System.Drawing.Size(128, 64);
		this.btn_font_yes.TabIndex = 15;
		this.btn_font_yes.Text = "Yes";
		this.btn_font_yes.UseVisualStyleBackColor = true;
		this.btn_font_yes.Click += new System.EventHandler(btn_font_yes_Click);
		this.Btn_Preview.Location = new System.Drawing.Point(10, 141);
		this.Btn_Preview.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_Preview.Name = "Btn_Preview";
		this.Btn_Preview.Size = new System.Drawing.Size(250, 45);
		this.Btn_Preview.TabIndex = 10;
		this.Btn_Preview.Tag = "Stop";
		this.Btn_Preview.Text = "Preview";
		this.Btn_Preview.UseVisualStyleBackColor = true;
		this.Btn_Preview.Click += new System.EventHandler(Btn_Preview_Click);
		this.Btn_ClearImage.Location = new System.Drawing.Point(10, 253);
		this.Btn_ClearImage.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_ClearImage.Name = "Btn_ClearImage";
		this.Btn_ClearImage.Size = new System.Drawing.Size(250, 48);
		this.Btn_ClearImage.TabIndex = 12;
		this.Btn_ClearImage.Text = "Clear";
		this.Btn_ClearImage.UseVisualStyleBackColor = true;
		this.Btn_ClearImage.Click += new System.EventHandler(ClearImage_Click);
		this.tb_Adjust.Location = new System.Drawing.Point(301, 312);
		this.tb_Adjust.Margin = new System.Windows.Forms.Padding(6);
		this.tb_Adjust.Name = "tb_Adjust";
		this.tb_Adjust.ReadOnly = true;
		this.tb_Adjust.Size = new System.Drawing.Size(60, 39);
		this.tb_Adjust.TabIndex = 14;
		this.tb_Adjust.Text = "0";
		this.tb_Adjust.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.tb_Adjust.TextChanged += new System.EventHandler(tb_Adjust_TextChanged);
		this.cb_FontName.FormattingEnabled = true;
		this.cb_FontName.Location = new System.Drawing.Point(114, 40);
		this.cb_FontName.Margin = new System.Windows.Forms.Padding(8);
		this.cb_FontName.Name = "cb_FontName";
		this.cb_FontName.Size = new System.Drawing.Size(454, 36);
		this.cb_FontName.TabIndex = 5;
		this.cb_FontName.SelectedValueChanged += new System.EventHandler(fontChanged);
		this.Btn_Down.Location = new System.Drawing.Point(301, 368);
		this.Btn_Down.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_Down.Name = "Btn_Down";
		this.Btn_Down.Size = new System.Drawing.Size(64, 64);
		this.Btn_Down.TabIndex = 13;
		this.Btn_Down.Text = "↓";
		this.Btn_Down.UseVisualStyleBackColor = true;
		this.Btn_Down.Click += new System.EventHandler(Btn_Down_Click);
		this.Btn_Up.Location = new System.Drawing.Point(301, 238);
		this.Btn_Up.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_Up.Name = "Btn_Up";
		this.Btn_Up.Size = new System.Drawing.Size(64, 64);
		this.Btn_Up.TabIndex = 13;
		this.Btn_Up.Text = "↑";
		this.Btn_Up.UseVisualStyleBackColor = true;
		this.Btn_Up.Click += new System.EventHandler(Btn_Up_Click);
		this.ck_Italic.AutoSize = true;
		this.ck_Italic.Font = new System.Drawing.Font("宋体", 10.5f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 134);
		this.ck_Italic.Location = new System.Drawing.Point(282, 94);
		this.ck_Italic.Margin = new System.Windows.Forms.Padding(6);
		this.ck_Italic.Name = "ck_Italic";
		this.ck_Italic.Size = new System.Drawing.Size(128, 32);
		this.ck_Italic.TabIndex = 7;
		this.ck_Italic.Text = "Italic";
		this.ck_Italic.UseVisualStyleBackColor = true;
		this.ck_Italic.CheckedChanged += new System.EventHandler(fontChanged);
		this.ck_Bold.AutoSize = true;
		this.ck_Bold.Font = new System.Drawing.Font("宋体", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.ck_Bold.Location = new System.Drawing.Point(456, 94);
		this.ck_Bold.Margin = new System.Windows.Forms.Padding(6);
		this.ck_Bold.Name = "ck_Bold";
		this.ck_Bold.Size = new System.Drawing.Size(104, 32);
		this.ck_Bold.TabIndex = 7;
		this.ck_Bold.Text = "Bold";
		this.ck_Bold.UseVisualStyleBackColor = true;
		this.ck_Bold.CheckedChanged += new System.EventHandler(fontChanged);
		this.Btn_LoadPic.Location = new System.Drawing.Point(10, 318);
		this.Btn_LoadPic.Margin = new System.Windows.Forms.Padding(8);
		this.Btn_LoadPic.Name = "Btn_LoadPic";
		this.Btn_LoadPic.Size = new System.Drawing.Size(250, 48);
		this.Btn_LoadPic.TabIndex = 0;
		this.Btn_LoadPic.Text = "Load Picture";
		this.Btn_LoadPic.UseVisualStyleBackColor = true;
		this.Btn_LoadPic.Click += new System.EventHandler(Btn_LoadPic_Click);
		this.Btn_SavePic.Location = new System.Drawing.Point(10, 384);
		this.Btn_SavePic.Margin = new System.Windows.Forms.Padding(8);
		this.Btn_SavePic.Name = "Btn_SavePic";
		this.Btn_SavePic.Size = new System.Drawing.Size(250, 48);
		this.Btn_SavePic.TabIndex = 0;
		this.Btn_SavePic.Text = "Save Picture";
		this.Btn_SavePic.UseVisualStyleBackColor = true;
		this.Btn_SavePic.Click += new System.EventHandler(Btn_SavePic_Click);
		this.cb_FontSize.FormattingEnabled = true;
		this.cb_FontSize.Items.AddRange(new object[27]
		{
			"6", "7", "8", "9", "10", "11", "12", "13", "14", "15",
			"16", "17", "18", "19", "20", "21", "22", "23", "24", "25",
			"26", "27", "28", "29", "30", "31", "32"
		});
		this.cb_FontSize.Location = new System.Drawing.Point(114, 90);
		this.cb_FontSize.Margin = new System.Windows.Forms.Padding(8);
		this.cb_FontSize.Name = "cb_FontSize";
		this.cb_FontSize.Size = new System.Drawing.Size(142, 36);
		this.cb_FontSize.TabIndex = 5;
		this.cb_FontSize.SelectedValueChanged += new System.EventHandler(fontChanged);
		this.size.AutoSize = true;
		this.size.Location = new System.Drawing.Point(14, 96);
		this.size.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
		this.size.Name = "size";
		this.size.Size = new System.Drawing.Size(82, 28);
		this.size.TabIndex = 6;
		this.size.Text = "Size:";
		this.TopOff.AutoSize = true;
		this.TopOff.Location = new System.Drawing.Point(278, 202);
		this.TopOff.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
		this.TopOff.Name = "TopOff";
		this.TopOff.Size = new System.Drawing.Size(124, 28);
		this.TopOff.TabIndex = 6;
		this.TopOff.Text = "Top-Off:";
		this.TopOff.Visible = false;
		this.Btn_UpPasteText.Location = new System.Drawing.Point(10, 194);
		this.Btn_UpPasteText.Margin = new System.Windows.Forms.Padding(8);
		this.Btn_UpPasteText.Name = "Btn_UpPasteText";
		this.Btn_UpPasteText.Size = new System.Drawing.Size(250, 48);
		this.Btn_UpPasteText.TabIndex = 0;
		this.Btn_UpPasteText.Text = "Up Paste Text";
		this.Btn_UpPasteText.UseVisualStyleBackColor = true;
		this.Btn_UpPasteText.Click += new System.EventHandler(UpPasteText_Click);
		this.font.Location = new System.Drawing.Point(14, 46);
		this.font.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
		this.font.Name = "font";
		this.font.Size = new System.Drawing.Size(83, 29);
		this.font.TabIndex = 6;
		this.font.Text = "Font:";
		this.btn_font_no.Location = new System.Drawing.Point(424, 302);
		this.btn_font_no.Margin = new System.Windows.Forms.Padding(6);
		this.btn_font_no.Name = "btn_font_no";
		this.btn_font_no.Size = new System.Drawing.Size(128, 64);
		this.btn_font_no.TabIndex = 16;
		this.btn_font_no.Text = "NO";
		this.btn_font_no.UseVisualStyleBackColor = true;
		this.btn_font_no.Visible = false;
		this.btn_font_no.Click += new System.EventHandler(btn_font_no_Click);
		this.lb_Document.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.lb_Document.Location = new System.Drawing.Point(115, 994);
		this.lb_Document.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
		this.lb_Document.Name = "lb_Document";
		this.lb_Document.Size = new System.Drawing.Size(701, 26);
		this.lb_Document.TabIndex = 19;
		this.lb_Document.Text = "C:\\LED BAdge.........";
		this.lb_Document.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.lb_Document.Click += new System.EventHandler(lb_Document_Click);
		this.lb_Used.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lb_Used.AutoSize = true;
		this.lb_Used.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_Used.Location = new System.Drawing.Point(1110, 13);
		this.lb_Used.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
		this.lb_Used.Name = "lb_Used";
		this.lb_Used.Size = new System.Drawing.Size(139, 27);
		this.lb_Used.TabIndex = 92;
		this.lb_Used.Text = "可发送容量:";
		this.lb_Used.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lb_Used.Visible = false;
		this.lb_filepath.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lb_filepath.AutoSize = true;
		this.lb_filepath.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_filepath.Location = new System.Drawing.Point(1264, 13);
		this.lb_filepath.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
		this.lb_filepath.Name = "lb_filepath";
		this.lb_filepath.Size = new System.Drawing.Size(125, 27);
		this.lb_filepath.TabIndex = 93;
		this.lb_filepath.Text = "FilePath：";
		this.lb_filepath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.lb_filepath.Visible = false;
		this.skinEngine1.SerialNumber = "";
		this.skinEngine1.SkinFile = null;
		this.rb_red.AutoSize = true;
		this.rb_red.Location = new System.Drawing.Point(1376, 131);
		this.rb_red.Margin = new System.Windows.Forms.Padding(6);
		this.rb_red.Name = "rb_red";
		this.rb_red.Size = new System.Drawing.Size(27, 26);
		this.rb_red.TabIndex = 101;
		this.rb_red.TabStop = true;
		this.rb_red.Tag = "4";
		this.rb_red.UseVisualStyleBackColor = true;
		this.rb_red.Visible = false;
		this.rb_green.AutoSize = true;
		this.rb_green.Location = new System.Drawing.Point(1376, 170);
		this.rb_green.Margin = new System.Windows.Forms.Padding(6);
		this.rb_green.Name = "rb_green";
		this.rb_green.Size = new System.Drawing.Size(27, 26);
		this.rb_green.TabIndex = 102;
		this.rb_green.TabStop = true;
		this.rb_green.Tag = "2";
		this.rb_green.UseVisualStyleBackColor = true;
		this.rb_green.Visible = false;
		this.rb_blue.AutoSize = true;
		this.rb_blue.Location = new System.Drawing.Point(1376, 208);
		this.rb_blue.Margin = new System.Windows.Forms.Padding(6);
		this.rb_blue.Name = "rb_blue";
		this.rb_blue.Size = new System.Drawing.Size(27, 26);
		this.rb_blue.TabIndex = 103;
		this.rb_blue.TabStop = true;
		this.rb_blue.Tag = "1";
		this.rb_blue.UseVisualStyleBackColor = true;
		this.rb_blue.Visible = false;
		this.rb_rg.AutoSize = true;
		this.rb_rg.Location = new System.Drawing.Point(1376, 246);
		this.rb_rg.Margin = new System.Windows.Forms.Padding(6);
		this.rb_rg.Name = "rb_rg";
		this.rb_rg.Size = new System.Drawing.Size(27, 26);
		this.rb_rg.TabIndex = 104;
		this.rb_rg.TabStop = true;
		this.rb_rg.Tag = "6";
		this.rb_rg.UseVisualStyleBackColor = true;
		this.rb_rg.Visible = false;
		this.rb_rb.AutoSize = true;
		this.rb_rb.Location = new System.Drawing.Point(1376, 285);
		this.rb_rb.Margin = new System.Windows.Forms.Padding(6);
		this.rb_rb.Name = "rb_rb";
		this.rb_rb.Size = new System.Drawing.Size(27, 26);
		this.rb_rb.TabIndex = 105;
		this.rb_rb.TabStop = true;
		this.rb_rb.Tag = "5";
		this.rb_rb.UseVisualStyleBackColor = true;
		this.rb_rb.Visible = false;
		this.rb_gb.AutoSize = true;
		this.rb_gb.Location = new System.Drawing.Point(1376, 322);
		this.rb_gb.Margin = new System.Windows.Forms.Padding(6);
		this.rb_gb.Name = "rb_gb";
		this.rb_gb.Size = new System.Drawing.Size(27, 26);
		this.rb_gb.TabIndex = 106;
		this.rb_gb.TabStop = true;
		this.rb_gb.Tag = "3";
		this.rb_gb.UseVisualStyleBackColor = true;
		this.rb_gb.Visible = false;
		this.rb_white.AutoSize = true;
		this.rb_white.Location = new System.Drawing.Point(1376, 360);
		this.rb_white.Margin = new System.Windows.Forms.Padding(6);
		this.rb_white.Name = "rb_white";
		this.rb_white.Size = new System.Drawing.Size(27, 26);
		this.rb_white.TabIndex = 107;
		this.rb_white.TabStop = true;
		this.rb_white.Tag = "7";
		this.rb_white.UseVisualStyleBackColor = true;
		this.rb_white.Visible = false;
		this.panel3.Controls.Add(this.pictureBox4);
		this.panel3.Controls.Add(this.btn_usb);
		this.panel3.Controls.Add(this.pictureBox2);
		this.panel3.Controls.Add(this.Usage);
		this.panel3.Controls.Add(this.pictureBox1);
		this.panel3.Controls.Add(this.btnUsbSend);
		this.panel3.Controls.Add(this.Btn_Exit);
		this.panel3.Controls.Add(this.pg_SendProcess);
		this.panel3.Controls.Add(this.cb_SerialPortName);
		this.panel3.Controls.Add(this.cb_Brightness);
		this.panel3.Controls.Add(this.pb_SpaceUsed);
		this.panel3.Controls.Add(this.lb_Used);
		this.panel3.Controls.Add(this.cb_addr);
		this.panel3.Controls.Add(this.lb_filepath);
		this.panel3.Controls.Add(this.Btn_Send);
		this.panel3.Controls.Add(this.lb_brightness);
		this.panel3.Controls.Add(this.lb_port);
		this.panel3.Location = new System.Drawing.Point(26, 872);
		this.panel3.Margin = new System.Windows.Forms.Padding(6);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(1475, 109);
		this.panel3.TabIndex = 114;
		this.pictureBox4.Image = (System.Drawing.Image)resources.GetObject("pictureBox4.Image");
		this.pictureBox4.Location = new System.Drawing.Point(22, 51);
		this.pictureBox4.Margin = new System.Windows.Forms.Padding(6);
		this.pictureBox4.Name = "pictureBox4";
		this.pictureBox4.Size = new System.Drawing.Size(24, 24);
		this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pictureBox4.TabIndex = 187;
		this.pictureBox4.TabStop = false;
		this.btn_usb.Image = (System.Drawing.Image)resources.GetObject("btn_usb.Image");
		this.btn_usb.Location = new System.Drawing.Point(1034, 3);
		this.btn_usb.Margin = new System.Windows.Forms.Padding(6);
		this.btn_usb.Name = "btn_usb";
		this.btn_usb.Size = new System.Drawing.Size(128, 45);
		this.btn_usb.TabIndex = 187;
		this.btn_usb.UseVisualStyleBackColor = true;
		this.btn_usb.Click += new System.EventHandler(btn_usb_Click);
		this.pictureBox2.Image = (System.Drawing.Image)resources.GetObject("pictureBox2.Image");
		this.pictureBox2.Location = new System.Drawing.Point(22, 2);
		this.pictureBox2.Margin = new System.Windows.Forms.Padding(6);
		this.pictureBox2.Name = "pictureBox2";
		this.pictureBox2.Size = new System.Drawing.Size(24, 24);
		this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pictureBox2.TabIndex = 184;
		this.pictureBox2.TabStop = false;
		this.pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
		this.pictureBox1.Location = new System.Drawing.Point(269, 2);
		this.pictureBox1.Margin = new System.Windows.Forms.Padding(6);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(24, 24);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pictureBox1.TabIndex = 183;
		this.pictureBox1.TabStop = false;
		this.btnUsbSend.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnUsbSend.Location = new System.Drawing.Point(1174, 3);
		this.btnUsbSend.Margin = new System.Windows.Forms.Padding(6);
		this.btnUsbSend.Name = "btnUsbSend";
		this.btnUsbSend.Size = new System.Drawing.Size(128, 45);
		this.btnUsbSend.TabIndex = 179;
		this.btnUsbSend.Text = "Send";
		this.btnUsbSend.UseVisualStyleBackColor = true;
		this.btnUsbSend.Click += new System.EventHandler(btnUsbSend_Click);
		this.pb_SpaceUsed.BackColor = System.Drawing.Color.FromArgb(192, 192, 255);
		this.pb_SpaceUsed.Location = new System.Drawing.Point(259, 61);
		this.pb_SpaceUsed.Margin = new System.Windows.Forms.Padding(6);
		this.pb_SpaceUsed.Name = "pb_SpaceUsed";
		this.pb_SpaceUsed.Size = new System.Drawing.Size(1182, 35);
		this.pb_SpaceUsed.TabIndex = 20;
		this.pb_SpaceUsed.TabStop = false;
		this.pic_Address.Image = (System.Drawing.Image)resources.GetObject("pic_Address.Image");
		this.pic_Address.Location = new System.Drawing.Point(1085, 979);
		this.pic_Address.Margin = new System.Windows.Forms.Padding(6);
		this.pic_Address.Name = "pic_Address";
		this.pic_Address.Size = new System.Drawing.Size(24, 24);
		this.pic_Address.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pic_Address.TabIndex = 186;
		this.pic_Address.TabStop = false;
		this.cmbAddress.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbAddress.FormattingEnabled = true;
		this.cmbAddress.Location = new System.Drawing.Point(1142, 982);
		this.cmbAddress.Margin = new System.Windows.Forms.Padding(6);
		this.cmbAddress.Name = "cmbAddress";
		this.cmbAddress.Size = new System.Drawing.Size(113, 36);
		this.cmbAddress.TabIndex = 182;
		this.cmbAddress.Visible = false;
		this.btnSendAddress.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSendAddress.Location = new System.Drawing.Point(1270, 982);
		this.btnSendAddress.Margin = new System.Windows.Forms.Padding(6);
		this.btnSendAddress.Name = "btnSendAddress";
		this.btnSendAddress.Size = new System.Drawing.Size(198, 45);
		this.btnSendAddress.TabIndex = 180;
		this.btnSendAddress.Text = "Send Address";
		this.btnSendAddress.UseVisualStyleBackColor = true;
		this.btnSendAddress.Visible = false;
		this.btnSendAddress.Click += new System.EventHandler(btnSendAddress_Click);
		this.TextGroup.Controls.Add(this.txt_message7);
		this.TextGroup.Controls.Add(this.txt_message0);
		this.TextGroup.Controls.Add(this.txt_message6);
		this.TextGroup.Controls.Add(this.txt_message5);
		this.TextGroup.Controls.Add(this.txt_message4);
		this.TextGroup.Controls.Add(this.txt_message3);
		this.TextGroup.Controls.Add(this.txt_message2);
		this.TextGroup.Controls.Add(this.txt_message1);
		this.TextGroup.Controls.Add(this.lb_select);
		this.TextGroup.Controls.Add(this.lb_fall);
		this.TextGroup.Controls.Add(this.ck_select0);
		this.TextGroup.Controls.Add(this.ck_vFat0);
		this.TextGroup.Controls.Add(this.ck_select1);
		this.TextGroup.Controls.Add(this.ck_vFat1);
		this.TextGroup.Controls.Add(this.lb_message);
		this.TextGroup.Controls.Add(this.ck_select2);
		this.TextGroup.Controls.Add(this.ck_vFat7);
		this.TextGroup.Controls.Add(this.ck_vFat2);
		this.TextGroup.Controls.Add(this.ck_select7);
		this.TextGroup.Controls.Add(this.ck_select3);
		this.TextGroup.Controls.Add(this.ck_vFat6);
		this.TextGroup.Controls.Add(this.ck_vFat3);
		this.TextGroup.Controls.Add(this.ck_select6);
		this.TextGroup.Controls.Add(this.ck_select4);
		this.TextGroup.Controls.Add(this.ck_vFat5);
		this.TextGroup.Controls.Add(this.ck_vFatl4);
		this.TextGroup.Controls.Add(this.ck_select5);
		this.TextGroup.Location = new System.Drawing.Point(26, 398);
		this.TextGroup.Margin = new System.Windows.Forms.Padding(6);
		this.TextGroup.Name = "TextGroup";
		this.TextGroup.Padding = new System.Windows.Forms.Padding(6);
		this.TextGroup.Size = new System.Drawing.Size(877, 470);
		this.TextGroup.TabIndex = 116;
		this.TextGroup.TabStop = false;
		this.ParametersGroup.Controls.Add(this.btn_font2);
		this.ParametersGroup.Controls.Add(this.btn_font1);
		this.ParametersGroup.Controls.Add(this.btn_font0);
		this.ParametersGroup.Controls.Add(this.lb_font);
		this.ParametersGroup.Controls.Add(this.btn_font7);
		this.ParametersGroup.Controls.Add(this.lb_showmode);
		this.ParametersGroup.Controls.Add(this.lb_speed);
		this.ParametersGroup.Controls.Add(this.btn_font6);
		this.ParametersGroup.Controls.Add(this.lb_flash);
		this.ParametersGroup.Controls.Add(this.btn_font5);
		this.ParametersGroup.Controls.Add(this.lb_lamp);
		this.ParametersGroup.Controls.Add(this.btn_font4);
		this.ParametersGroup.Controls.Add(this.cb_speed0);
		this.ParametersGroup.Controls.Add(this.btn_font3);
		this.ParametersGroup.Controls.Add(this.cb_showmode0);
		this.ParametersGroup.Controls.Add(this.ck_flash0);
		this.ParametersGroup.Controls.Add(this.ck_lamp0);
		this.ParametersGroup.Controls.Add(this.cb_speed1);
		this.ParametersGroup.Controls.Add(this.cb_showmode1);
		this.ParametersGroup.Controls.Add(this.ck_flash1);
		this.ParametersGroup.Controls.Add(this.ck_lamp1);
		this.ParametersGroup.Controls.Add(this.ck_lamp7);
		this.ParametersGroup.Controls.Add(this.cb_speed2);
		this.ParametersGroup.Controls.Add(this.ck_flash7);
		this.ParametersGroup.Controls.Add(this.cb_showmode2);
		this.ParametersGroup.Controls.Add(this.cb_showmode7);
		this.ParametersGroup.Controls.Add(this.ck_flash2);
		this.ParametersGroup.Controls.Add(this.cb_speed7);
		this.ParametersGroup.Controls.Add(this.ck_lamp2);
		this.ParametersGroup.Controls.Add(this.cb_speed3);
		this.ParametersGroup.Controls.Add(this.cb_showmode3);
		this.ParametersGroup.Controls.Add(this.ck_flash3);
		this.ParametersGroup.Controls.Add(this.ck_lamp6);
		this.ParametersGroup.Controls.Add(this.ck_lamp3);
		this.ParametersGroup.Controls.Add(this.ck_flash6);
		this.ParametersGroup.Controls.Add(this.cb_speed4);
		this.ParametersGroup.Controls.Add(this.cb_showmode6);
		this.ParametersGroup.Controls.Add(this.cb_showmode4);
		this.ParametersGroup.Controls.Add(this.cb_speed6);
		this.ParametersGroup.Controls.Add(this.ck_flash4);
		this.ParametersGroup.Controls.Add(this.ck_lamp4);
		this.ParametersGroup.Controls.Add(this.cb_speed5);
		this.ParametersGroup.Controls.Add(this.cb_showmode5);
		this.ParametersGroup.Controls.Add(this.ck_lamp5);
		this.ParametersGroup.Controls.Add(this.ck_flash5);
		this.ParametersGroup.Location = new System.Drawing.Point(914, 398);
		this.ParametersGroup.Margin = new System.Windows.Forms.Padding(6);
		this.ParametersGroup.Name = "ParametersGroup";
		this.ParametersGroup.Padding = new System.Windows.Forms.Padding(6);
		this.ParametersGroup.Size = new System.Drawing.Size(589, 464);
		this.ParametersGroup.TabIndex = 117;
		this.ParametersGroup.TabStop = false;
		this.btn_font2.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.btn_font2.Location = new System.Drawing.Point(445, 160);
		this.btn_font2.Margin = new System.Windows.Forms.Padding(6);
		this.btn_font2.Name = "btn_font2";
		this.btn_font2.Size = new System.Drawing.Size(104, 48);
		this.btn_font2.TabIndex = 172;
		this.btn_font2.Text = "Auto";
		this.btn_font2.UseVisualStyleBackColor = true;
		this.btn_font1.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.btn_font1.Location = new System.Drawing.Point(445, 110);
		this.btn_font1.Margin = new System.Windows.Forms.Padding(6);
		this.btn_font1.Name = "btn_font1";
		this.btn_font1.Size = new System.Drawing.Size(104, 48);
		this.btn_font1.TabIndex = 171;
		this.btn_font1.Text = "Auto";
		this.btn_font1.UseVisualStyleBackColor = true;
		this.btn_font0.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.btn_font0.Location = new System.Drawing.Point(445, 61);
		this.btn_font0.Margin = new System.Windows.Forms.Padding(6);
		this.btn_font0.Name = "btn_font0";
		this.btn_font0.Size = new System.Drawing.Size(104, 45);
		this.btn_font0.TabIndex = 170;
		this.btn_font0.Text = "Auto";
		this.btn_font0.UseVisualStyleBackColor = true;
		this.btn_font0.Click += new System.EventHandler(btn_font0_Click);
		this.lb_font.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lb_font.AutoEllipsis = true;
		this.lb_font.AutoSize = true;
		this.lb_font.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_font.Location = new System.Drawing.Point(464, 24);
		this.lb_font.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
		this.lb_font.Name = "lb_font";
		this.lb_font.Size = new System.Drawing.Size(61, 27);
		this.lb_font.TabIndex = 169;
		this.lb_font.Text = "Font";
		this.lb_font.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btn_font7.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.btn_font7.Location = new System.Drawing.Point(446, 410);
		this.btn_font7.Margin = new System.Windows.Forms.Padding(6);
		this.btn_font7.Name = "btn_font7";
		this.btn_font7.Size = new System.Drawing.Size(104, 48);
		this.btn_font7.TabIndex = 168;
		this.btn_font7.Text = "Auto";
		this.btn_font7.UseVisualStyleBackColor = true;
		this.lb_showmode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lb_showmode.AutoEllipsis = true;
		this.lb_showmode.AutoSize = true;
		this.lb_showmode.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_showmode.Location = new System.Drawing.Point(122, 24);
		this.lb_showmode.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
		this.lb_showmode.Name = "lb_showmode";
		this.lb_showmode.Size = new System.Drawing.Size(138, 27);
		this.lb_showmode.TabIndex = 129;
		this.lb_showmode.Text = "Show Mode";
		this.lb_showmode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lb_speed.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lb_speed.AutoEllipsis = true;
		this.lb_speed.AutoSize = true;
		this.lb_speed.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_speed.Location = new System.Drawing.Point(32, 24);
		this.lb_speed.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
		this.lb_speed.Name = "lb_speed";
		this.lb_speed.Size = new System.Drawing.Size(78, 27);
		this.lb_speed.TabIndex = 128;
		this.lb_speed.Text = "speed";
		this.lb_speed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btn_font6.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.btn_font6.Location = new System.Drawing.Point(446, 360);
		this.btn_font6.Margin = new System.Windows.Forms.Padding(6);
		this.btn_font6.Name = "btn_font6";
		this.btn_font6.Size = new System.Drawing.Size(104, 48);
		this.btn_font6.TabIndex = 167;
		this.btn_font6.Text = "Auto";
		this.btn_font6.UseVisualStyleBackColor = true;
		this.lb_flash.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lb_flash.AutoEllipsis = true;
		this.lb_flash.AutoSize = true;
		this.lb_flash.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_flash.Location = new System.Drawing.Point(259, 24);
		this.lb_flash.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
		this.lb_flash.Name = "lb_flash";
		this.lb_flash.Size = new System.Drawing.Size(93, 27);
		this.lb_flash.TabIndex = 130;
		this.lb_flash.Text = "  Flash ";
		this.lb_flash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btn_font5.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.btn_font5.Location = new System.Drawing.Point(446, 310);
		this.btn_font5.Margin = new System.Windows.Forms.Padding(6);
		this.btn_font5.Name = "btn_font5";
		this.btn_font5.Size = new System.Drawing.Size(104, 48);
		this.btn_font5.TabIndex = 166;
		this.btn_font5.Text = "Auto";
		this.btn_font5.UseVisualStyleBackColor = true;
		this.lb_lamp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lb_lamp.AutoEllipsis = true;
		this.lb_lamp.AutoSize = true;
		this.lb_lamp.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lb_lamp.Location = new System.Drawing.Point(358, 24);
		this.lb_lamp.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
		this.lb_lamp.Name = "lb_lamp";
		this.lb_lamp.Size = new System.Drawing.Size(72, 27);
		this.lb_lamp.TabIndex = 131;
		this.lb_lamp.Text = "Lamp";
		this.lb_lamp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btn_font4.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.btn_font4.Location = new System.Drawing.Point(446, 259);
		this.btn_font4.Margin = new System.Windows.Forms.Padding(6);
		this.btn_font4.Name = "btn_font4";
		this.btn_font4.Size = new System.Drawing.Size(104, 48);
		this.btn_font4.TabIndex = 165;
		this.btn_font4.Text = "Auto";
		this.btn_font4.UseVisualStyleBackColor = true;
		this.cb_speed0.FormattingEnabled = true;
		this.cb_speed0.Items.AddRange(new object[8] { "1", "2", "3", "4", "5", "6", "7", "8" });
		this.cb_speed0.Location = new System.Drawing.Point(26, 61);
		this.cb_speed0.Margin = new System.Windows.Forms.Padding(6);
		this.cb_speed0.Name = "cb_speed0";
		this.cb_speed0.Size = new System.Drawing.Size(92, 36);
		this.cb_speed0.TabIndex = 132;
		this.btn_font3.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.btn_font3.Location = new System.Drawing.Point(446, 210);
		this.btn_font3.Margin = new System.Windows.Forms.Padding(6);
		this.btn_font3.Name = "btn_font3";
		this.btn_font3.Size = new System.Drawing.Size(104, 48);
		this.btn_font3.TabIndex = 164;
		this.btn_font3.Text = "Auto";
		this.btn_font3.UseVisualStyleBackColor = true;
		this.cb_showmode0.FormattingEnabled = true;
		this.cb_showmode0.Items.AddRange(new object[9] { "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		this.cb_showmode0.Location = new System.Drawing.Point(134, 61);
		this.cb_showmode0.Margin = new System.Windows.Forms.Padding(6);
		this.cb_showmode0.Name = "cb_showmode0";
		this.cb_showmode0.Size = new System.Drawing.Size(113, 36);
		this.cb_showmode0.TabIndex = 133;
		this.ck_flash0.AutoSize = true;
		this.ck_flash0.Location = new System.Drawing.Point(286, 67);
		this.ck_flash0.Margin = new System.Windows.Forms.Padding(6);
		this.ck_flash0.Name = "ck_flash0";
		this.ck_flash0.Size = new System.Drawing.Size(28, 27);
		this.ck_flash0.TabIndex = 134;
		this.ck_flash0.UseVisualStyleBackColor = true;
		this.ck_lamp0.AutoSize = true;
		this.ck_lamp0.Location = new System.Drawing.Point(381, 67);
		this.ck_lamp0.Margin = new System.Windows.Forms.Padding(6);
		this.ck_lamp0.Name = "ck_lamp0";
		this.ck_lamp0.Size = new System.Drawing.Size(28, 27);
		this.ck_lamp0.TabIndex = 135;
		this.ck_lamp0.UseVisualStyleBackColor = true;
		this.cb_speed1.FormattingEnabled = true;
		this.cb_speed1.Items.AddRange(new object[8] { "1", "2", "3", "4", "5", "6", "7", "8" });
		this.cb_speed1.Location = new System.Drawing.Point(26, 110);
		this.cb_speed1.Margin = new System.Windows.Forms.Padding(6);
		this.cb_speed1.Name = "cb_speed1";
		this.cb_speed1.Size = new System.Drawing.Size(92, 36);
		this.cb_speed1.TabIndex = 136;
		this.cb_showmode1.FormattingEnabled = true;
		this.cb_showmode1.Location = new System.Drawing.Point(134, 110);
		this.cb_showmode1.Margin = new System.Windows.Forms.Padding(6);
		this.cb_showmode1.Name = "cb_showmode1";
		this.cb_showmode1.Size = new System.Drawing.Size(113, 36);
		this.cb_showmode1.TabIndex = 137;
		this.ck_flash1.AutoSize = true;
		this.ck_flash1.Location = new System.Drawing.Point(286, 118);
		this.ck_flash1.Margin = new System.Windows.Forms.Padding(6);
		this.ck_flash1.Name = "ck_flash1";
		this.ck_flash1.Size = new System.Drawing.Size(28, 27);
		this.ck_flash1.TabIndex = 138;
		this.ck_flash1.UseVisualStyleBackColor = true;
		this.ck_lamp1.AutoSize = true;
		this.ck_lamp1.Location = new System.Drawing.Point(381, 118);
		this.ck_lamp1.Margin = new System.Windows.Forms.Padding(6);
		this.ck_lamp1.Name = "ck_lamp1";
		this.ck_lamp1.Size = new System.Drawing.Size(28, 27);
		this.ck_lamp1.TabIndex = 139;
		this.ck_lamp1.UseVisualStyleBackColor = true;
		this.ck_lamp7.AutoSize = true;
		this.ck_lamp7.Location = new System.Drawing.Point(381, 418);
		this.ck_lamp7.Margin = new System.Windows.Forms.Padding(6);
		this.ck_lamp7.Name = "ck_lamp7";
		this.ck_lamp7.Size = new System.Drawing.Size(28, 27);
		this.ck_lamp7.TabIndex = 163;
		this.ck_lamp7.UseVisualStyleBackColor = true;
		this.cb_speed2.FormattingEnabled = true;
		this.cb_speed2.Items.AddRange(new object[8] { "1", "2", "3", "4", "5", "6", "7", "8" });
		this.cb_speed2.Location = new System.Drawing.Point(26, 160);
		this.cb_speed2.Margin = new System.Windows.Forms.Padding(6);
		this.cb_speed2.Name = "cb_speed2";
		this.cb_speed2.Size = new System.Drawing.Size(92, 36);
		this.cb_speed2.TabIndex = 140;
		this.ck_flash7.AutoSize = true;
		this.ck_flash7.Location = new System.Drawing.Point(286, 418);
		this.ck_flash7.Margin = new System.Windows.Forms.Padding(6);
		this.ck_flash7.Name = "ck_flash7";
		this.ck_flash7.Size = new System.Drawing.Size(28, 27);
		this.ck_flash7.TabIndex = 162;
		this.ck_flash7.UseVisualStyleBackColor = true;
		this.cb_showmode2.FormattingEnabled = true;
		this.cb_showmode2.Location = new System.Drawing.Point(134, 160);
		this.cb_showmode2.Margin = new System.Windows.Forms.Padding(6);
		this.cb_showmode2.Name = "cb_showmode2";
		this.cb_showmode2.Size = new System.Drawing.Size(113, 36);
		this.cb_showmode2.TabIndex = 141;
		this.cb_showmode7.FormattingEnabled = true;
		this.cb_showmode7.Location = new System.Drawing.Point(134, 410);
		this.cb_showmode7.Margin = new System.Windows.Forms.Padding(6);
		this.cb_showmode7.Name = "cb_showmode7";
		this.cb_showmode7.Size = new System.Drawing.Size(113, 36);
		this.cb_showmode7.TabIndex = 161;
		this.ck_flash2.AutoSize = true;
		this.ck_flash2.Location = new System.Drawing.Point(286, 168);
		this.ck_flash2.Margin = new System.Windows.Forms.Padding(6);
		this.ck_flash2.Name = "ck_flash2";
		this.ck_flash2.Size = new System.Drawing.Size(28, 27);
		this.ck_flash2.TabIndex = 142;
		this.ck_flash2.UseVisualStyleBackColor = true;
		this.cb_speed7.FormattingEnabled = true;
		this.cb_speed7.Items.AddRange(new object[8] { "1", "2", "3", "4", "5", "6", "7", "8" });
		this.cb_speed7.Location = new System.Drawing.Point(26, 410);
		this.cb_speed7.Margin = new System.Windows.Forms.Padding(6);
		this.cb_speed7.Name = "cb_speed7";
		this.cb_speed7.Size = new System.Drawing.Size(92, 36);
		this.cb_speed7.TabIndex = 160;
		this.ck_lamp2.AutoSize = true;
		this.ck_lamp2.Location = new System.Drawing.Point(381, 168);
		this.ck_lamp2.Margin = new System.Windows.Forms.Padding(6);
		this.ck_lamp2.Name = "ck_lamp2";
		this.ck_lamp2.Size = new System.Drawing.Size(28, 27);
		this.ck_lamp2.TabIndex = 143;
		this.ck_lamp2.UseVisualStyleBackColor = true;
		this.cb_speed3.FormattingEnabled = true;
		this.cb_speed3.Items.AddRange(new object[8] { "1", "2", "3", "4", "5", "6", "7", "8" });
		this.cb_speed3.Location = new System.Drawing.Point(26, 210);
		this.cb_speed3.Margin = new System.Windows.Forms.Padding(6);
		this.cb_speed3.Name = "cb_speed3";
		this.cb_speed3.Size = new System.Drawing.Size(92, 36);
		this.cb_speed3.TabIndex = 144;
		this.cb_showmode3.FormattingEnabled = true;
		this.cb_showmode3.Location = new System.Drawing.Point(134, 210);
		this.cb_showmode3.Margin = new System.Windows.Forms.Padding(6);
		this.cb_showmode3.Name = "cb_showmode3";
		this.cb_showmode3.Size = new System.Drawing.Size(113, 36);
		this.cb_showmode3.TabIndex = 145;
		this.ck_flash3.AutoSize = true;
		this.ck_flash3.Location = new System.Drawing.Point(286, 218);
		this.ck_flash3.Margin = new System.Windows.Forms.Padding(6);
		this.ck_flash3.Name = "ck_flash3";
		this.ck_flash3.Size = new System.Drawing.Size(28, 27);
		this.ck_flash3.TabIndex = 146;
		this.ck_flash3.UseVisualStyleBackColor = true;
		this.ck_lamp6.AutoSize = true;
		this.ck_lamp6.Location = new System.Drawing.Point(381, 368);
		this.ck_lamp6.Margin = new System.Windows.Forms.Padding(6);
		this.ck_lamp6.Name = "ck_lamp6";
		this.ck_lamp6.Size = new System.Drawing.Size(28, 27);
		this.ck_lamp6.TabIndex = 159;
		this.ck_lamp6.UseVisualStyleBackColor = true;
		this.ck_lamp3.AutoSize = true;
		this.ck_lamp3.Location = new System.Drawing.Point(381, 218);
		this.ck_lamp3.Margin = new System.Windows.Forms.Padding(6);
		this.ck_lamp3.Name = "ck_lamp3";
		this.ck_lamp3.Size = new System.Drawing.Size(28, 27);
		this.ck_lamp3.TabIndex = 147;
		this.ck_lamp3.UseVisualStyleBackColor = true;
		this.ck_flash6.AutoSize = true;
		this.ck_flash6.Location = new System.Drawing.Point(286, 368);
		this.ck_flash6.Margin = new System.Windows.Forms.Padding(6);
		this.ck_flash6.Name = "ck_flash6";
		this.ck_flash6.Size = new System.Drawing.Size(28, 27);
		this.ck_flash6.TabIndex = 158;
		this.ck_flash6.UseVisualStyleBackColor = true;
		this.cb_speed4.FormattingEnabled = true;
		this.cb_speed4.Items.AddRange(new object[8] { "1", "2", "3", "4", "5", "6", "7", "8" });
		this.cb_speed4.Location = new System.Drawing.Point(26, 259);
		this.cb_speed4.Margin = new System.Windows.Forms.Padding(6);
		this.cb_speed4.Name = "cb_speed4";
		this.cb_speed4.Size = new System.Drawing.Size(92, 36);
		this.cb_speed4.TabIndex = 148;
		this.cb_showmode6.FormattingEnabled = true;
		this.cb_showmode6.Location = new System.Drawing.Point(134, 360);
		this.cb_showmode6.Margin = new System.Windows.Forms.Padding(6);
		this.cb_showmode6.Name = "cb_showmode6";
		this.cb_showmode6.Size = new System.Drawing.Size(113, 36);
		this.cb_showmode6.TabIndex = 157;
		this.cb_showmode4.FormattingEnabled = true;
		this.cb_showmode4.Location = new System.Drawing.Point(134, 259);
		this.cb_showmode4.Margin = new System.Windows.Forms.Padding(6);
		this.cb_showmode4.Name = "cb_showmode4";
		this.cb_showmode4.Size = new System.Drawing.Size(113, 36);
		this.cb_showmode4.TabIndex = 149;
		this.cb_speed6.FormattingEnabled = true;
		this.cb_speed6.Items.AddRange(new object[8] { "1", "2", "3", "4", "5", "6", "7", "8" });
		this.cb_speed6.Location = new System.Drawing.Point(26, 360);
		this.cb_speed6.Margin = new System.Windows.Forms.Padding(6);
		this.cb_speed6.Name = "cb_speed6";
		this.cb_speed6.Size = new System.Drawing.Size(92, 36);
		this.cb_speed6.TabIndex = 156;
		this.ck_flash4.AutoSize = true;
		this.ck_flash4.Location = new System.Drawing.Point(286, 269);
		this.ck_flash4.Margin = new System.Windows.Forms.Padding(6);
		this.ck_flash4.Name = "ck_flash4";
		this.ck_flash4.Size = new System.Drawing.Size(28, 27);
		this.ck_flash4.TabIndex = 150;
		this.ck_flash4.UseVisualStyleBackColor = true;
		this.ck_lamp4.AutoSize = true;
		this.ck_lamp4.Location = new System.Drawing.Point(381, 269);
		this.ck_lamp4.Margin = new System.Windows.Forms.Padding(6);
		this.ck_lamp4.Name = "ck_lamp4";
		this.ck_lamp4.Size = new System.Drawing.Size(28, 27);
		this.ck_lamp4.TabIndex = 151;
		this.ck_lamp4.UseVisualStyleBackColor = true;
		this.cb_speed5.FormattingEnabled = true;
		this.cb_speed5.Items.AddRange(new object[8] { "1", "2", "3", "4", "5", "6", "7", "8" });
		this.cb_speed5.Location = new System.Drawing.Point(26, 310);
		this.cb_speed5.Margin = new System.Windows.Forms.Padding(6);
		this.cb_speed5.Name = "cb_speed5";
		this.cb_speed5.Size = new System.Drawing.Size(92, 36);
		this.cb_speed5.TabIndex = 152;
		this.cb_showmode5.FormattingEnabled = true;
		this.cb_showmode5.Location = new System.Drawing.Point(134, 310);
		this.cb_showmode5.Margin = new System.Windows.Forms.Padding(6);
		this.cb_showmode5.Name = "cb_showmode5";
		this.cb_showmode5.Size = new System.Drawing.Size(113, 36);
		this.cb_showmode5.TabIndex = 153;
		this.ck_lamp5.AutoSize = true;
		this.ck_lamp5.Location = new System.Drawing.Point(381, 318);
		this.ck_lamp5.Margin = new System.Windows.Forms.Padding(6);
		this.ck_lamp5.Name = "ck_lamp5";
		this.ck_lamp5.Size = new System.Drawing.Size(28, 27);
		this.ck_lamp5.TabIndex = 155;
		this.ck_lamp5.UseVisualStyleBackColor = true;
		this.ck_flash5.AutoSize = true;
		this.ck_flash5.Location = new System.Drawing.Point(286, 318);
		this.ck_flash5.Margin = new System.Windows.Forms.Padding(6);
		this.ck_flash5.Name = "ck_flash5";
		this.ck_flash5.Size = new System.Drawing.Size(28, 27);
		this.ck_flash5.TabIndex = 154;
		this.ck_flash5.UseVisualStyleBackColor = true;
		this.FontsGroup.Controls.Add(this.font);
		this.FontsGroup.Controls.Add(this.rb_manual);
		this.FontsGroup.Controls.Add(this.btn_font_no);
		this.FontsGroup.Controls.Add(this.rb_auto);
		this.FontsGroup.Controls.Add(this.Btn_UpPasteText);
		this.FontsGroup.Controls.Add(this.btn_font_yes);
		this.FontsGroup.Controls.Add(this.TopOff);
		this.FontsGroup.Controls.Add(this.Btn_Preview);
		this.FontsGroup.Controls.Add(this.size);
		this.FontsGroup.Controls.Add(this.Btn_ClearImage);
		this.FontsGroup.Controls.Add(this.cb_FontSize);
		this.FontsGroup.Controls.Add(this.tb_Adjust);
		this.FontsGroup.Controls.Add(this.Btn_SavePic);
		this.FontsGroup.Controls.Add(this.cb_FontName);
		this.FontsGroup.Controls.Add(this.Btn_LoadPic);
		this.FontsGroup.Controls.Add(this.Btn_Down);
		this.FontsGroup.Controls.Add(this.ck_Bold);
		this.FontsGroup.Controls.Add(this.Btn_Up);
		this.FontsGroup.Controls.Add(this.ck_Italic);
		this.FontsGroup.Location = new System.Drawing.Point(914, 398);
		this.FontsGroup.Margin = new System.Windows.Forms.Padding(6);
		this.FontsGroup.Name = "FontsGroup";
		this.FontsGroup.Padding = new System.Windows.Forms.Padding(6);
		this.FontsGroup.Size = new System.Drawing.Size(589, 464);
		this.FontsGroup.TabIndex = 173;
		this.FontsGroup.TabStop = false;
		this.imgList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
		this.imgList.ImageSize = new System.Drawing.Size(16, 16);
		this.imgList.TransparentColor = System.Drawing.Color.Transparent;
		this.ofdFace.FileName = "openFileDialog1";
		this.ofdFace.Filter = "png|*.PNG";
		this.Btn_W.BackColor = System.Drawing.Color.Transparent;
		this.Btn_W.Image = BmpBadge.Properties.Resources.ffffffff;
		this.Btn_W.Location = new System.Drawing.Point(1422, 355);
		this.Btn_W.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_W.Name = "Btn_W";
		this.Btn_W.Size = new System.Drawing.Size(80, 40);
		this.Btn_W.TabIndex = 98;
		this.Btn_W.Tag = "7";
		this.Btn_W.UseVisualStyleBackColor = false;
		this.Btn_W.Click += new System.EventHandler(ColorBtn_Click);
		this.Btn_GB.BackColor = System.Drawing.Color.Transparent;
		this.Btn_GB.Image = BmpBadge.Properties.Resources.ff00ffff;
		this.Btn_GB.Location = new System.Drawing.Point(1422, 318);
		this.Btn_GB.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_GB.Name = "Btn_GB";
		this.Btn_GB.Size = new System.Drawing.Size(80, 40);
		this.Btn_GB.TabIndex = 99;
		this.Btn_GB.Tag = "3";
		this.Btn_GB.UseVisualStyleBackColor = false;
		this.Btn_GB.Click += new System.EventHandler(ColorBtn_Click);
		this.Btn_RB.BackColor = System.Drawing.Color.Transparent;
		this.Btn_RB.Image = BmpBadge.Properties.Resources.ffff00ff;
		this.Btn_RB.Location = new System.Drawing.Point(1422, 280);
		this.Btn_RB.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_RB.Name = "Btn_RB";
		this.Btn_RB.Size = new System.Drawing.Size(80, 40);
		this.Btn_RB.TabIndex = 100;
		this.Btn_RB.Tag = "5";
		this.Btn_RB.UseVisualStyleBackColor = false;
		this.Btn_RB.Click += new System.EventHandler(ColorBtn_Click);
		this.Btn_RG.BackColor = System.Drawing.Color.Transparent;
		this.Btn_RG.Image = BmpBadge.Properties.Resources.ffffff00;
		this.Btn_RG.Location = new System.Drawing.Point(1422, 242);
		this.Btn_RG.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_RG.Name = "Btn_RG";
		this.Btn_RG.Size = new System.Drawing.Size(80, 40);
		this.Btn_RG.TabIndex = 97;
		this.Btn_RG.Tag = "6";
		this.Btn_RG.UseVisualStyleBackColor = false;
		this.Btn_RG.Click += new System.EventHandler(ColorBtn_Click);
		this.Btn_B.BackColor = System.Drawing.Color.Transparent;
		this.Btn_B.Image = BmpBadge.Properties.Resources.ff0000ff;
		this.Btn_B.Location = new System.Drawing.Point(1422, 205);
		this.Btn_B.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_B.Name = "Btn_B";
		this.Btn_B.Size = new System.Drawing.Size(80, 40);
		this.Btn_B.TabIndex = 94;
		this.Btn_B.Tag = "1";
		this.Btn_B.UseVisualStyleBackColor = false;
		this.Btn_B.Click += new System.EventHandler(ColorBtn_Click);
		this.Btn_G.BackColor = System.Drawing.Color.Transparent;
		this.Btn_G.Image = BmpBadge.Properties.Resources.ff00ff00;
		this.Btn_G.Location = new System.Drawing.Point(1422, 166);
		this.Btn_G.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_G.Name = "Btn_G";
		this.Btn_G.Size = new System.Drawing.Size(80, 40);
		this.Btn_G.TabIndex = 95;
		this.Btn_G.Tag = "2";
		this.Btn_G.UseVisualStyleBackColor = false;
		this.Btn_G.Click += new System.EventHandler(ColorBtn_Click);
		this.Btn_R.BackColor = System.Drawing.Color.Transparent;
		this.Btn_R.FlatAppearance.BorderSize = 2;
		this.Btn_R.Image = BmpBadge.Properties.Resources.ffff0000;
		this.Btn_R.Location = new System.Drawing.Point(1422, 128);
		this.Btn_R.Margin = new System.Windows.Forms.Padding(6);
		this.Btn_R.Name = "Btn_R";
		this.Btn_R.Size = new System.Drawing.Size(80, 40);
		this.Btn_R.TabIndex = 96;
		this.Btn_R.Tag = "4";
		this.Btn_R.UseVisualStyleBackColor = false;
		this.Btn_R.Click += new System.EventHandler(ColorBtn_Click);
		this.pictureBox5.Image = (System.Drawing.Image)resources.GetObject("pictureBox5.Image");
		this.pictureBox5.Location = new System.Drawing.Point(48, 979);
		this.pictureBox5.Margin = new System.Windows.Forms.Padding(6);
		this.pictureBox5.Name = "pictureBox5";
		this.pictureBox5.Size = new System.Drawing.Size(24, 24);
		this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pictureBox5.TabIndex = 187;
		this.pictureBox5.TabStop = false;
		this.AllowDrop = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(192f, 192f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		this.AutoScroll = true;
		this.AutoSize = true;
		base.ClientSize = new System.Drawing.Size(1438, 966);
		base.Controls.Add(this.pic_Address);
		base.Controls.Add(this.pictureBox5);
		base.Controls.Add(this.TextGroup);
		base.Controls.Add(this.cmbAddress);
		base.Controls.Add(this.rb_white);
		base.Controls.Add(this.btnSendAddress);
		base.Controls.Add(this.rb_gb);
		base.Controls.Add(this.rb_rb);
		base.Controls.Add(this.rb_rg);
		base.Controls.Add(this.rb_blue);
		base.Controls.Add(this.rb_green);
		base.Controls.Add(this.rb_red);
		base.Controls.Add(this.lb_Document);
		base.Controls.Add(this.Btn_W);
		base.Controls.Add(this.Btn_GB);
		base.Controls.Add(this.Btn_RB);
		base.Controls.Add(this.Btn_RG);
		base.Controls.Add(this.Btn_B);
		base.Controls.Add(this.Btn_G);
		base.Controls.Add(this.Btn_R);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.MessageGropup);
		base.Controls.Add(this.menuStrip1);
		base.Controls.Add(this.panel3);
		base.Controls.Add(this.FontsGroup);
		base.Controls.Add(this.ParametersGroup);
		this.Font = new System.Drawing.Font("宋体", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this.menuStrip1;
		base.Margin = new System.Windows.Forms.Padding(8);
		base.MaximizeBox = false;
		base.Name = "MainForm";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Mini LED Display(Multi-Functional)";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(MainForm_FormClosing);
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(MainForm_FormClosed);
		base.Load += new System.EventHandler(BmpBadge_Load);
		base.Shown += new System.EventHandler(MainForm_Shown);
		this.MessageGropup.ResumeLayout(false);
		this.menuStrip1.ResumeLayout(false);
		this.menuStrip1.PerformLayout();
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.toolStrip1.ResumeLayout(false);
		this.toolStrip1.PerformLayout();
		this.panel3.ResumeLayout(false);
		this.panel3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pb_SpaceUsed).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pic_Address).EndInit();
		this.TextGroup.ResumeLayout(false);
		this.TextGroup.PerformLayout();
		this.ParametersGroup.ResumeLayout(false);
		this.ParametersGroup.PerformLayout();
		this.FontsGroup.ResumeLayout(false);
		this.FontsGroup.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	[DllImport("gdi32.dll")]
	private static extern bool BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);

	[DllImport("kernel32.dll")]
	private static extern int GetLocaleInfo(int d, int s, StringBuilder k, int dd);

	public MainForm()
	{
		InitializeComponent();
	}

	public string getTlsFileExtendName(int cardType)
	{
		string result = "";
		switch (cardType)
		{
		case 0:
			result = "-11";
			break;
		case 1:
			result = "-12";
			break;
		case 2:
			result = "-16";
			break;
		case 3:
			result = "-rgb12";
			break;
		case 4:
			result = "-rgb16";
			break;
		case 5:
			result = "-rgb11";
			break;
		}
		return result;
	}

	[DllImport("kernel32.dll")]
	public static extern int GetSystemDefaultLangID();

	[DllImport("kernel32.dll")]
	public static extern int GetUserDefaultUILanguage();

	[DllImport("kernel32.dll")]
	public static extern int GetUserDefaultLCID();

	[DllImport("kernel32.dll")]
	public static extern int GetOEMCP();

	private void BmpBadge_Load(object sender, EventArgs e)
	{
		try
		{
			BmpPixelShower.ImageMaxLenChanged += BmpPixelShower_ImageStateChanged;
			BmpPixelShower.ImageSizeChanged += BmpPixelShower_ImageSizeChanged;
			BmpPixelShower.ImageClick += BmpPixelShower_Click;
			ck_select[0] = ck_select0;
			ck_select[1] = ck_select1;
			ck_select[2] = ck_select2;
			ck_select[3] = ck_select3;
			ck_select[4] = ck_select4;
			ck_select[5] = ck_select5;
			ck_select[6] = ck_select6;
			ck_select[7] = ck_select7;
			ck_vFat[0] = ck_vFat0;
			ck_vFat[1] = ck_vFat1;
			ck_vFat[2] = ck_vFat2;
			ck_vFat[3] = ck_vFat3;
			ck_vFat[4] = ck_vFatl4;
			ck_vFat[5] = ck_vFat5;
			ck_vFat[6] = ck_vFat6;
			ck_vFat[7] = ck_vFat7;
			messageTextBoxes[0] = txt_message0;
			messageTextBoxes[1] = txt_message1;
			messageTextBoxes[2] = txt_message2;
			messageTextBoxes[3] = txt_message3;
			messageTextBoxes[4] = txt_message4;
			messageTextBoxes[5] = txt_message5;
			messageTextBoxes[6] = txt_message6;
			messageTextBoxes[7] = txt_message7;
			cb_speed[0] = cb_speed0;
			cb_speed[1] = cb_speed1;
			cb_speed[2] = cb_speed2;
			cb_speed[3] = cb_speed3;
			cb_speed[4] = cb_speed4;
			cb_speed[5] = cb_speed5;
			cb_speed[6] = cb_speed6;
			cb_speed[7] = cb_speed7;
			ck_flash[0] = ck_flash0;
			ck_flash[1] = ck_flash1;
			ck_flash[2] = ck_flash2;
			ck_flash[3] = ck_flash3;
			ck_flash[4] = ck_flash4;
			ck_flash[5] = ck_flash5;
			ck_flash[6] = ck_flash6;
			ck_flash[7] = ck_flash7;
			cb_showmode[0] = cb_showmode0;
			cb_showmode[1] = cb_showmode1;
			cb_showmode[2] = cb_showmode2;
			cb_showmode[3] = cb_showmode3;
			cb_showmode[4] = cb_showmode4;
			cb_showmode[5] = cb_showmode5;
			cb_showmode[6] = cb_showmode6;
			cb_showmode[7] = cb_showmode7;
			ck_lamp[0] = ck_lamp0;
			ck_lamp[1] = ck_lamp1;
			ck_lamp[2] = ck_lamp2;
			ck_lamp[3] = ck_lamp3;
			ck_lamp[4] = ck_lamp4;
			ck_lamp[5] = ck_lamp5;
			ck_lamp[6] = ck_lamp6;
			ck_lamp[7] = ck_lamp7;
			btn_font[0] = btn_font0;
			btn_font[1] = btn_font1;
			btn_font[2] = btn_font2;
			btn_font[3] = btn_font3;
			btn_font[4] = btn_font4;
			btn_font[5] = btn_font5;
			btn_font[6] = btn_font6;
			btn_font[7] = btn_font7;
			for (int i = 0; i < 8; i++)
			{
				messageTextBoxes[i].Enter += txt_message_Enter;
				messageTextBoxes[i].Leave += txt_message_Leave;
				messageTextBoxes[i].TextChanged += txt_message_TextChanged;
				btn_font[i].Click += btn_font_Click;
			}
			MenuItemList = new ToolStripMenuItem[18]
			{
				Btn_File, Btn_New, Btn_Open, Btn_Save, Btn_Saveas, Btn_Quit, Btn_Config, Btn_Option, Btn_Lan, Btn_Help,
				Btn_About, Btn_HelpDoc, Btn_Send_Menu, Btn_IgnAddr, Btn_WrAddr, Btn_SendAddr, Btn_SendAddress, Btn_Skin
			};
			ControlList = new Control[35]
			{
				MessageGropup, lb_select, lb_fall, lb_message, lb_speed, lb_showmode, lb_flash, lb_lamp, lb_font, btn_font0,
				btn_font0, btn_font_yes, btn_font_no, cb_showmode0, font, size, ck_Italic, ck_Bold, Btn_Preview, Btn_Preview,
				Btn_UpPasteText, Btn_ClearImage, Btn_LoadPic, Btn_SavePic, TopOff, lb_port, lb_brightness, Btn_Send, Btn_Exit, btnSendAddress,
				btnUsbSend, lb_Used, lb_filepath, rb_auto, rb_manual
			};
			AllocateSkinButtons();
			for (int i = 0; i < 999; i++)
			{
				cb_addr.Items.Add(i);
			}
			string[] portNames = SerialPort.GetPortNames();
			foreach (string item in portNames)
			{
				cb_SerialPortName.Items.Add(item);
			}
			if (cb_SerialPortName.Items.Count > 0)
			{
				cb_SerialPortName.SelectedIndex = 0;
			}
			LoadXML();
			int userDefaultUILanguage = GetUserDefaultUILanguage();
			switch (userDefaultUILanguage & 0xFF)
			{
			case 4:
				if (userDefaultUILanguage == 2052)
				{
					countryname = "CHS";
				}
				else
				{
					countryname = "CHT";
				}
				break;
			case 10:
				countryname = "SPA";
				break;
			case 17:
				countryname = "JPN";
				break;
			case 18:
				countryname = "KOR";
				break;
			case 1:
				countryname = "ARA";
				break;
			case 12:
				countryname = "FRE";
				break;
			case 9:
				countryname = "ENG";
				break;
			default:
				countryname = "ENG";
				break;
			}
			if (userDefaultUILanguage == 2054)
			{
				countryname = "POR";
			}
			if (userDefaultUILanguage == 3082)
			{
				countryname = "SPA";
			}
			LoadLanguagePackage(countryname);
			Getstrlang(countryname);
			TitleText = Text;
			for (int k = 0; k < GlobalManager.ConfigData.LanPair.GetLength(0); k++)
			{
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
				toolStripMenuItem.Text = GlobalManager.ConfigData.LanPair[k, 1];
				toolStripMenuItem.Tag = GlobalManager.ConfigData.LanPair[k, 0];
				toolStripMenuItem.Click += LanItem_Click;
				Btn_Lan.DropDownItems.Add(toolStripMenuItem);
			}
			CurrentSystemlanuage = strlang;
			myFontFamily = myFont.Families;
			for (int i = 0; i < myFont.Families.Length; i++)
			{
				if (myFont.Families[i].IsStyleAvailable(FontStyle.Regular))
				{
					cb_FontName.Items.Add(myFontFamily[i].Name.ToString());
				}
			}
			presentWorkFile = Application.StartupPath + "\\default" + getTlsFileExtendName(GlobalManager.ConfigData.CardType) + ".tls";
			if (File.Exists(presentWorkFile))
			{
				LoadDocumentData(presentWorkFile);
			}
			else
			{
				presentWorkFile = string.Empty;
			}
			lb_Document.Text = presentWorkFile;
			loadlib();
			RefreshCurrentForm(msgChange: true);
			sendthread = new Thread(sendArray);
			if (File.Exists(Application.StartupPath + "\\Skins\\SkinDef.txt"))
			{
				StreamReader streamReader = new StreamReader(Application.StartupPath + "\\Skins\\SkinDef.txt");
				string text = streamReader.ReadToEnd();
				skinEngine1.SkinFile = Application.StartupPath + "\\skins\\" + text;
				streamReader.Close();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("load:" + ex.Message.ToString());
		}
		finally
		{
			FontsGroup.Visible = false;
			RichTextBox[] array = messageTextBoxes;
			foreach (RichTextBox richTextBox in array)
			{
			}
		}
		FormLoadInit();
	}

	private void Skin_type_Click(object sender, EventArgs e)
	{
		skinEngine1.Active = true;
		ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
		skinEngine1.SkinFile = Application.StartupPath + "\\skins\\" + toolStripMenuItem.OwnerItem.Text + "\\" + toolStripMenuItem.Text + ".ssk";
		if (EnSendAddress)
		{
		}
		FileStream fileStream = new FileStream(Application.StartupPath + "\\Skins\\SkinDef.txt", FileMode.Create);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		streamWriter.Write(toolStripMenuItem.OwnerItem.Text + "\\" + toolStripMenuItem.Text + ".ssk");
		streamWriter.Flush();
		streamWriter.Close();
		fileStream.Close();
	}

	private void AllocateSkinButtons()
	{
		string[] files = Directory.GetFiles(Application.StartupPath, "*.ssk", SearchOption.AllDirectories);
		string text = null;
		ToolStripMenuItem toolStripMenuItem = null;
		ToolStripMenuItem toolStripMenuItem2 = null;
		string[] array = files;
		foreach (string path in array)
		{
			string directoryName = Path.GetDirectoryName(path);
			directoryName = directoryName.Substring(directoryName.LastIndexOf("\\") + 1, directoryName.Length - directoryName.LastIndexOf("\\") - 1);
			if (directoryName != text)
			{
				toolStripMenuItem = new ToolStripMenuItem();
				toolStripMenuItem.Text = directoryName;
				Btn_Skin.DropDownItems.Add(toolStripMenuItem);
				text = directoryName;
			}
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
			toolStripMenuItem2 = new ToolStripMenuItem();
			toolStripMenuItem2.Text = fileNameWithoutExtension;
			toolStripMenuItem2.Click += Skin_type_Click;
			toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
		}
	}

	private void BmpPixelShower_ImageSizeChanged(ImageSizeEventArgs e)
	{
		hImageScorll.LargeChange = e.Width;
		if (e.Width <= 21)
		{
			CurrentPreWidth = 21;
			return;
		}
		int num = e.Width >> 3 << 3;
		if (CurrentPreWidth > num)
		{
			CurrentPreWidth = num;
		}
	}

	private void BmpPixelShower_Click(MouseEventArgs e)
	{
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].ManualDraw = true;
	}

	private void BmpPixelShower_ImageStateChanged(ImageSingleValueEventArgs e)
	{
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MaxLen = e.Value;
		Btn_Preview.Enabled = e.Value > 0;
		DrawColorBar();
	}

	private void cb_Font_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			curTextbox.SelectionFont = new Font(cb_FontName.Text, Convert.ToInt32(cb_FontSize.Text), (FontStyle)((ck_Bold.Checked ? 1 : 0) | (ck_Italic.Checked ? 2 : 0)));
			curTextbox.Focus();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString());
			curTextbox.SelectionFont = new Font("SimSun", Convert.ToInt32(cb_FontSize.Text), (FontStyle)((ck_Bold.Checked ? 1 : 0) | (ck_Italic.Checked ? 2 : 0)));
			curTextbox.Focus();
		}
	}

	private void setPicPixel(int xoff, int yoff, int picNum, int picSize, Bitmap bmp, Color color)
	{
		Debug.Assert(picSize != 7 || picSize != 12);
		byte[] array = picSize switch
		{
			7 => Picarray1, 
			12 => Picarray, 
			_ => null, 
		};
		int num = picSize + 7 >> 3;
		for (int i = 0; i < picSize; i++)
		{
			int num2 = num;
			for (int j = 0; j < num2; j++)
			{
				byte b = array[picNum * num2 * picSize + i * num2 + j];
				for (int k = 0; k < 8; k++)
				{
					if ((b & 0x80) != 0)
					{
						bmp.SetPixel(xoff + j * 8 + k, i + yoff, color);
					}
					b <<= 1;
				}
			}
		}
	}

	private void displayone(int linen, int realdots_line, int stro, Bitmap bmap, Color co)
	{
		int num = (realdots_line + 7) / 8;
		for (int i = 0; i < linen; i++)
		{
			int num2 = realdots_line;
			for (int j = 0; j < num; j++)
			{
				byte b = myBuf[i * num + j];
				int num3 = i - GlobalManager.ConfigData.TopOffset;
				if (GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont)
				{
					num3 = i;
				}
				for (int k = 0; k < 8; k++)
				{
					if (num3 >= 0 && num3 < bmap.Height)
					{
						if ((b & 0x80) != 0)
						{
							bmap.SetPixel(stro + j * 8 + k, num3, co);
						}
						else
						{
							bmap.SetPixel(stro + j * 8 + k, num3, Color.Black);
						}
						b <<= 1;
						num2--;
						if (num2 == 0)
						{
							break;
						}
					}
				}
			}
		}
	}

	private void UpPasteText_Click(object sender, EventArgs e)
	{
		SymbolToPic(varletters: false);
		BmpPixelShower.PixelDrawDatas = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].DataList;
		BmpPixelShower.MaxLen = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MaxLen;
		BmpPixelShower.Refresh();
	}

	private void SymbolToPic(bool varletters)
	{
		int num = 11;
		switch (GlobalManager.ConfigData.CardType)
		{
		case 0:
			num = 11;
			break;
		case 1:
			num = 12;
			break;
		case 2:
			num = 16;
			break;
		case 3:
			num = 12;
			break;
		case 4:
			num = 16;
			break;
		}
		Encoding aSCII = Encoding.ASCII;
		string text = curTextbox.Text;
		string text2 = ((!IsColor) ? curTextbox.Text.ToString() : curTextbox.Rtf.ToString());
		text2 = text2.Replace("\r\n", "");
		int num2 = ((cb_FontSize.Text != "") ? int.Parse(cb_FontSize.Text.ToString()) : 12);
		int num3 = 4096;
		int currentImageHeight = CurrentImageHeight;
		Bitmap bitmap = new Bitmap(num3, currentImageHeight + 24);
		Font font = new Font(cb_FontName.Text, Convert.ToInt32(cb_FontSize.Text), (FontStyle)((ck_Bold.Checked ? 1 : 0) | (ck_Italic.Checked ? 2 : 0)), GraphicsUnit.Pixel);
		SolidBrush solidBrush = new SolidBrush(Color.Black);
		StringFormat genericTypographic = StringFormat.GenericTypographic;
		genericTypographic.LineAlignment = StringAlignment.Near;
		genericTypographic.Alignment = StringAlignment.Near;
		int num4 = font.Height;
		Graphics graphics = Graphics.FromImage(bitmap);
		graphics.Clear(Color.Black);
		graphics.TextRenderingHint = TextRenderingHint.SystemDefault;
		graphics.CompositingQuality = CompositingQuality.Default;
		graphics.SmoothingMode = SmoothingMode.None;
		Bitmap bitmap2 = new Bitmap(4096, 64);
		Font font2 = new Font(cb_FontName.Text, Convert.ToInt32(cb_FontSize.Text), (FontStyle)((ck_Bold.Checked ? 1 : 0) | (ck_Italic.Checked ? 2 : 0)), GraphicsUnit.Pixel);
		SolidBrush solidBrush2 = new SolidBrush(Color.Black);
		StringFormat genericTypographic2 = StringFormat.GenericTypographic;
		genericTypographic.LineAlignment = StringAlignment.Near;
		genericTypographic.Alignment = StringAlignment.Near;
		int num5 = font2.Height;
		Graphics graphics2 = Graphics.FromImage(bitmap2);
		graphics2.Clear(Color.Black);
		graphics2.TextRenderingHint = TextRenderingHint.SystemDefault;
		graphics2.CompositingQuality = CompositingQuality.Default;
		graphics2.SmoothingMode = SmoothingMode.None;
		if (varletters)
		{
			Graphics graphics3 = Graphics.FromImage(bitmap);
			IntPtr hdc = graphics3.GetHdc();
			graphics3.ReleaseHdc(hdc);
			bitmap.Save("out.bmp", ImageFormat.Bmp);
		}
		else if (IsColor)
		{
			float num6 = 0f;
			float num7 = 0f;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic);
			PointF pointF = new PointF(0f, 0f);
			stringFormat.Trimming = StringTrimming.None;
			stringFormat.FormatFlags = StringFormatFlags.MeasureTrailingSpaces;
			graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
			ColorTextConverter.ConvertRtf(text2, strlang);
			byte[] array = new byte[200];
			strlang = "";
			ushort num12 = 0;
			int num13 = 0;
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			foreach (ColorTextPair colorPair in ColorTextConverter.ColorPairs)
			{
				array = Encoding.Unicode.GetBytes(colorPair.text);
				for (int i = 0; i < array.Length; i += 2)
				{
					num12 = Convert.ToUInt16(array[i + 1]);
					num12 *= 256;
					num12 += Convert.ToUInt16(array[i]);
					if (num12 >= 19968 && num12 <= 40895)
					{
						num15++;
					}
					else if (num12 >= 12288 && num12 < 12543)
					{
						num13++;
					}
					else if (num12 >= 44032 && num12 <= 55215)
					{
						num14++;
					}
					else if (num12 < 128)
					{
						num18++;
					}
					else
					{
						num17++;
					}
				}
			}
			strlang = "";
			if (num17 == 0)
			{
				if (num13 != 0)
				{
					strlang = "JPK";
				}
				else if (num14 != 0)
				{
					strlang = "KRK";
				}
				else if (num15 != 0)
				{
					strlang = "HZK";
				}
				else if (num16 != 0)
				{
					strlang = "TWK";
				}
				else if (num18 != 0)
				{
					strlang = "HZK";
				}
				if (num15 != 0 && num14 != 0)
				{
					strlang = "";
				}
				else if (num14 != 0 && num13 != 0)
				{
					strlang = "";
				}
				else if (num13 + num14 + num15 == 0 && num18 != 0)
				{
					strlang = "HZK";
				}
				else if (num17 != 0)
				{
					strlang = "";
				}
			}
			if (!(strlang == "KRK") && !(strlang == "JPK") && !(strlang == "HZK") && !(strlang == "TWK") && curTextbox.Text.ToString().Length >= 1)
			{
				GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont = false;
				IsFontBtn[CurrentMessageIndex] = false;
				btn_font[CurrentMessageIndex].Text = rb_manual.Text;
			}
			if (GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont)
			{
				foreach (ColorTextPair colorPair2 in ColorTextConverter.ColorPairs)
				{
					if (strlang == "HZK")
					{
						myTem = Encoding.GetEncoding("gb2312").GetBytes(colorPair2.text);
					}
					else if (strlang == "TWK")
					{
						myTem = Encoding.GetEncoding("BIG5").GetBytes(colorPair2.text);
					}
					else if (strlang == "KRK")
					{
						myTem = Encoding.GetEncoding("ks_c_5601-1987").GetBytes(colorPair2.text);
					}
					else if (strlang == "JPK")
					{
						myTem = Encoding.GetEncoding("shift-jis").GetBytes(colorPair2.text);
					}
					else
					{
						myTem = Encoding.GetEncoding("gb2312").GetBytes(colorPair2.text);
					}
					for (int j = 0; j < myTem.Length; j++)
					{
						if (myTem[j] > 127)
						{
							num10 = (myTem[j] - 128 - 1) * 191 + myTem[j + 1] - 64;
							j++;
							if (GlobalManager.ConfigData.ShowHeight >= 16)
							{
								for (int k = 0; k < 32; k++)
								{
									if (GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].vFlat)
									{
										if (strlang == "HZK")
										{
											myBuf[k] = myData16V[num10 * 32 + k];
										}
										else if (strlang == "TWK")
										{
											myBuf[k] = myDataT16V[num10 * 32 + k];
										}
										else if (strlang == "KRK")
										{
											myBuf[k] = myDataH16V[num10 * 32 + k];
										}
										else if (strlang == "JPK")
										{
											myBuf[k] = myDataJ16V[num10 * 32 + k];
										}
										else
										{
											myBuf[k] = myData16V[num10 * 32 + k];
										}
									}
									else if (strlang == "HZK")
									{
										myBuf[k] = myData16[num10 * 32 + k];
									}
									else if (strlang == "TWK")
									{
										myBuf[k] = myDataT16[num10 * 32 + k];
									}
									else if (strlang == "KRK")
									{
										myBuf[k] = myDataH16[num10 * 32 + k];
									}
									else if (strlang == "JPK")
									{
										myBuf[k] = myDataJ16[num10 * 32 + k];
									}
									else
									{
										myBuf[k] = myData16[num10 * 32 + k];
									}
								}
								displayone(16, 16, num8, bitmap, ColorTextConverter.txtcolors[colorPair2.colorindex]);
								num9 = 16;
							}
							else if (GlobalManager.ConfigData.ShowHeight < 16 && GlobalManager.ConfigData.ShowHeight >= 12)
							{
								for (int k = 0; k < 24; k++)
								{
									if (GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].vFlat)
									{
										if (strlang == "HZK")
										{
											myBuf[k] = myData12V[num10 * 24 + k];
										}
										else if (strlang == "TWK")
										{
											myBuf[k] = myDataT12V[num10 * 24 + k];
										}
										else if (strlang == "KRK")
										{
											myBuf[k] = myDataH12V[num10 * 24 + k];
										}
										else if (strlang == "JPK")
										{
											myBuf[k] = myDataJ12V[num10 * 24 + k];
										}
										else
										{
											myBuf[k] = myData12V[num10 * 24 + k];
										}
									}
									else if (strlang == "HZK")
									{
										myBuf[k] = myData12[num10 * 24 + k];
									}
									else if (strlang == "TWK")
									{
										myBuf[k] = myDataT12[num10 * 24 + k];
									}
									else if (strlang == "KRK")
									{
										myBuf[k] = myDataH12[num10 * 24 + k];
									}
									else if (strlang == "JPK")
									{
										myBuf[k] = myDataJ12[num10 * 24 + k];
									}
									else
									{
										myBuf[k] = myData12[num10 * 24 + k];
									}
								}
								displayone(12, 12, num8, bitmap, ColorTextConverter.txtcolors[colorPair2.colorindex]);
								num9 = 12;
							}
							else if (GlobalManager.ConfigData.ShowHeight == 11)
							{
								for (int k = 0; k < 22; k++)
								{
									if (GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].vFlat)
									{
										if (strlang == "HZK")
										{
											myBuf[k] = myData11V[num10 * 22 + k];
										}
										else if (strlang == "TWK")
										{
											myBuf[k] = myDataT11V[num10 * 22 + k];
										}
										else if (strlang == "KRK")
										{
											myBuf[k] = myDataH11V[num10 * 22 + k];
										}
										else if (strlang == "JPK")
										{
											myBuf[k] = myDataJ11V[num10 * 22 + k];
										}
										else
										{
											myBuf[k] = myData11V[num10 * 22 + k];
										}
									}
									else if (strlang == "HZK")
									{
										myBuf[k] = myData11[num10 * 22 + k];
									}
									else if (strlang == "TWK")
									{
										myBuf[k] = myDataT11[num10 * 22 + k];
									}
									else if (strlang == "KRK")
									{
										myBuf[k] = myDataH11[num10 * 22 + k];
									}
									else if (strlang == "JPK")
									{
										myBuf[k] = myDataJ11[num10 * 22 + k];
									}
									else
									{
										myBuf[k] = myData11[num10 * 22 + k];
									}
								}
								displayone(11, 11, num8, bitmap, ColorTextConverter.txtcolors[colorPair2.colorindex]);
								num9 = 11;
							}
						}
						else if (myTem[j] == 126)
						{
							if (j < myTem.Length - 1 && ((myTem[j + 1] > 47 && myTem[j + 1] < 58) || (myTem[j + 1] > 96 && myTem[j + 1] < 103)))
							{
								if (myTem[j + 1] > 47 && myTem[j + 1] < 58)
								{
									num10 = myTem[j + 1] - 48;
								}
								else if (myTem[j + 1] > 96 && myTem[j + 1] < 103)
								{
									num10 = myTem[j + 1] - 97 + 10;
								}
								j++;
								if (num == 7)
								{
									for (int k = 0; k < 7; k++)
									{
										myBuf[k] = Picarray1[num10 * 7 + k];
									}
									num8 += 7;
									displayone(7, 7, num8, bitmap, ColorTextConverter.txtcolors[colorPair2.colorindex]);
								}
								if (num == 11)
								{
									for (int k = 0; k < 22; k++)
									{
										myBuf[k] = Picarray11[num10 * 22 + k];
									}
									displayone(11, 11, num8, bitmap, ColorTextConverter.txtcolors[colorPair2.colorindex]);
									num8 += 11;
								}
								if (num == 12)
								{
									for (int k = 0; k < 24; k++)
									{
										myBuf[k] = Picarray[num10 * 24 + k];
									}
									displayone(12, 12, num8, bitmap, ColorTextConverter.txtcolors[colorPair2.colorindex]);
									num8 += 12;
								}
								if (num == 16)
								{
									for (int k = 0; k < 32; k++)
									{
										myBuf[k] = Picarray16[num10 * 32 + k];
									}
									displayone(16, 16, num8, bitmap, ColorTextConverter.txtcolors[colorPair2.colorindex]);
									num8 += 16;
								}
								continue;
							}
						}
						else
						{
							if (GlobalManager.ConfigData.ShowHeight >= 16)
							{
								for (int k = 0; k < 16; k++)
								{
									myBuf[k] = myAsc16[myTem[j] * 16 + k];
								}
								displayone(16, 8, num8, bitmap, ColorTextConverter.txtcolors[colorPair2.colorindex]);
							}
							else if (GlobalManager.ConfigData.ShowHeight < 16 && GlobalManager.ConfigData.ShowHeight >= 12)
							{
								for (int k = 0; k < 12; k++)
								{
									myBuf[k] = myAsc12[myTem[j] * 12 + k];
								}
								displayone(12, 8, num8, bitmap, ColorTextConverter.txtcolors[colorPair2.colorindex]);
							}
							else if (GlobalManager.ConfigData.ShowHeight == 11)
							{
								for (int k = 0; k < 11; k++)
								{
									myBuf[k] = myAsc11[myTem[j] * 11 + k];
								}
								displayone(11, 8, num8, bitmap, ColorTextConverter.txtcolors[colorPair2.colorindex]);
							}
							num9 = 8;
						}
						num8 += num9;
					}
				}
			}
			else
			{
				int num19 = 0;
				foreach (ColorTextPair colorPair3 in ColorTextConverter.ColorPairs)
				{
					string text3 = colorPair3.text;
					Color color = ColorTextConverter.txtcolors[colorPair3.colorindex];
					for (int j = 0; j < text3.Length; j++)
					{
						if (text3[j] == '~' && j + 1 < text3.Length && text3[j + 1] >= '0' && text3[j + 1] <= '9')
						{
							setPicPixel(num19, (!GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont) ? (-GlobalManager.ConfigData.TopOffset) : 0, getPicNum(text3[j + 1]), num, bitmap2, color);
							j++;
							num19 += num + 1;
							continue;
						}
						int num20 = 0;
						int startIndex = j;
						for (; j < text3.Length; j++)
						{
							if (text3[j] == '~' && j + 1 < text3.Length && text3[j + 1] >= '0' && text3[j + 1] <= '9')
							{
								j--;
								break;
							}
							num20++;
						}
						graphics2.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
						string s = text3.Substring(startIndex, num20);
						SizeF sizeF = graphics2.MeasureString(s, font2, 4096, genericTypographic2);
						graphics2.DrawString(s, font2, new SolidBrush(color), new Rectangle(num19, (!GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont) ? (-GlobalManager.ConfigData.TopOffset) : 0, Convert.ToInt32(Math.Ceiling(sizeF.Width)) + 1, Convert.ToInt32(Math.Round(sizeF.Height)) + 1), genericTypographic2);
						num19 += Convert.ToInt32(Math.Round(sizeF.Width));
					}
				}
				bitmap = bitmap2;
			}
		}
		else
		{
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			byte[] array = new byte[200];
			strlang = "";
			ushort num12 = 0;
			int num13 = 0;
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			array = Encoding.Unicode.GetBytes(text2);
			for (int i = 0; i < array.Length; i += 2)
			{
				num12 = Convert.ToUInt16(array[i + 1]);
				num12 *= 256;
				num12 += Convert.ToUInt16(array[i]);
				if ((num12 >= 19968 && num12 <= 40895) || num12 >= 65280)
				{
					num15++;
				}
				else if (num12 >= 12288 && num12 < 12543)
				{
					num13++;
				}
				else if (num12 >= 44032 && num12 <= 55215)
				{
					num14++;
				}
				else if (num12 < 128)
				{
					num18++;
				}
				else
				{
					num17++;
				}
			}
			strlang = "";
			if (num17 == 0)
			{
				if (num13 != 0)
				{
					strlang = "JPK";
				}
				else if (num14 != 0)
				{
					strlang = "KRK";
				}
				else if (num15 != 0)
				{
					strlang = "HZK";
				}
				else if (num16 != 0)
				{
					strlang = "TWK";
				}
				else if (num18 != 0)
				{
					strlang = "HZK";
				}
				if (num15 != 0 && num14 != 0 && num16 != 0)
				{
					strlang = "";
				}
				else if (num14 != 0 && num13 != 0)
				{
					strlang = "";
				}
				else if (num13 + num14 + num15 + num16 == 0 && num18 != 0)
				{
					strlang = "HZK";
				}
				else if (num17 != 0)
				{
					strlang = "";
				}
			}
			if (!(strlang == "KRK") && !(strlang == "JPK") && !(strlang == "HZK") && !(strlang == "TWK") && curTextbox.Text.ToString().Length >= 1)
			{
				GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont = false;
				IsFontBtn[CurrentMessageIndex] = false;
				btn_font[CurrentMessageIndex].Text = rb_manual.Text;
			}
			if (GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont)
			{
				if (strlang == "HZK")
				{
					myTem = Encoding.GetEncoding("gb2312").GetBytes(text2);
				}
				else if (strlang == "TWK")
				{
					myTem = Encoding.GetEncoding("BIG5").GetBytes(text2);
				}
				else if (strlang == "KRK")
				{
					myTem = Encoding.GetEncoding("ks_c_5601-1987").GetBytes(text2);
				}
				else if (strlang == "JPK")
				{
					myTem = Encoding.GetEncoding("shift-jis").GetBytes(text2);
				}
				else
				{
					myTem = Encoding.GetEncoding("gb2312").GetBytes(text2);
				}
				for (int j = 0; j < myTem.Length; j++)
				{
					if (myTem[j] > 127)
					{
						num10 = (myTem[j] - 128 - 1) * 191 + myTem[j + 1] - 64;
						j++;
						if (GlobalManager.ConfigData.ShowHeight >= 16)
						{
							for (int k = 0; k < 32; k++)
							{
								if (GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].vFlat)
								{
									if (strlang == "HZK")
									{
										myBuf[k] = myData16V[num10 * 32 + k];
									}
									else if (strlang == "TWK")
									{
										myBuf[k] = myDataT16V[num10 * 32 + k];
									}
									else if (strlang == "KRK")
									{
										myBuf[k] = myDataH16V[num10 * 32 + k];
									}
									else if (strlang == "JPK")
									{
										myBuf[k] = myDataJ16V[num10 * 32 + k];
									}
									else
									{
										myBuf[k] = myData16V[num10 * 32 + k];
									}
								}
								else if (strlang == "HZK")
								{
									myBuf[k] = myData16[num10 * 32 + k];
								}
								else if (strlang == "TWK")
								{
									myBuf[k] = myDataT16[num10 * 32 + k];
								}
								else if (strlang == "KRK")
								{
									myBuf[k] = myDataH16[num10 * 32 + k];
								}
								else if (strlang == "JPK")
								{
									myBuf[k] = myDataJ16[num10 * 32 + k];
								}
								else
								{
									myBuf[k] = myData16[num10 * 32 + k];
								}
							}
							displayone(16, 16, num8, bitmap, Color.White);
							num9 = 16;
						}
						else if (GlobalManager.ConfigData.ShowHeight < 16 && GlobalManager.ConfigData.ShowHeight >= 12)
						{
							for (int k = 0; k < 24; k++)
							{
								if (GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].vFlat)
								{
									if (strlang == "HZK")
									{
										myBuf[k] = myData12V[num10 * 24 + k];
									}
									else if (strlang == "TWK")
									{
										myBuf[k] = myDataT12V[num10 * 24 + k];
									}
									else if (strlang == "KRK")
									{
										myBuf[k] = myDataH12V[num10 * 24 + k];
									}
									else if (strlang == "JPK")
									{
										myBuf[k] = myDataJ12V[num10 * 24 + k];
									}
									else
									{
										myBuf[k] = myData12V[num10 * 24 + k];
									}
								}
								else if (strlang == "HZK")
								{
									myBuf[k] = myData12[num10 * 24 + k];
								}
								else if (strlang == "TWK")
								{
									myBuf[k] = myDataT12[num10 * 24 + k];
								}
								else if (strlang == "KRK")
								{
									myBuf[k] = myDataH12[num10 * 24 + k];
								}
								else if (strlang == "JPK")
								{
									myBuf[k] = myDataJ12[num10 * 24 + k];
								}
								else
								{
									myBuf[k] = myData12[num10 * 24 + k];
								}
							}
							displayone(12, 12, num8, bitmap, Color.White);
							num9 = 12;
						}
						else if (GlobalManager.ConfigData.ShowHeight == 11)
						{
							for (int k = 0; k < 22; k++)
							{
								if (GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].vFlat)
								{
									if (strlang == "HZK")
									{
										myBuf[k] = myData11V[num10 * 22 + k];
									}
									else if (strlang == "TWK")
									{
										myBuf[k] = myDataT11V[num10 * 22 + k];
									}
									else if (strlang == "KRK")
									{
										myBuf[k] = myDataH11V[num10 * 22 + k];
									}
									else if (strlang == "JPK")
									{
										myBuf[k] = myDataJ11V[num10 * 22 + k];
									}
									else
									{
										myBuf[k] = myData11V[num10 * 22 + k];
									}
								}
								else if (strlang == "HZK")
								{
									myBuf[k] = myData11[num10 * 22 + k];
								}
								else if (strlang == "TWK")
								{
									myBuf[k] = myDataT11[num10 * 22 + k];
								}
								else if (strlang == "KRK")
								{
									myBuf[k] = myDataH11[num10 * 22 + k];
								}
								else if (strlang == "JPK")
								{
									myBuf[k] = myDataJ11[num10 * 22 + k];
								}
								else
								{
									myBuf[k] = myData11[num10 * 22 + k];
								}
							}
							displayone(11, 11, num8, bitmap, Color.White);
							num9 = 11;
						}
					}
					else if (myTem[j] == 126)
					{
						if (j < myTem.Length - 1 && ((myTem[j + 1] > 47 && myTem[j + 1] < 58) || (myTem[j + 1] > 96 && myTem[j + 1] < 103)))
						{
							if (myTem[j + 1] > 47 && myTem[j + 1] < 58)
							{
								num10 = myTem[j + 1] - 48;
							}
							else if (myTem[j + 1] > 96 && myTem[j + 1] < 103)
							{
								num10 = myTem[j + 1] - 97 + 10;
							}
							j++;
							if (num == 7)
							{
								for (int k = 0; k < 7; k++)
								{
									myBuf[k] = Picarray1[num10 * 7 + k];
								}
								num8 += 7;
								displayone(7, 7, num8, bitmap, Color.White);
							}
							if (num == 11)
							{
								for (int k = 0; k < 22; k++)
								{
									myBuf[k] = Picarray11[num10 * 22 + k];
								}
								displayone(11, 11, num8, bitmap, Color.White);
								num8 += 11;
							}
							if (num == 12)
							{
								for (int k = 0; k < 24; k++)
								{
									myBuf[k] = Picarray[num10 * 24 + k];
								}
								displayone(12, 12, num8, bitmap, Color.White);
								num8 += 12;
							}
							if (num == 16)
							{
								for (int k = 0; k < 32; k++)
								{
									myBuf[k] = Picarray16[num10 * 32 + k];
								}
								displayone(16, 16, num8, bitmap, Color.White);
								num8 += 16;
							}
							continue;
						}
					}
					else
					{
						if (GlobalManager.ConfigData.ShowHeight >= 16)
						{
							for (int k = 0; k < 16; k++)
							{
								myBuf[k] = myAsc16[myTem[j] * 16 + k];
							}
							displayone(16, 8, num8, bitmap, Color.White);
						}
						else if (GlobalManager.ConfigData.ShowHeight < 16 && GlobalManager.ConfigData.ShowHeight >= 12)
						{
							for (int k = 0; k < 12; k++)
							{
								myBuf[k] = myAsc12[myTem[j] * 12 + k];
							}
							displayone(12, 8, num8, bitmap, Color.White);
						}
						else if (GlobalManager.ConfigData.ShowHeight == 11)
						{
							for (int k = 0; k < 11; k++)
							{
								myBuf[k] = myAsc11[myTem[j] * 11 + k];
							}
							displayone(11, 8, num8, bitmap, Color.White);
						}
						num9 = 8;
					}
					num8 += num9;
				}
			}
			else
			{
				int num21 = 0;
				int fontSize = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].FontSize;
				for (int j = 0; j < text2.Length; j++)
				{
					if (text2[j] == '~' && j + 1 < text2.Length && text2[j + 1] >= '0' && text2[j + 1] <= '9')
					{
						setPicPixel(num21, (!GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont) ? (-GlobalManager.ConfigData.TopOffset) : 0, getPicNum(text2[j + 1]), num, bitmap2, Color.White);
						j++;
						num21 += num + 1;
						continue;
					}
					int num20 = 0;
					int startIndex = j;
					for (; j < text2.Length; j++)
					{
						if (text2[j] == '~' && j + 1 < text2.Length && text2[j + 1] >= '0' && text2[j + 1] <= '9')
						{
							j--;
							break;
						}
						num20++;
					}
					graphics2.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
					string s = text2.Substring(startIndex, num20);
					SizeF sizeF = graphics2.MeasureString(s, font2, 4096, genericTypographic2);
					graphics2.DrawString(s, font2, Brushes.White, new Rectangle(num21, (!GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont) ? (-GlobalManager.ConfigData.TopOffset) : 0, Convert.ToInt32(Math.Ceiling(sizeF.Width)) + 1, Convert.ToInt32(Math.Round(sizeF.Height)) + 1), genericTypographic2);
					bitmap2.Save("Simple.bmp", ImageFormat.Bmp);
					num21 += Convert.ToInt32(Math.Round(sizeF.Width));
				}
				bitmap = bitmap2;
			}
		}
		Color white = Color.White;
		bitmap.Save("outppppp.bmp", ImageFormat.Bmp);
		CurrentBmp = bitmap;
		int num22 = PickPixels(bitmap, 1);
		num22 = num22 + 7 >> 3 << 3;
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].StringBitmap = bitmap;
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].CurrBitmap = bitmap;
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].ManualDraw = false;
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MaxLen = num22;
	}

	private static int getPicNum(char c)
	{
		if (c >= '0' && c <= '9')
		{
			return c - 48;
		}
		if (c >= 'a' && c <= 'z')
		{
			return c - 97 + 10;
		}
		return 0;
	}

	private int PickPixels(Bitmap Bmp, int type, int xoffset = 0, bool gif = false)
	{
		xoffset /= 8;
		int num;
		int num2;
		int num3;
		if (IsColor)
		{
			GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].DataList.Clear();
			BmpPixelShower.ClearImage();
			num = 0;
			num2 = CurrentMessageIndex * 512;
			num3 = 0;
			for (int i = 0; i < Bmp.Height && i < CurrentImageHeight; i++)
			{
				for (int j = 0; j < Bmp.Width && j < 4096; j++)
				{
					num3 = j / 8;
					Color pixel = Bmp.GetPixel(j, i);
					GlobalManager.ConfigData.Picdata[i, num2 + num3] <<= 1;
					GlobalManager.ConfigData.PicReddata[i, num2 + num3] <<= 1;
					GlobalManager.ConfigData.PicGreendata[i, num2 + num3] <<= 1;
					GlobalManager.ConfigData.PicBluedata[i, num2 + num3] <<= 1;
					if (pixel.R > 127)
					{
						GlobalManager.ConfigData.PicReddata[i, num2 + num3]++;
					}
					if (pixel.G > 127)
					{
						GlobalManager.ConfigData.PicGreendata[i, num2 + num3]++;
					}
					if (pixel.B > 127)
					{
						GlobalManager.ConfigData.PicBluedata[i, num2 + num3]++;
					}
					if (pixel.R > 127 || pixel.G > 127 || pixel.B > 127)
					{
						num = Math.Max(num, j + 1);
						GlobalManager.ConfigData.Picdata[i, num2 + num3]++;
					}
				}
			}
			Bmp.Dispose();
			return num;
		}
		if (xoffset == 0)
		{
			GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].DataList.Clear();
		}
		BmpPixelShower.ClearImage();
		int num4 = Bmp.Width + 7 >> 3 << 3;
		num = 0;
		num2 = CurrentMessageIndex * 512;
		num3 = 0;
		for (int i = 0; i < Bmp.Height && i < CurrentImageHeight; i++)
		{
			for (int j = 0; j < num4 && j < 4096; j++)
			{
				num3 = j / 8;
				GlobalManager.ConfigData.Picdata[i, xoffset + num2 + num3] <<= 1;
				if (j >= Bmp.Width)
				{
					continue;
				}
				Color pixel = Bmp.GetPixel(j, i);
				if (pixel.R > 128 && pixel.G > 128 && pixel.B > 128)
				{
					if (type == 1)
					{
						num = Math.Max(num, j + 1);
						GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].DataList.Add(new PixelCordinate((short)(j + xoffset), (short)i, 1));
						GlobalManager.ConfigData.Picdata[i, xoffset + num2 + num3]++;
					}
				}
				else if (type == 0)
				{
					num = Math.Max(num, j + 1);
					GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].DataList.Add(new PixelCordinate((short)j, (short)i, 1));
					GlobalManager.ConfigData.Picdata[i, xoffset + num2 + num3]++;
				}
			}
		}
		Bmp.Dispose();
		return num;
	}

	private void cb_blockmode_SelectedIndexChanged(object sender, EventArgs e)
	{
		BmpPixelShower.Refresh();
	}

	private void ClearImage_Click(object sender, EventArgs e)
	{
		BmpPixelShower.ClearImage();
	}

	private void hImageScorll_ValueChanged(object sender, EventArgs e)
	{
		BmpPixelShower.CurrentImageOffset = hImageScorll.Value;
		BmpPixelShower.Refresh();
	}

	private void Btn_SavePic_Click(object sender, EventArgs e)
	{
		int num = 0;
		if ((num = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MaxLen) == 0)
		{
			MessageBox.Show("当前无可保存位图", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "Picture(*.bmp)|*.bmp";
		saveFileDialog.ShowDialog();
		if (!(saveFileDialog.FileName != string.Empty))
		{
			return;
		}
		Bitmap bitmap;
		Bitmap bitmap2;
		byte b;
		if (!IsColor)
		{
			bitmap = (Bitmap)GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].StringBitmap;
			bitmap2 = new Bitmap(num, CurrentImageHeight);
			num = num / 8 + ((num % 8 > 0) ? 1 : 0);
			b = 128;
			for (int i = 0; i < CurrentImageHeight; i++)
			{
				for (int j = 0; j < num; j++)
				{
					b = 128;
					for (int k = 0; k < 8; k++)
					{
						if ((GlobalManager.ConfigData.Picdata[i, j + CurrentMessageIndex * 512] & (b >> k)) > 0)
						{
							bitmap2.SetPixel(j * 8 + k, i, Color.White);
						}
					}
				}
			}
			bitmap2.Save(saveFileDialog.FileName, ImageFormat.Jpeg);
			return;
		}
		bitmap = (Bitmap)GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].StringBitmap;
		bitmap2 = new Bitmap(num, CurrentImageHeight);
		num = num / 8 + ((num % 8 > 0) ? 1 : 0);
		b = 128;
		for (int i = 0; i < CurrentImageHeight; i++)
		{
			for (int j = 0; j < num; j++)
			{
				b = 128;
				for (int k = 0; k < 8; k++)
				{
					int red = 0;
					int green = 0;
					int blue = 0;
					if ((GlobalManager.ConfigData.PicReddata[i, j + CurrentMessageIndex * 512] & (b >> k)) > 0)
					{
						red = 255;
					}
					if ((GlobalManager.ConfigData.PicGreendata[i, j + CurrentMessageIndex * 512] & (b >> k)) > 0)
					{
						green = 255;
					}
					if ((GlobalManager.ConfigData.PicBluedata[i, j + CurrentMessageIndex * 512] & (b >> k)) > 0)
					{
						blue = 255;
					}
					bitmap2.SetPixel(j * 8 + k, i, Color.FromArgb(red, green, blue));
				}
			}
		}
		bitmap2.Save(saveFileDialog.FileName, ImageFormat.Bmp);
	}

	private void MovingTimer_Tick(object sender, EventArgs e)
	{
		BmpPixelShower.Refresh();
	}

	private void SetImageMove(MovingMode mode)
	{
		if (mode != MovingMode.MovingStop)
		{
			if (GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MaxLen != 0)
			{
				BmpPixelShower.CurrentMovingMode = mode;
				BmpPixelShower.VMoveInterval = 1;
				BmpPixelShower.HMoveInterval = 1;
				if (mode != MovingMode.MovingLeft && mode != MovingMode.MovingRight)
				{
					MovingTimer.Interval = 300 / Convert.ToInt32(cb_speed[CurrentMessageIndex].SelectedIndex + 1);
				}
				else
				{
					MovingTimer.Interval = 1500 / SpeedArray[cb_speed[CurrentMessageIndex].SelectedIndex];
				}
				MovingTimer.Enabled = true;
			}
		}
		else
		{
			MovingTimer.Enabled = false;
			MovingTimer.Interval = 300;
			BmpPixelShower.VMoveInterval = 0;
			BmpPixelShower.HMoveInterval = 0;
			hImageScorll.Visible = true;
			BmpPixelShower.CurrentMovingMode = MovingMode.MovingStop;
			BmpPixelShower.Refresh();
		}
	}

	private void LoadNewConfigFile()
	{
		xmldoc = new XmlDocument();
		try
		{
			string startupPath = Application.StartupPath;
			xmldoc.Load("ConfigFiles/NewConfig.xml");
			XmlElement documentElement = xmldoc.DocumentElement;
			if (documentElement.Name == "l12badge")
			{
				GlobalManager.ConfigData = new GlobalManagerData(documentElement);
				return;
			}
			throw new Exception("错误的XML，请使用符合本工具的XML文件！");
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			LoadXML();
		}
	}

	private bool LoadXML()
	{
		xmldoc = new XmlDocument();
		try
		{
			string startupPath = Application.StartupPath;
			xmldoc.Load("ConfigFiles/BadgeConfig.xml");
			XmlElement documentElement = xmldoc.DocumentElement;
			if (!(documentElement.Name == "l12badge"))
			{
				throw new Exception("错误的XML，请使用符合本工具的XML文件！");
			}
			GlobalManager.ConfigData = new GlobalManagerData(documentElement);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		return true;
	}

	private bool SaveXML()
	{
		xmldoc = new XmlDocument();
		try
		{
			string startupPath = Application.StartupPath;
			xmldoc.Load("ConfigFiles\\BadgeConfig.xml");
			XmlElement documentElement = xmldoc.DocumentElement;
			if (!(documentElement.Name == "l12badge"))
			{
				throw new Exception("错误的XML，请使用符合本工具的XML文件！");
			}
			if (GlobalManager.ConfigData != null)
			{
				GlobalManager.ConfigData.CommPort = cb_SerialPortName.Text;
				GlobalManager.ConfigData.UpdateNode(documentElement);
			}
			if (xmldoc != null)
			{
				xmldoc.Save("ConfigFiles\\BadgeConfig.xml");
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		finally
		{
		}
		return true;
	}

	private void SetColorBtn(int val)
	{
		Btn_R.Visible = (((val & 0x1000) != 0) ? true : false);
		Btn_G.Visible = (((val & 0x800) != 0) ? true : false);
		Btn_B.Visible = (((val & 0x400) != 0) ? true : false);
		Btn_RG.Visible = (((val & 0x200) != 0) ? true : false);
		Btn_RB.Visible = (((val & 0x100) != 0) ? true : false);
		Btn_GB.Visible = (((val & 0x80) != 0) ? true : false);
		Btn_W.Visible = (((val & 0x40) != 0) ? true : false);
	}

	private void RefreshCurrentForm(bool msgChange, bool allowEmptyText = false)
	{
		if (CurrentMessageIndex <= 0 && CurrentMessageIndex > 8)
		{
			return;
		}
		Initializing = true;
		switch (GlobalManager.ConfigData.CardType)
		{
		case 0:
			SetColorBtn(0);
			IsColor = false;
			BmpPixelShower.ColorIndex = Convert.ToSByte(rb_red.Tag);
			CurrentColor = BmpPixelShower.LedColors[BmpPixelShower.ColorIndex];
			break;
		case 1:
			SetColorBtn(0);
			IsColor = false;
			BmpPixelShower.ColorIndex = Convert.ToSByte(rb_red.Tag);
			CurrentColor = BmpPixelShower.LedColors[BmpPixelShower.ColorIndex];
			break;
		case 2:
			SetColorBtn(0);
			IsColor = false;
			BmpPixelShower.ColorIndex = Convert.ToSByte(rb_red.Tag);
			CurrentColor = BmpPixelShower.LedColors[BmpPixelShower.ColorIndex];
			break;
		case 3:
			SetColorBtn(65535);
			IsColor = true;
			break;
		case 4:
			SetColorBtn(65535);
			IsColor = true;
			break;
		case 5:
			SetColorBtn(65535);
			IsColor = true;
			break;
		}
		for (int i = 0; i < 8; i++)
		{
			int num = 0;
			if (IsColor)
			{
				messageTextBoxes[i].Rtf = GlobalManager.ConfigData.MessageConfigDatas[i].MsgTxt;
				num = messageTextBoxes[i].Rtf.Length;
			}
			else
			{
				messageTextBoxes[i].Rtf = "";
				messageTextBoxes[i].Text = GlobalManager.ConfigData.MessageConfigDatas[i].MsgTxt;
				num = messageTextBoxes[i].Text.Length;
			}
			if (num == 0)
			{
				ck_vFat[i].Enabled = true;
				messageTextBoxes[i].Enabled = true;
				cb_speed[i].Enabled = true;
				cb_showmode[i].Enabled = true;
				ck_flash[i].Enabled = true;
				ck_lamp[i].Enabled = true;
				btn_font[i].Enabled = true;
			}
			else
			{
				ck_vFat[i].Enabled = true;
				messageTextBoxes[i].Enabled = true;
				cb_speed[i].Enabled = true;
				cb_showmode[i].Enabled = true;
				ck_flash[i].Enabled = true;
				ck_lamp[i].Enabled = true;
				btn_font[i].Enabled = true;
			}
			cb_speed[i].Text = GlobalManager.ConfigData.MessageConfigDatas[i].Movespeed.ToString();
			cb_showmode[i].SelectedIndex = Convert.ToInt32(GlobalManager.ConfigData.MessageConfigDatas[i].Direction);
			ck_flash[i].Checked = GlobalManager.ConfigData.MessageConfigDatas[i].Flash;
			ck_lamp[i].Checked = GlobalManager.ConfigData.MessageConfigDatas[i].LoopLamp;
			ck_vFat[i].Checked = GlobalManager.ConfigData.MessageConfigDatas[i].vFlat;
			if (!GlobalManager.ConfigData.MessageConfigDatas[i].AutoFont)
			{
				string tag = btn_font[i].Text.ToString();
				btn_font[i].Text = btn_font[i].Tag.ToString();
				btn_font[i].Tag = tag;
				IsFontBtn[i] = false;
			}
			else
			{
				IsFontBtn[i] = true;
			}
			if (GlobalManager.ConfigData.CardType == 0 || GlobalManager.ConfigData.CardType == 1 || GlobalManager.ConfigData.CardType == 2)
			{
				messageTextBoxes[i].BackColor = Color.White;
			}
			else
			{
				messageTextBoxes[i].BackColor = Color.DimGray;
			}
			if (GlobalManager.ConfigData.ShowHeight < 11)
			{
				rb_auto.Enabled = false;
				GlobalManager.ConfigData.MessageConfigDatas[i].AutoFont = false;
				btn_font[i].Text = rb_manual.Text;
			}
			else
			{
				rb_auto.Enabled = true;
			}
		}
		if (EnSendAddress)
		{
			btnSendAddress.Visible = true;
			cmbAddress.Visible = true;
			pic_Address.Visible = true;
		}
		else
		{
			btnSendAddress.Visible = false;
			cmbAddress.Visible = false;
			pic_Address.Visible = false;
		}
		cb_SerialPortName.Text = GlobalManager.ConfigData.CommPort.ToString();
		cb_Brightness.SelectedIndex = Convert.ToInt32(GlobalManager.ConfigData.Brightness);
		CurrentMessageIndex = GlobalManager.ConfigData.SelMessageIndex;
		curTextbox = messageTextBoxes[CurrentMessageIndex];
		messageTextBoxes[CurrentMessageIndex].Focus();
		SetCurSelect(CurrentMessageIndex);
		CurrentPreWidth = GlobalManager.ConfigData.PreviewWidth;
		tb_Adjust.Text = GlobalManager.ConfigData.TopOffset.ToString();
		ck_Bold.Checked = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].Bold;
		cb_FontSize.Text = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].FontSize.ToString();
		cb_FontName.Text = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].FontName;
		ck_Italic.Checked = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].Italic;
		BmpPixelShower.MsgIndex = CurrentMessageIndex;
		BmpPixelShower.IsColor = IsColor;
		BmpPixelShower.MaxLen = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MaxLen;
		BmpPixelShower.PixelDrawDatas = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].DataList;
		Btn_Preview.Enabled = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MaxLen > 0;
		DrawColorBar();
		BmpPixelShower.BlockHeight = GlobalManager.ConfigData.ShowHeight;
		BmpPixelShower.ShowGrid = GlobalManager.ConfigData.Grid == 1;
		BmpPixelShower.PreviewLength = GlobalManager.ConfigData.PreviewWidth;
		BmpPixelShower.CurrentMode = ((GlobalManager.ConfigData.Style != 0) ? BlockMode.Rectangle : BlockMode.Cycle);
		BmpPixelShower.Refresh();
		CurrentImageHeight = BmpPixelShower.BlockHeight;
		Initializing = false;
	}

	private void SaveCurrentConfiguration()
	{
		if (CurrentMessageIndex == -1)
		{
			return;
		}
		if (IsColor)
		{
			if (messageTextBoxes[CurrentMessageIndex].Rtf.Length == 0)
			{
				return;
			}
			GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MsgTxt = messageTextBoxes[CurrentMessageIndex].Rtf.ToString();
			GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MaxLen = messageTextBoxes[CurrentMessageIndex].Rtf.Length;
		}
		else
		{
			if (messageTextBoxes[CurrentMessageIndex].Text.Length == 0)
			{
				return;
			}
			GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MsgTxt = messageTextBoxes[CurrentMessageIndex].Text.ToString();
			GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MaxLen = messageTextBoxes[CurrentMessageIndex].Text.Length;
		}
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].Bold = ck_Bold.Checked;
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].Direction = cb_showmode[CurrentMessageIndex].SelectedIndex;
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].Flash = ck_flash[CurrentMessageIndex].Checked;
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].FontName = cb_FontName.Text;
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].FontSize = Convert.ToInt32(cb_FontSize.Text);
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].Italic = ck_Italic.Checked;
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].Movespeed = Convert.ToInt32(cb_speed[CurrentMessageIndex].Text);
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].LoopLamp = ck_lamp[CurrentMessageIndex].Checked;
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].Brightness = cb_Brightness.SelectedIndex;
		GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].vFlat = ck_vFat[CurrentMessageIndex].Checked;
		GlobalManager.ConfigData.ShowHeight = CurrentImageHeight;
	}

	private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		Btn_Save_Click(null, null);
		if (sendthread != null && sendthread.ThreadState == System.Threading.ThreadState.WaitSleepJoin)
		{
			sendthread.Interrupt();
		}
	}

	private void DrawColorBar()
	{
		float num = pb_SpaceUsed.Size.Width;
		Bitmap bitmap = new Bitmap(pb_SpaceUsed.Width, pb_SpaceUsed.Height);
		Graphics graphics = Graphics.FromImage(bitmap);
		graphics.Clear(Color.Transparent);
		SolidBrush solidBrush = new SolidBrush(Color.Transparent);
		float num2 = num / 4096f;
		int num3 = 0;
		for (int i = 0; i < 8; i++)
		{
			if (ck_select[i].Checked && GlobalManager.ConfigData.MessageConfigDatas[i].MaxLen > 0)
			{
				solidBrush.Color = SpaceColors[i];
				graphics.FillRectangle(solidBrush, new RectangleF((float)num3 * num2, 0f, (float)GlobalManager.ConfigData.MessageConfigDatas[i].MaxLen * num2, bitmap.Height));
				num3 += GlobalManager.ConfigData.MessageConfigDatas[i].MaxLen;
			}
		}
		Usage.Text = $"{num3}/4096";
		pb_SpaceUsed.Image = bitmap;
		graphics.Dispose();
	}

	private void Btn_LoadPic_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Picture(*.bmp;*.gif;*.jpg;*.ico)|*.bmp;*.gif;*.jpg;*.ico";
		BmpPixelShower.Enabled = false;
		openFileDialog.ShowDialog();
		int num = 0;
		if (openFileDialog.FileName != string.Empty)
		{
			BmpPixelShower.Opening = true;
			if (Path.GetExtension(openFileDialog.FileName) == ".gif")
			{
				Image image = Image.FromFile(openFileDialog.FileName);
				FrameDimension dimension = new FrameDimension(image.FrameDimensionsList[0]);
				int frameCount = image.GetFrameCount(dimension);
				Bitmap bitmap = new Bitmap(48 * frameCount, image.Height);
				Graphics graphics = Graphics.FromImage(bitmap);
				List<string> list = new List<string>();
				int num2 = 0;
				for (int i = 0; i < frameCount; i++)
				{
					image.SelectActiveFrame(dimension, i);
					Bitmap image2 = new Bitmap(image);
					graphics.DrawImage(image2, new Point(num2, 0));
					num2 += 48;
				}
				GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].LoadedBitmp = bitmap;
				bitmap.Save("animation.bmp", ImageFormat.Bmp);
			}
			else
			{
				GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].LoadedBitmp = new Bitmap(openFileDialog.FileName);
			}
			num = PickPixels((Bitmap)GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].LoadedBitmp, 1);
			BmpPixelShower.PixelDrawDatas = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].DataList;
			BmpPixelShower.MaxLen = num;
			BmpPixelShower.Refresh();
			GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].CurrBitmap = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].LoadedBitmp;
		}
		BmpPixelShower.Enabled = true;
	}

	public List<string> GetFrames(string pPath, string pSavedPath)
	{
		Image image = Image.FromFile(pPath);
		FrameDimension dimension = new FrameDimension(image.FrameDimensionsList[0]);
		int frameCount = image.GetFrameCount(dimension);
		List<string> list = new List<string>();
		for (int i = 0; i < frameCount; i++)
		{
			image.SelectActiveFrame(dimension, i);
			image.Save(pSavedPath + "\\frame_" + i + ".bmp", ImageFormat.Bmp);
			list.Add(pSavedPath + "\\frame_" + i + ".bmp");
			Bitmap bitmap = new Bitmap(image);
		}
		return list;
	}

	public void LoadDocumentData2(string path)
	{
		FileStream fileStream = null;
		BinaryReader binaryReader = null;
		try
		{
			fileStream = new FileStream(path, FileMode.Open);
			binaryReader = new BinaryReader(fileStream);
			byte[] array = binaryReader.ReadBytes(10);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != FileHead[i])
				{
					throw new Exception("不可识别的文件格式！");
				}
			}
			array = binaryReader.ReadBytes(8);
			for (int i = 0; i < 8; i++)
			{
				if (array[i] == 1)
				{
					ck_select[i].Checked = true;
				}
				else
				{
					ck_select[i].Checked = false;
				}
			}
			ck_select0.Checked = ck_select[0].Checked;
			ck_select1.Checked = ck_select[1].Checked;
			ck_select2.Checked = ck_select[2].Checked;
			ck_select3.Checked = ck_select[3].Checked;
			ck_select4.Checked = ck_select[4].Checked;
			ck_select5.Checked = ck_select[5].Checked;
			ck_select6.Checked = ck_select[6].Checked;
			ck_select7.Checked = ck_select[7].Checked;
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			object obj = binaryFormatter.Deserialize(fileStream);
			GlobalManager.ConfigData = (GlobalManagerData)obj;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			binaryReader?.Close();
			fileStream?.Close();
		}
	}

	public void LoadDocumentData(string path)
	{
		FileStream fileStream = null;
		BinaryReader binaryReader = null;
		try
		{
			fileStream = new FileStream(path, FileMode.Open);
			binaryReader = new BinaryReader(fileStream);
			byte[] array = binaryReader.ReadBytes(10);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != FileHead[i])
				{
					throw new Exception("不可识别的文件格式！");
				}
			}
			array = binaryReader.ReadBytes(8);
			for (int i = 0; i < 8; i++)
			{
				if (array[i] == 1)
				{
					ck_select[i].Checked = true;
				}
				else
				{
					ck_select[i].Checked = false;
				}
			}
			ck_select0.Checked = ck_select[0].Checked;
			ck_select1.Checked = ck_select[1].Checked;
			ck_select2.Checked = ck_select[2].Checked;
			ck_select3.Checked = ck_select[3].Checked;
			ck_select4.Checked = ck_select[4].Checked;
			ck_select5.Checked = ck_select[5].Checked;
			ck_select6.Checked = ck_select[6].Checked;
			ck_select7.Checked = ck_select[7].Checked;
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			object obj = binaryFormatter.Deserialize(fileStream);
			GlobalManager.ConfigData = (GlobalManagerData)obj;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			binaryReader?.Close();
			fileStream?.Close();
		}
	}

	public void SaveDocumentData(string path)
	{
		FileStream fileStream = null;
		BinaryWriter binaryWriter = null;
		try
		{
			fileStream = new FileStream(path, FileMode.Create);
			binaryWriter = new BinaryWriter(fileStream);
			fileStream.Write(FileHead, 0, FileHead.Length);
			for (int i = 0; i < 8; i++)
			{
				if (ck_select[i].Checked)
				{
					sel[i] = 1;
				}
				else
				{
					sel[i] = 0;
				}
			}
			fileStream.Write(sel, 0, sel.Length);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(fileStream, GlobalManager.ConfigData);
			fileStream.Write(FileTail, 0, FileTail.Length);
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			binaryWriter?.Close();
			fileStream?.Close();
		}
	}

	private void Btn_Send_Click(object sender, EventArgs e)
	{
		int num = 0;
		for (int i = 0; i < 8; i++)
		{
			if (messageTextBoxes[i].Enabled)
			{
				num += GlobalManager.ConfigData.MessageConfigDatas[i].MaxLen;
			}
		}
		if (num == 0)
		{
			MessageBox.Show("当前无内容可发送！");
			return;
		}
		CurrentMessageSend = 0;
		DataSemaphore.Close();
		sendthread.Abort();
		sendthread = new Thread(sendArray);
		DataSemaphore = new Semaphore(0, 30);
		SerialDataList.Clear();
		if (IsColor)
		{
			try
			{
				int[] array = new int[8];
				CurrentPort = new SerialPort(cb_SerialPortName.Text, 9600, Parity.None, 8, StopBits.One);
				CurrentPort.WriteBufferSize = 2048;
				CurrentPort.Open();
				CurrentPort.DtrEnable = true;
				byte[] array2 = new byte[6] { 104, 101, 108, 108, 111, 0 };
				array2[5] = (byte)cb_Brightness.SelectedIndex;
				byte[] bytes = array2;
				SerialDataList.Add(new SerialSendingData(bytes));
				int num2 = 0;
				bytes = new byte[47];
				bytes[0] = 0;
				for (int i = 0; i < 8; i++)
				{
					MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
					bytes[i + 1] = (byte)(Convert.ToByte(messageConfigData.Movespeed - 1) << 4);
					bytes[i + 1] += (byte)(messageConfigData.Flash ? 8 : 0);
					bytes[i + 1] += (byte)(messageConfigData.LoopLamp ? 128 : 0);
					byte b = 0;
					b = ModeArray[messageConfigData.Direction];
					if (b < 8)
					{
						bytes[i + 1] += b;
					}
					else
					{
						bytes[42] |= (byte)(1 << i);
					}
					bytes[(i << 2) + 10] = (byte)(num2 / 256);
					bytes[(i << 2) + 11] = (byte)(num2 % 256);
					int num3 = (ck_select[i].Checked ? messageConfigData.MaxLen : 0) / 8;
					num3 = (array[i] = ((num2 + num3 > 2560) ? (2560 - num2) : num3));
					num2 += num3;
					bytes[(i << 2) + 12] = (byte)(num3 / 256);
					bytes[(i << 2) + 13] = (byte)(num3 % 256);
				}
				if (CurrentSendOption == SendOption.WriteAddress)
				{
					bytes[9] = 51;
					bytes[43] = 51;
					bytes[44] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
					bytes[45] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
				}
				else if (CurrentSendOption == SendOption.IgnoreAddress)
				{
					bytes[9] = 85;
					bytes[43] = 85;
				}
				else
				{
					bytes[9] = 170;
					bytes[43] = 170;
					bytes[44] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
					bytes[45] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
				}
				CurrentSendOption = SendOption.IgnoreAddress;
				SerialDataList.Add(new SerialSendingData(bytes));
				pg_SendProcess.Value = 1;
				pg_SendProcess.Maximum = 51;
				int num4 = num2;
				int cardType = GlobalManager.ConfigData.CardType;
				int[] array3 = new int[3] { 2, 0, 1 };
				int[] array4 = array3;
				foreach (int num5 in array4)
				{
					for (int k = 0; k < CurrentImageHeight; k++)
					{
						bytes = new byte[num4];
						num2 = 0;
						for (int l = 0; l < 8; l++)
						{
							if (!ck_select[l].Checked || array[l] <= 0)
							{
								continue;
							}
							for (int i = 0; i < array[l]; i++)
							{
								switch (num5)
								{
								case 1:
									if (cardType == 2 || cardType == 3 || cardType == 4 || cardType == 8)
									{
										bytes[num2++] = GlobalManager.ConfigData.PicReddata[k, l * 512 + i];
									}
									break;
								case 2:
									if (cardType == 2 || cardType == 3 || cardType == 4 || cardType == 8)
									{
										bytes[num2++] = GlobalManager.ConfigData.PicBluedata[k, l * 512 + i];
									}
									break;
								case 0:
									if (cardType == 2 || cardType == 3 || cardType == 4 || cardType == 8)
									{
										bytes[num2++] = GlobalManager.ConfigData.PicGreendata[k, l * 512 + i];
									}
									break;
								}
							}
						}
						SerialDataList.Add(new SerialSendingData(bytes));
					}
				}
				pg_SendProcess.Value = 0;
				bytes = new byte[535];
				SerialDataList.Add(new SerialSendingData(bytes));
				sendthread.Start();
				DataSemaphore.Release(1);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			finally
			{
			}
		}
		else
		{
			try
			{
				int[] array = new int[8];
				CurrentPort = new SerialPort(cb_SerialPortName.Text, 1200, Parity.None, 8, StopBits.One);
				CurrentPort.WriteBufferSize = 2048;
				CurrentPort.Open();
				CurrentPort.DtrEnable = true;
				byte[] array2 = new byte[6] { 104, 101, 108, 108, 111, 0 };
				array2[5] = (byte)cb_Brightness.SelectedIndex;
				byte[] bytes = array2;
				SerialDataList.Add(new SerialSendingData(bytes));
				int num2 = 0;
				bytes = new byte[47];
				bytes[0] = 0;
				for (int i = 0; i < 8; i++)
				{
					MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
					bytes[i + 1] = (byte)(Convert.ToByte(messageConfigData.Movespeed - 1) << 4);
					bytes[i + 1] += (byte)(messageConfigData.Flash ? 8 : 0);
					bytes[i + 1] += (byte)(messageConfigData.LoopLamp ? 128 : 0);
					byte b = 0;
					b = ModeArray[messageConfigData.Direction];
					if (b < 8)
					{
						bytes[i + 1] += b;
					}
					else
					{
						bytes[42] |= (byte)(1 << i);
					}
					bytes[(i << 2) + 10] = (byte)(num2 / 256);
					bytes[(i << 2) + 11] = (byte)(num2 % 256);
					int num3 = (ck_select[i].Checked ? messageConfigData.MaxLen : 0) / 8;
					num3 = (array[i] = ((num2 + num3 > 2560) ? (2560 - num2) : num3));
					num2 += num3;
					bytes[(i << 2) + 12] = (byte)(num3 / 256);
					bytes[(i << 2) + 13] = (byte)(num3 % 256);
				}
				if (CurrentSendOption == SendOption.WriteAddress)
				{
					bytes[9] = 51;
					bytes[43] = 51;
					bytes[44] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
					bytes[45] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
				}
				else if (CurrentSendOption == SendOption.IgnoreAddress)
				{
					bytes[9] = 85;
					bytes[43] = 85;
				}
				else
				{
					bytes[9] = 170;
					bytes[43] = 170;
					bytes[44] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
					bytes[45] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
				}
				CurrentSendOption = SendOption.IgnoreAddress;
				SerialDataList.Add(new SerialSendingData(bytes));
				pg_SendProcess.Value = 1;
				pg_SendProcess.Maximum = 15;
				int num4 = num2;
				for (int k = 0; k < CurrentImageHeight; k++)
				{
					bytes = new byte[num4];
					num2 = 0;
					for (int l = 0; l < 8; l++)
					{
						if (array[l] > 0)
						{
							for (int i = 0; i < array[l]; i++)
							{
								bytes[num2++] = GlobalManager.ConfigData.Picdata[k, l * 512 + i];
							}
						}
					}
					SerialDataList.Add(new SerialSendingData(bytes));
				}
				pg_SendProcess.Value = 0;
				bytes = new byte[1];
				SerialDataList.Add(new SerialSendingData(bytes));
				sendthread.Start();
				DataSemaphore.Release(1);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			finally
			{
				CurrentSendOption = SendOption.IgnoreAddress;
			}
		}
		pg_SendProcess.Maximum = SerialDataList.Count + 1;
	}

	private void sendArray()
	{
		if (IsColor)
		{
			CurrentMessageSend = 0;
			try
			{
				DataSemaphore.WaitOne();
				foreach (SerialSendingData serialData in SerialDataList)
				{
					Thread.Sleep(10);
					CurrentMessageSend++;
					int count = SerialDataList.Count;
					CurrentPort.Write(serialData.DataSending, 0, serialData.DataSending.Length);
					if (CurrentMessageSend == 2)
					{
						Thread.Sleep(1400);
					}
					if (CurrentMessageSend >= 2 && CurrentMessageSend <= 49)
					{
						pg_SendProcess.Invoke(new SerIntegerValue(SetProgressValue), CurrentMessageSend - 1);
					}
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("threaderror: " + ex.Message.ToString());
				return;
			}
			finally
			{
				if (CurrentPort.IsOpen)
				{
					CurrentPort.DiscardOutBuffer();
					CurrentPort.Close();
				}
				DataSemaphore.Close();
				pg_SendProcess.Invoke(new SerIntegerValue(SetProgressValue), 0);
			}
		}
		CurrentMessageSend = 0;
		try
		{
			DataSemaphore.WaitOne();
			foreach (SerialSendingData serialData2 in SerialDataList)
			{
				Thread.Sleep(30);
				int count = SerialDataList.Count;
				CurrentMessageSend++;
				CurrentPort.Write(serialData2.DataSending, 0, serialData2.DataSending.Length);
				if (CurrentMessageSend == 2)
				{
					Thread.Sleep(1000);
				}
				if (CurrentMessageSend >= 2 && CurrentMessageSend <= CurrentImageHeight + 1)
				{
					pg_SendProcess.Invoke(new SerIntegerValue(SetProgressValue), CurrentMessageSend - 1);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("threaderror: " + ex.Message.ToString());
		}
		finally
		{
			if (CurrentPort.IsOpen)
			{
				CurrentPort.DiscardOutBuffer();
				CurrentPort.Close();
			}
			DataSemaphore.Close();
			pg_SendProcess.Invoke(new SerIntegerValue(SetProgressValue), 0);
		}
	}

	private void SetProgressValue(int value)
	{
		pg_SendProcess.Value = value;
		if (value == 0)
		{
			Btn_Send.Enabled = true;
		}
		else
		{
			Btn_Send.Enabled = false;
		}
	}

	private void Btn_Exit_Click(object sender, EventArgs e)
	{
		Close();
	}

	protected override void WndProc(ref Message m)
	{
		try
		{
			if (m.Msg == 537)
			{
				ThreadPool.UnsafeQueueUserWorkItem(MyUsbs.UsbAttackCheckThread, null);
				switch (m.WParam.ToInt32())
				{
				case 32768:
				{
					string[] portNames2 = SerialPort.GetPortNames();
					string[] portNames = portNames2;
					foreach (string item in portNames)
					{
						if (!cb_SerialPortName.Items.Contains(item))
						{
							cb_SerialPortName.Items.Add(item);
							cb_SerialPortName.Text = item;
						}
					}
					break;
				}
				case 32772:
				{
					string text = cb_SerialPortName.Text;
					cb_SerialPortName.Items.Clear();
					string[] portNames = SerialPort.GetPortNames();
					foreach (string item in portNames)
					{
						cb_SerialPortName.Items.Add(item);
					}
					if (CurrentPort != null && !cb_SerialPortName.Items.Contains(CurrentPort.PortName) && !CurrentPort.IsOpen && sendthread != null && (sendthread.ThreadState == System.Threading.ThreadState.Running || sendthread.ThreadState == System.Threading.ThreadState.WaitSleepJoin))
					{
						MessageBox.Show("XXX removed!");
						sendthread.Interrupt();
						sendthread.Abort();
						cb_SerialPortName.SelectedIndex = 0;
						MessageBox.Show("sendthread aborted");
					}
					else
					{
						cb_SerialPortName.Text = text;
					}
					break;
				}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
		base.WndProc(ref m);
	}

	private void Btn_Preview_Click(object sender, EventArgs e)
	{
		GlobalManager.ConfigData.PreviewFlag = true;
		string tag = Btn_Preview.Text;
		if (BmpPixelShower.CurrentMovingMode == MovingMode.MovingStop)
		{
			Btn_Preview.Text = Btn_Preview.Tag.ToString();
			Btn_Preview.Tag = tag;
			ChangeMovingMode(1);
			hImageScorll.Enabled = false;
		}
		else
		{
			Btn_Preview.Text = Btn_Preview.Tag.ToString();
			Btn_Preview.Tag = tag;
			hImageScorll.Enabled = true;
			SetImageMove(MovingMode.MovingStop);
		}
		GlobalManager.ConfigData.PreviewFlag = false;
	}

	private void ChangeMovingMode(int mode)
	{
		if (BmpPixelShower.CurrentMovingMode != MovingMode.MovingStop || mode == 1)
		{
			switch (cb_showmode[CurrentMessageIndex].SelectedIndex)
			{
			case 0:
				SetImageMove(MovingMode.MovingLeft);
				hImageScorll.Value = 0;
				hImageScorll.Visible = false;
				break;
			case 1:
				SetImageMove(MovingMode.MovingRight);
				hImageScorll.Value = 0;
				hImageScorll.Visible = false;
				break;
			case 2:
				SetImageMove(MovingMode.MovingTop);
				break;
			case 3:
				SetImageMove(MovingMode.MovingBottom);
				break;
			case 4:
				SetImageMove(MovingMode.None);
				break;
			case 5:
				SetImageMove(MovingMode.MovingAnimation);
				break;
			case 6:
				SetImageMove(MovingMode.MovingTime);
				break;
			case 7:
				SetImageMove(MovingMode.MovingSnow);
				break;
			case 8:
				SetImageMove(MovingMode.MovingSplit);
				break;
			case 9:
				SetImageMove(MovingMode.MovingLaser);
				break;
			case 10:
				SetImageMove(MovingMode.MovingSmoth);
				break;
			case 11:
				SetImageMove(MovingMode.MovingLoopLamp);
				break;
			}
		}
	}

	private void cb_MoveDirection_SelectedIndexChanged(object sender, EventArgs e)
	{
		ChangeMovingMode(0);
	}

	private void cb_MoveSpeed_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void cb_Brightness_SelectedIndexChanged(object sender, EventArgs e)
	{
		GlobalManager.ConfigData.Brightness = cb_Brightness.SelectedIndex;
	}

	private void tb_Adjust_TextChanged(object sender, EventArgs e)
	{
		if (GlobalManager.ConfigData.TopOffset > -16)
		{
			Btn_Down.Enabled = true;
		}
		else
		{
			Btn_Down.Enabled = false;
		}
		if (GlobalManager.ConfigData.TopOffset < 16)
		{
			Btn_Up.Enabled = true;
		}
		else
		{
			Btn_Up.Enabled = false;
		}
		if (CurrentMessageIndex != -1 && !Initializing)
		{
			UpPasteText_Click(null, null);
		}
	}

	private void Btn_Up_Click(object sender, EventArgs e)
	{
		tb_Adjust.Text = $"{GlobalManager.ConfigData.TopOffset++}";
		if (GlobalManager.ConfigData.TopOffset == 16)
		{
			Btn_Up.Enabled = false;
		}
		tb_Adjust.Text = GlobalManager.ConfigData.TopOffset.ToString();
	}

	private void Btn_Down_Click(object sender, EventArgs e)
	{
		tb_Adjust.Text = $"{GlobalManager.ConfigData.TopOffset--}";
		if (GlobalManager.ConfigData.TopOffset == -16)
		{
			Btn_Down.Enabled = false;
		}
		tb_Adjust.Text = GlobalManager.ConfigData.TopOffset.ToString();
	}

	private void cb_Width_SelectedIndexChanged(object sender, EventArgs e)
	{
		int currentPreWidth = CurrentPreWidth;
		BmpPixelShower.PreviewLength = currentPreWidth;
		GlobalManager.ConfigData.PreviewWidth = currentPreWidth;
	}

	private void Btn_Open_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "BmpBadgeFile(*.tls)|*.tls";
		openFileDialog.ShowDialog();
		try
		{
			if (openFileDialog.FileName != string.Empty)
			{
				BmpPixelShower.Opening = true;
				LoadDocumentData(openFileDialog.FileName);
				RefreshCurrentForm(msgChange: true);
				SaveXML();
				presentWorkFile = openFileDialog.FileName;
				lb_Document.Text = presentWorkFile;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
		}
	}

	private void Btn_Quit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Btn_About_Click(object sender, EventArgs e)
	{
		MessageBox.Show("Copyright:2015-2025", "About");
	}

	private void LoadLanguagePackage(string lanwinname)
	{
		Initializing = true;
		if (lanwinname == null || lanwinname == string.Empty)
		{
			return;
		}
		string text = "english";
		text = lanwinname switch
		{
			"CHS" => "Chinese (Simplified)", 
			"CHT" => "Chinese (Traditional)", 
			"JPN" => "Japanese", 
			"KOR" => "Korea", 
			"SPA" => "Spanish", 
			"ARA" => "arab", 
			"FRE" => "france", 
			"POR" => "portugal", 
			_ => "english", 
		};
		XmlDocument xmlDocument = null;
		try
		{
			xmlDocument = new XmlDocument();
			xmlDocument.Load("language\\" + text + ".xml");
			XmlElement documentElement = xmlDocument.DocumentElement;
			if (documentElement == null || documentElement.Name != "bmpbadge" || documentElement.Attributes["lan"].Value.ToLower() != text.ToLower())
			{
				throw new Exception("错误的语言包格式\r\n");
			}
			LocalizationManager localizationManager = new LocalizationManager();
			if (documentElement.ChildNodes[0].Name == "form")
			{
				Text = documentElement.ChildNodes[0].Attributes["text"].Value;
				localizationManager.LoadLanguage(documentElement.ChildNodes[0], MenuItemList, ControlList, toolStrip1);
				cb_showmode[0].SelectedIndex = GlobalManager.ConfigData.MessageConfigDatas[0].Direction;
				for (int i = 1; i < 8; i++)
				{
					btn_font[i].Text = btn_font[0].Text;
					btn_font[i].Tag = btn_font[0].Tag;
					cb_showmode[i].Items.Clear();
					for (int j = 0; j < cb_showmode[0].Items.Count; j++)
					{
						cb_showmode[i].Items.Add(cb_showmode[0].Items[j].ToString());
					}
					cb_showmode[i].SelectedIndex = GlobalManager.ConfigData.MessageConfigDatas[i].Direction;
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString());
		}
		finally
		{
		}
		Initializing = false;
	}

	private void LanItem_Click(object sender, EventArgs e)
	{
		ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
		countryname = ((toolStripMenuItem.Tag != null && (toolStripMenuItem.Tag as string).Length > 0) ? ((string)toolStripMenuItem.Tag) : null);
		LoadLanguagePackage(countryname);
		TitleText = Text;
		Getstrlang(countryname);
		loadlib();
		UpPasteText_Click(null, null);
	}

	private void Btn_New_Click(object sender, EventArgs e)
	{
		BmpPixelShower.Enabled = false;
		Initializing = true;
		presentWorkFile = string.Empty;
		messageTextBoxes[CurrentMessageIndex].BackColor = Color.Black;
		for (int i = 0; i < 8; i++)
		{
			ck_select[i].Checked = false;
			ck_vFat[i].Checked = false;
			messageTextBoxes[i].Text = "";
			messageTextBoxes[i].Rtf = "";
			ck_lamp[i].Checked = false;
			ck_flash[i].Checked = false;
			ck_lamp[i].Checked = false;
			if (!IsFontBtn[i])
			{
				string tag = btn_font[CurrentMessageIndex].Text;
				btn_font[CurrentMessageIndex].Text = btn_font[CurrentMessageIndex].Tag.ToString();
				btn_font[CurrentMessageIndex].Tag = tag;
			}
			cb_speed[i].SelectedIndex = 5;
			cb_showmode[i].SelectedIndex = 0;
		}
		LoadNewConfigFile();
		BmpPixelShower.ClearImage();
		RefreshCurrentForm(msgChange: true, allowEmptyText: true);
		SetCurSelect(0);
		BmpPixelShower.Enabled = true;
		Initializing = false;
	}

	private void Btn_Saveas_Click(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "BmpBadgeFile(*.tls)|*.tls";
		saveFileDialog.ShowDialog();
		try
		{
			if (saveFileDialog.FileName != string.Empty)
			{
				SaveDocumentData(saveFileDialog.FileName);
				presentWorkFile = saveFileDialog.FileName;
				lb_Document.Text = presentWorkFile;
				Text = TitleText + " " + presentWorkFile;
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
		}
	}

	private void Btn_Save_Click(object sender, EventArgs e)
	{
		if (presentWorkFile == string.Empty)
		{
			Btn_Saveas_Click(null, null);
			return;
		}
		try
		{
			SaveDocumentData(presentWorkFile);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString());
		}
	}

	private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
	{
		try
		{
			Client.Client.Disconnect(reuseSocket: false);
		}
		catch
		{
		}
	}

	private void optionToolStripMenuItem_Click(object sender, EventArgs e)
	{
		string text = "";
		OptionForm optionForm = new OptionForm(countryname);
		optionForm.EnableSendAddress = EnSendAddress;
		DialogResult dialogResult = optionForm.ShowDialog();
		if (dialogResult != DialogResult.OK)
		{
			return;
		}
		EnSendAddress = optionForm.EnableSendAddress;
		try
		{
			int cardType = GlobalManager.ConfigData.CardType;
			text = Application.StartupPath + "\\default" + getTlsFileExtendName(cardType) + ".tls";
			int cardType2 = optionForm.CardType;
			if (cardType2 != cardType)
			{
				SaveDocumentData(text);
				LoadXML();
				BmpPixelShower.Enabled = false;
				Initializing = true;
				presentWorkFile = Application.StartupPath + "\\default" + getTlsFileExtendName(GlobalManager.ConfigData.CardType) + ".tls";
				LoadDocumentData(presentWorkFile);
				lb_Document.Text = presentWorkFile;
			}
			else
			{
				OptionForm.OptionData options = optionForm.getOptions();
				GlobalManager.ConfigData.PreviewWidth = options.previewWidth;
				GlobalManager.ConfigData.Grid = options.grid;
				GlobalManager.ConfigData.Style = options.blockStyle;
			}
			RefreshCurrentForm(msgChange: false);
			messageTextBoxes[0].Rtf = messageTextBoxes[0].Rtf;
			BmpPixelShower.Enabled = true;
			Initializing = false;
			ParametersGroup.Visible = true;
			FontsGroup.Visible = false;
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
		}
	}

	private void txt_message_Enter(object sender, EventArgs e)
	{
		if (Initializing)
		{
			return;
		}
		if (IsColor)
		{
			if (CurrentColor == Color.Black)
			{
				CurrentColor = Color.White;
			}
			messageTextBoxes[CurrentMessageIndex].SelectionColor = CurrentColor;
		}
		if ((RichTextBox)sender == curTextbox)
		{
			return;
		}
		curTextbox = (RichTextBox)sender;
		for (int i = 0; i < 8; i++)
		{
			if ((RichTextBox)sender == messageTextBoxes[i])
			{
				if (FontsGroup.Visible)
				{
					FontsGroup.Visible = false;
					ParametersGroup.Visible = true;
				}
				SetCurSelect(i);
				break;
			}
		}
		if (IsColor)
		{
			if (CurrentColor == Color.Black)
			{
				CurrentColor = Color.White;
			}
			ref Color reference = ref BmpPixelShower.LedColors[BmpPixelShower.ColorIndex];
			reference = CurrentColor;
			messageTextBoxes[CurrentMessageIndex].Focus();
			messageTextBoxes[CurrentMessageIndex].SelectionColor = CurrentColor;
		}
		if (!GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].ManualDraw)
		{
			UpPasteText_Click(null, null);
		}
	}

	private void ck_select_CheckedChanged(object sender, EventArgs e)
	{
		if (Initializing)
		{
			return;
		}
		CheckBox checkBox = sender as CheckBox;
		for (int i = 0; i < 8; i++)
		{
			if (ck_select[i] == checkBox)
			{
				DrawColorBar();
				break;
			}
		}
	}

	private void txt_message_Leave(object sender, EventArgs e)
	{
		if (!Initializing)
		{
			if (CurrentMessageIndex >= 0 && CurrentMessageIndex < 8)
			{
				save_message(CurrentMessageIndex);
			}
			selectionLength = (sender as RichTextBox).SelectionLength;
			selectionStart = (sender as RichTextBox).SelectionStart;
		}
	}

	private void save_message(int MessageIndex)
	{
		if (!Initializing)
		{
			if (IsColor)
			{
				GlobalManager.ConfigData.MessageConfigDatas[MessageIndex].MsgTxt = messageTextBoxes[MessageIndex].Rtf;
			}
			else
			{
				GlobalManager.ConfigData.MessageConfigDatas[MessageIndex].MsgTxt = messageTextBoxes[MessageIndex].Text;
			}
			GlobalManager.ConfigData.MessageConfigDatas[MessageIndex].LoopLamp = ck_lamp[MessageIndex].Checked;
			GlobalManager.ConfigData.MessageConfigDatas[MessageIndex].Italic = ck_Italic.Checked;
			GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].vFlat = ck_vFat[MessageIndex].Checked;
			GlobalManager.ConfigData.MessageConfigDatas[MessageIndex].Bold = ck_Bold.Checked;
			GlobalManager.ConfigData.MessageConfigDatas[MessageIndex].FontName = ((cb_FontName.Text != "") ? cb_FontName.Text : "宋体");
			GlobalManager.ConfigData.MessageConfigDatas[MessageIndex].FontSize = ((cb_FontSize.Text != "") ? Convert.ToInt32(cb_FontSize.Text) : 12);
			GlobalManager.ConfigData.MessageConfigDatas[MessageIndex].Flash = ck_flash[MessageIndex].Checked;
			GlobalManager.ConfigData.MessageConfigDatas[MessageIndex].Movespeed = ((cb_speed[MessageIndex].Text != "") ? Convert.ToInt32(cb_speed[MessageIndex].Text) : 4);
			GlobalManager.ConfigData.MessageConfigDatas[MessageIndex].Direction = cb_showmode[MessageIndex].SelectedIndex;
		}
	}

	private void btn_font_Click(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		for (int i = 0; i < 8; i++)
		{
			if (btn_font[i] == button)
			{
				SetCurSelect(i);
				FontsGroup.Visible = true;
				rb_auto.Checked = GlobalManager.ConfigData.MessageConfigDatas[i].AutoFont;
				rb_manual.Checked = !rb_auto.Checked;
				ParametersGroup.Visible = false;
			}
		}
	}

	private void ExchangeFontBtn()
	{
		string tag = btn_font[CurrentMessageIndex].Text;
		btn_font[CurrentMessageIndex].Text = btn_font[CurrentMessageIndex].Tag.ToString();
		btn_font[CurrentMessageIndex].Tag = tag;
	}

	private void btn_font_yes_Click(object sender, EventArgs e)
	{
		FontsGroup.Visible = false;
		ParametersGroup.Visible = true;
	}

	private void SetCurSelect(int index)
	{
		if (index >= 0 && index < 8 && CurrentMessageIndex != index)
		{
			Initializing = true;
			curTextbox = messageTextBoxes[index];
			CurrentMessageIndex = index;
			GlobalManager.ConfigData.SelMessageIndex = index;
			ck_Bold.Checked = GlobalManager.ConfigData.MessageConfigDatas[index].Bold;
			cb_FontSize.Text = GlobalManager.ConfigData.MessageConfigDatas[index].FontSize.ToString();
			cb_FontName.Text = GlobalManager.ConfigData.MessageConfigDatas[index].FontName;
			ck_Italic.Checked = GlobalManager.ConfigData.MessageConfigDatas[index].Italic;
			BmpPixelShower.MsgIndex = index;
			BmpPixelShower.MaxLen = GlobalManager.ConfigData.MessageConfigDatas[index].MaxLen;
			BmpPixelShower.PixelDrawDatas = GlobalManager.ConfigData.MessageConfigDatas[index].DataList;
			BmpPixelShower.Refresh();
			Btn_Preview.Enabled = GlobalManager.ConfigData.MessageConfigDatas[index].MaxLen > 0;
			Initializing = false;
			DrawColorBar();
		}
	}

	private void btn_font_no_Click(object sender, EventArgs e)
	{
	}

	private void cb_speed_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Initializing)
		{
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			if (cb_speed[i] == (ComboBox)sender && !Initializing)
			{
				CurrentMessageIndex = i;
				curTextbox = messageTextBoxes[i];
				SaveCurrentConfiguration();
				SetCurSelect(i);
			}
		}
	}

	private void ReadFontLib(string libname, byte[] bytes)
	{
		if (File.Exists("fontlib\\" + libname))
		{
			FileStream fileStream = File.OpenRead("fontlib\\" + libname);
			fileStream.Read(bytes, 0, (int)fileStream.Length);
			fileStream.Close();
		}
		else
		{
			MessageBox.Show(libname + " doesn't exist!");
		}
	}

	private void loadlib()
	{
		string text = strlang;
		ReadFontLib("ASC11", myAsc11);
		ReadFontLib("ASC12", myAsc12);
		ReadFontLib("ASC16", myAsc16);
		ReadFontLib(text + "11", myData11);
		ReadFontLib(text + "11V", myData11V);
		ReadFontLib(text + "12", myData12);
		ReadFontLib(text + "12V", myData12V);
		ReadFontLib(text + "16", myData16);
		ReadFontLib(text + "16V", myData16V);
		ReadFontLib("JpK11", myDataJ11);
		ReadFontLib("JPK11V", myDataJ11V);
		ReadFontLib("JPK12", myDataJ12);
		ReadFontLib("JPK12V", myDataJ12V);
		ReadFontLib("JPK16", myDataJ16);
		ReadFontLib("JPK16V", myDataJ16V);
		ReadFontLib("KrK11", myDataH11);
		ReadFontLib("KRK11V", myDataH11V);
		ReadFontLib("KRK12", myDataH12);
		ReadFontLib("KRK12V", myDataH12V);
		ReadFontLib("KRK16", myDataH16);
		ReadFontLib("KRK16V", myDataH16V);
		ReadFontLib("TwK11", myDataT11);
		ReadFontLib("TWK11V", myDataT11V);
		ReadFontLib("TWK12", myDataT12);
		ReadFontLib("TWK12V", myDataT12V);
		ReadFontLib("TWK16", myDataT16);
		ReadFontLib("TWK16V", myDataT16V);
	}

	private void Getstrlang(string countryname)
	{
		switch (countryname)
		{
		case "CHS":
			strlang = "HZK";
			break;
		case "CHT":
			strlang = "HZK";
			break;
		case "KOR":
			strlang = "KRK";
			break;
		case "JPN":
			strlang = "JPK";
			break;
		default:
			strlang = "HZK";
			break;
		}
	}

	private void cb_showmode_Change(object sender, EventArgs e)
	{
		if (Initializing)
		{
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			if (cb_showmode[i] == (ComboBox)sender && !Initializing)
			{
				CurrentMessageIndex = i;
				curTextbox = messageTextBoxes[i];
				SaveCurrentConfiguration();
				SetCurSelect(i);
			}
		}
	}

	private void ck_flash_Changed(object sender, EventArgs e)
	{
		if (Initializing)
		{
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			if (ck_flash[i] == (CheckBox)sender && !Initializing)
			{
				CurrentMessageIndex = i;
				curTextbox = messageTextBoxes[i];
				SaveCurrentConfiguration();
				SetCurSelect(i);
			}
		}
	}

	private void ck_lamp_Changed(object sender, EventArgs e)
	{
		if (Initializing)
		{
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			if (ck_lamp[i] == (CheckBox)sender && !Initializing)
			{
				CurrentMessageIndex = i;
				curTextbox = messageTextBoxes[i];
				SaveCurrentConfiguration();
				SetCurSelect(i);
			}
		}
	}

	private void txt_message_TextChanged(object sender, EventArgs e)
	{
		if (!Initializing && CurrentMessageIndex >= 0 && CurrentMessageIndex < 8)
		{
			save_message(CurrentMessageIndex);
			if (!GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].ManualDraw)
			{
				UpPasteText_Click(null, null);
			}
		}
	}

	private void fontChanged(object sender, EventArgs e)
	{
		if (!Initializing && CurrentMessageIndex >= 0 && CurrentMessageIndex < 8)
		{
			save_message(CurrentMessageIndex);
			if (!IsColor)
			{
				messageTextBoxes[CurrentMessageIndex].SelectAll();
			}
			try
			{
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString());
				messageTextBoxes[CurrentMessageIndex].SelectionFont = new Font("SimSun", Convert.ToInt32(cb_FontSize.Text), (FontStyle)((ck_Bold.Checked ? 1 : 0) | (ck_Italic.Checked ? 2 : 0)));
			}
			if (!GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].ManualDraw)
			{
				UpPasteText_Click(null, null);
			}
		}
	}

	private void ColorBtn_Click(object sender, EventArgs e)
	{
		Button button = sender as Button;
		setRbColor(Convert.ToInt32(button.Tag));
		BmpPixelShower.ColorIndex = Convert.ToSByte(button.Tag);
		CurrentColor = BmpPixelShower.LedColors[BmpPixelShower.ColorIndex];
		messageTextBoxes[CurrentMessageIndex].Focus();
		messageTextBoxes[CurrentMessageIndex].SelectionColor = CurrentColor;
	}

	private void setRbColor(int index)
	{
		switch (index)
		{
		case 4:
			rb_red.Checked = true;
			break;
		case 2:
			rb_green.Checked = true;
			break;
		case 1:
			rb_blue.Checked = true;
			break;
		case 6:
			rb_rg.Checked = true;
			break;
		case 5:
			rb_rb.Checked = true;
			break;
		case 3:
			rb_gb.Checked = true;
			break;
		case 7:
			rb_white.Checked = true;
			break;
		}
	}

	private void ck_vFat_Changed(object sender, EventArgs e)
	{
		if (Initializing)
		{
			return;
		}
		FontsGroup.Visible = false;
		ParametersGroup.Visible = true;
		for (int i = 0; i < 8; i++)
		{
			if (ck_vFat[i] == (CheckBox)sender)
			{
				SetCurSelect(i);
				SaveCurrentConfiguration();
				if (ck_vFat[CurrentMessageIndex].Checked && !GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont)
				{
					GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont = true;
					string tag = btn_font[CurrentMessageIndex].Text.ToString();
					btn_font[CurrentMessageIndex].Text = btn_font[CurrentMessageIndex].Tag.ToString();
					btn_font[CurrentMessageIndex].Tag = tag;
				}
				if (!GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].ManualDraw)
				{
					UpPasteText_Click(null, null);
				}
			}
		}
	}

	private void SetFontItemSize(bool bfixed)
	{
		Initializing = true;
		cb_FontName.Items.Clear();
		cb_FontSize.Items.Clear();
		if (bfixed)
		{
			cb_FontSize.Items.Add("12");
			cb_FontSize.Items.Add("16");
			int fontSize = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].FontSize;
			if (fontSize != 12 || fontSize != 16)
			{
				cb_FontSize.SelectedIndex = 0;
			}
			else
			{
				cb_FontSize.Text = fontSize.ToString();
			}
			cb_FontName.Items.Add(FixedName);
			cb_FontName.SelectedIndex = 0;
		}
		else
		{
			for (int i = 0; i < myFont.Families.Length; i++)
			{
				if (myFont.Families[i].IsStyleAvailable(FontStyle.Regular))
				{
					cb_FontName.Items.Add(myFontFamily[i].Name.ToString());
				}
			}
			for (int i = 6; i < 32; i++)
			{
				cb_FontSize.Items.Add(i.ToString());
			}
			cb_FontName.Text = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].FontName;
			cb_FontSize.Text = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].FontSize.ToString();
		}
		Initializing = false;
	}

	private void toolStripButton_Click(object sender, EventArgs e)
	{
		ToolStripButton toolStripButton = (ToolStripButton)sender;
		if (IsColor)
		{
			Clipboard.Clear();
			Clipboard.SetText("~" + toolStripButton.Tag.ToString());
			messageTextBoxes[CurrentMessageIndex].Paste();
			Clipboard.Clear();
		}
		else
		{
			int num = messageTextBoxes[CurrentMessageIndex].SelectionStart;
			messageTextBoxes[CurrentMessageIndex].Text = messageTextBoxes[CurrentMessageIndex].Text.Insert(messageTextBoxes[CurrentMessageIndex].SelectionStart, "~" + toolStripButton.Tag.ToString());
			messageTextBoxes[CurrentMessageIndex].SelectionStart = num + 2;
		}
	}

	private void Btn_HelpDoc_Click(object sender, EventArgs e)
	{
		if (countryname == "CHS")
		{
			Help.ShowHelp(this, "HelpDocs/Instruction(Chinese).doc");
		}
		else if (countryname == "SPA")
		{
			Help.ShowHelp(this, "HelpDocs/Instruction(Spanish).doc");
		}
		else
		{
			Help.ShowHelp(this, "HelpDocs/Instruction(English).doc");
		}
	}

	private void Btn_Original_Click(object sender, EventArgs e)
	{
		skinEngine1.Active = false;
		FileStream fileStream = new FileStream(Application.StartupPath + "\\Skins\\SkinDef.txt", FileMode.Create);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		streamWriter.Write("No.ssk");
		streamWriter.Flush();
		streamWriter.Close();
		fileStream.Close();
	}

	private void rb_manual_CheckedChanged(object sender, EventArgs e)
	{
		if (rb_manual.Checked)
		{
			cb_FontName.Enabled = true;
			cb_FontSize.Enabled = true;
			ck_Italic.Enabled = true;
			ck_Bold.Enabled = true;
			GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont = false;
			UpPasteText_Click(null, null);
			IsFontBtn[CurrentMessageIndex] = false;
			btn_font[CurrentMessageIndex].Text = rb_manual.Text;
		}
	}

	private void rb_auto_CheckedChanged(object sender, EventArgs e)
	{
		if (rb_auto.Checked)
		{
			cb_FontName.Enabled = false;
			cb_FontSize.Enabled = false;
			ck_Italic.Enabled = false;
			ck_Bold.Enabled = false;
			GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].AutoFont = true;
			IsFontBtn[CurrentMessageIndex] = true;
			UpPasteText_Click(null, null);
			btn_font[CurrentMessageIndex].Text = rb_auto.Text;
		}
	}

	private void Btn_WrAddr_Click(object sender, EventArgs e)
	{
		CurrentSendOption = SendOption.WriteAddress;
		Btn_Send_Click(null, null);
	}

	private void Btn_IgnAddr_Click(object sender, EventArgs e)
	{
		CurrentSendOption = SendOption.IgnoreAddress;
		Btn_Send_Click(null, null);
	}

	private void Btn_SendAddr_Click(object sender, EventArgs e)
	{
		CurrentSendOption = SendOption.SendToAddress;
		Btn_Send_Click(null, null);
	}

	private void ArabicUpdate_Click(object sender, EventArgs e)
	{
		SymbolToPic(varletters: true);
		BmpPixelShower.PixelDrawDatas = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].DataList;
		BmpPixelShower.MaxLen = GlobalManager.ConfigData.MessageConfigDatas[CurrentMessageIndex].MaxLen;
		BmpPixelShower.Refresh();
	}

	private void txt_message0_TextChanged(object sender, EventArgs e)
	{
		RichTextBox richTextBox = (RichTextBox)sender;
	}

	public void FormLoadInit()
	{
		MyUsbs = new MyUsbClasscs();
		MyUsbClasscs myUsbs = MyUsbs;
		myUsbs.evhUpdateDevices = (EventHandler)Delegate.Combine(myUsbs.evhUpdateDevices, new EventHandler(OnUsbDeviceUpdate));
		ClearUsbPortItems = ClearComboxItems;
		AddUsbPortItems = AddComboxItems;
		SelectUsbPortItems = SelectComboxItems;
		OpenUsbPort = OpenSelectUsbPort;
		CloseUsbPort = CloseCurrentUsbPort;
		for (int i = 0; i < 10000; i++)
		{
			cmbAddress.Items.Add(i);
		}
		cmbAddress.SelectedIndex = 0;
		for (int j = 0; j < 8; j++)
		{
		}
		StartOnLine();
	}

	private void StartOnLine()
	{
		try
		{
			bool flag = false;
			string text = Application.StartupPath + "\\Setup.ini";
			FileInfo fileInfo = new FileInfo(text);
			if (fileInfo.Exists)
			{
				StreamReader streamReader = new StreamReader(new FileStream(text, FileMode.Open));
				FirstRunDay = streamReader.ReadLine();
				string s = streamReader.ReadLine();
				try
				{
					SecurityCode = byte.Parse(s);
				}
				catch
				{
					SecurityCode = 0;
				}
				streamReader.Close();
			}
			else
			{
				StreamWriter streamWriter = new StreamWriter(new FileStream(text, FileMode.Create));
				streamWriter.WriteLine(DateTime.Now.ToString("yyyy-MM-dd"));
				SecurityCode = 0;
				streamWriter.Close();
			}
			flag = true;
			nif = NetworkInterface.GetAllNetworkInterfaces();
			if (flag)
			{
				Client = new TcpClient();
				Client.BeginConnect("127.0.0.1", 1234, cbConnect, Client);
			}
			else
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
			Close();
		}
	}

	private void cbConnect(IAsyncResult IAR)
	{
		TcpClient tcpClient = IAR.AsyncState as TcpClient;
		try
		{
			tcpClient.EndConnect(IAR);
			SendBuff = new List<byte>();
			byte[] bytes = Encoding.Default.GetBytes(Version);
			byte[] bytes2 = Encoding.Default.GetBytes(FirstRunDay);
			byte[] addressBytes = nif[0].GetPhysicalAddress().GetAddressBytes();
			SendBuff.AddRange(bytes);
			SendBuff.AddRange(bytes2);
			SendBuff.AddRange(addressBytes);
			if (tcpClient.Connected)
			{
				tcpClient.Client.Send(SendBuff.ToArray());
				ThreadPool.UnsafeQueueUserWorkItem(TimeCount, null);
				tcpClient.Client.BeginReceive(NetRecvBuff, 0, NetRecvBuff.Length, SocketFlags.None, cbReceive, tcpClient);
			}
		}
		catch
		{
		}
	}

	private void cbReceive(IAsyncResult IAR)
	{
		TcpClient tcpClient = IAR.AsyncState as TcpClient;
		try
		{
			int num = tcpClient.Client.EndReceive(IAR);
			if (num > 6)
			{
				byte[] array = new byte[6];
				Array.Copy(NetRecvBuff, 0, array, 0, 6);
				if (Encoding.Default.GetString(array) == "leshan")
				{
					SecurityCode = NetRecvBuff[6];
					FileStream fileStream = new FileStream(Application.StartupPath + "\\setup.ini", FileMode.OpenOrCreate);
					StreamReader streamReader = new StreamReader(fileStream);
					string value = streamReader.ReadLine();
					string text = streamReader.ReadLine();
					streamReader.Close();
					fileStream.Close();
					FileInfo fileInfo = new FileInfo(Application.StartupPath + "\\setup.ini");
					fileInfo.Delete();
					fileStream = new FileStream(Application.StartupPath + "\\setup.ini", FileMode.CreateNew);
					StreamWriter streamWriter = new StreamWriter(fileStream);
					streamWriter.WriteLine(value);
					streamWriter.WriteLine(SecurityCode.ToString("X2"));
					streamWriter.Close();
					fileStream.Close();
					tcpClient.Client.Disconnect(reuseSocket: false);
				}
				tcpClient.Client.BeginReceive(NetRecvBuff, 0, NetRecvBuff.Length, SocketFlags.None, cbReceive, tcpClient);
			}
			else
			{
				tcpClient.Client.Disconnect(reuseSocket: false);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	private void TimeCount(object obj)
	{
		ushort num = 0;
		do
		{
			bool flag = true;
			Thread.Sleep(1000);
			num++;
		}
		while (num <= 9);
		num = 0;
		Client.Client.Disconnect(reuseSocket: false);
	}

	private void ClearComboxItems(object obj)
	{
		ComboBox comboBox = obj as ComboBox;
		List<object> list = new List<object>();
		foreach (object item in comboBox.Items)
		{
			if (item.ToString().Substring(0, 3) == "USB")
			{
				list.Add(item);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			comboBox.Items.Remove(list[i]);
		}
	}

	private void OpenSelectUsbPort()
	{
		OpenSelectDevice();
	}

	private void CloseCurrentUsbPort()
	{
		CloseDevice();
	}

	private void AddComboxItems(object obj, object item)
	{
		ComboBox comboBox = obj as ComboBox;
		comboBox.Items.Add(item);
	}

	private void SelectComboxItems(object obj, object item)
	{
		ComboBox comboBox = obj as ComboBox;
		if (comboBox.Items.Count == 1)
		{
			comboBox.SelectedIndex = comboBox.Items.Count - 1;
		}
		else if (item != null)
		{
			comboBox.SelectedItem = item;
		}
	}

	public void OnUsbDeviceUpdate(object sender, EventArgs e)
	{
		Invoke(ClearUsbPortItems, cb_SerialPortName);
		foreach (MyUsbDevice lstDevice in MyUsbs.lstDevices)
		{
			Invoke(AddUsbPortItems, cb_SerialPortName, lstDevice.ShowName);
		}
		if (MyUsbs.lstDevices.Count >= 1)
		{
			Invoke(SelectUsbPortItems, cb_SerialPortName, MyUsbs.lstDevices[0].ShowName);
		}
		else
		{
			Invoke(SelectUsbPortItems, cb_SerialPortName, null);
		}
	}

	private void OpenSelectDevice()
	{
		foreach (MyUsbDevice lstDevice in MyUsbs.lstDevices)
		{
			if (lstDevice.ShowName == cb_SerialPortName.Items[cb_SerialPortName.SelectedIndex].ToString())
			{
				if (lstDevice.OpenDevice())
				{
					lstDevice.evhReceiveData = (EventHandler)Delegate.Combine(lstDevice.evhReceiveData, new EventHandler(OnUsbDataReceive));
					CurDevice = lstDevice;
					lstDevice.Working = true;
					ThreadPool.UnsafeQueueUserWorkItem(CurDevice.ReceiveThread, null);
					cb_SerialPortName.Enabled = false;
				}
				else
				{
					MessageBox.Show("Usb Open Fail!");
				}
				break;
			}
		}
	}

	private void CloseDevice()
	{
		foreach (MyUsbDevice lstDevice in MyUsbs.lstDevices)
		{
			if (lstDevice.ShowName == cb_SerialPortName.Items[cb_SerialPortName.SelectedIndex].ToString())
			{
				if (lstDevice.HandleWrite != -1 || lstDevice.HandleRead != -1)
				{
					lstDevice.CloseDevice();
					lstDevice.evhReceiveData = null;
					CurDevice.Working = false;
					CurDevice = null;
				}
				cb_SerialPortName.Enabled = true;
				break;
			}
		}
	}

	private void OnUsbDataReceive(object sender, EventArgs e)
	{
		MyUsbDevice myUsbDevice = sender as MyUsbDevice;
		string text = "";
		for (int i = 0; i < myUsbDevice.RecvLen; i++)
		{
			text = text + myUsbDevice.RecvBuff[i].ToString("X2") + " ";
		}
	}

	private void UsbsendArray()
	{
		if (IsColor)
		{
			Invoke(OpenUsbPort, null);
			CurrentMessageSend = 0;
			try
			{
				DataSemaphore.WaitOne();
				foreach (SerialSendingData serialData in SerialDataList)
				{
					CurrentMessageSend++;
					int count = SerialDataList.Count;
					CurDevice.WriteDevice(serialData.DataSending, (uint)serialData.DataSending.Length);
					if (CurrentMessageSend == 2)
					{
						Thread.Sleep(500);
					}
					if (CurrentMessageSend >= 2 && CurrentMessageSend <= 49)
					{
						pg_SendProcess.Invoke(new SerIntegerValue(SetProgressValue), CurrentMessageSend - 1);
					}
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("threaderror: " + ex.Message.ToString());
				return;
			}
			finally
			{
				DataSemaphore.Close();
				Invoke(CloseUsbPort, null);
				pg_SendProcess.Invoke(new SerIntegerValue(SetProgressValue), 0);
			}
		}
		Invoke(OpenUsbPort, null);
		CurrentMessageSend = 0;
		try
		{
			DataSemaphore.WaitOne();
			foreach (SerialSendingData serialData2 in SerialDataList)
			{
				Thread.Sleep(10);
				int count = SerialDataList.Count;
				CurrentMessageSend++;
				CurDevice.WriteDevice(serialData2.DataSending, (uint)serialData2.DataSending.Length);
				if (CurrentMessageSend == 2)
				{
					Thread.Sleep(800);
				}
				if (CurrentMessageSend >= 2 && CurrentMessageSend <= CurrentImageHeight + 1)
				{
					pg_SendProcess.Invoke(new SerIntegerValue(SetProgressValue), CurrentMessageSend - 1);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("threaderror: " + ex.Message.ToString());
		}
		finally
		{
			Invoke(CloseUsbPort, null);
			DataSemaphore.Close();
			pg_SendProcess.Invoke(new SerIntegerValue(SetProgressValue), 0);
		}
	}

	private void btnUsbSend_Click(object sender, EventArgs e)
	{
		if (cb_SerialPortName.SelectedIndex < 0)
		{
			MessageBox.Show("Please connect to LED display");
			return;
		}
		if (EnSendAddress)
		{
			CurrentSendOption = SendOption.WriteAddress;
		}
		else
		{
			CurrentSendOption = SendOption.IgnoreAddress;
		}
		int num = 0;
		bTipSendAddress = 3;
		if (cb_SerialPortName.Items[cb_SerialPortName.SelectedIndex].ToString().Substring(0, 3) == "COM")
		{
			for (int i = 0; i < 8; i++)
			{
				if (messageTextBoxes[i].Enabled && ck_select[i].Checked)
				{
					num += GlobalManager.ConfigData.MessageConfigDatas[i].MaxLen;
				}
			}
			if (num == 0)
			{
				MessageBox.Show("当前无内容可发送！");
				return;
			}
			CurrentMessageSend = 0;
			DataSemaphore.Close();
			sendthread.Abort();
			sendthread = new Thread(sendArray);
			DataSemaphore = new Semaphore(0, 30);
			SerialDataList.Clear();
			if (IsColor)
			{
				assembleCOMColorArray();
			}
			else
			{
				assembleCOMMonoArray();
			}
			pg_SendProcess.Maximum = SerialDataList.Count + 1;
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			if (messageTextBoxes[i].Enabled && ck_select[i].Checked)
			{
				num += GlobalManager.ConfigData.MessageConfigDatas[i].MaxLen;
			}
		}
		if (num == 0)
		{
			MessageBox.Show("No content be sent！");
			return;
		}
		CurrentMessageSend = 0;
		DataSemaphore.Close();
		try
		{
			usbsendthread.Abort();
		}
		catch
		{
		}
		usbsendthread = new Thread(UsbsendArray);
		DataSemaphore = new Semaphore(0, 30);
		SerialDataList.Clear();
		if (IsColor)
		{
			assembleUSBColorArray();
		}
		else
		{
			assembleUSBMonoArray();
		}
		pg_SendProcess.Maximum = SerialDataList.Count + 1;
	}

	private void assembleCOMMonoArray(bool ledfile = false)
	{
		try
		{
			int[] array = new int[8];
			CurrentPort = new SerialPort(cb_SerialPortName.Text, 1200, Parity.None, 8, StopBits.One);
			CurrentPort.WriteBufferSize = 2048;
			CurrentPort.Open();
			CurrentPort.DtrEnable = true;
			byte[] array2 = new byte[6] { 104, 101, 108, 108, 111, 0 };
			array2[5] = (byte)cb_Brightness.SelectedIndex;
			byte[] bytes = array2;
			SerialDataList.Add(new SerialSendingData(bytes));
			int num = 0;
			bytes = new byte[47];
			bytes[0] = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				bytes[i + 1] = (byte)(Convert.ToByte(cb_speed[i].SelectedIndex - 1) << 4);
				bytes[i + 1] += (byte)(ck_flash[i].Checked ? 8 : 0);
				bytes[i + 1] += (byte)(ck_lamp[i].Checked ? 128 : 0);
				byte b = 0;
				b = (byte)cb_showmode[i].SelectedIndex;
				if (b < 8)
				{
					bytes[i + 1] += b;
				}
				else
				{
					bytes[42] |= (byte)(1 << i);
				}
				bytes[(i << 2) + 10] = (byte)(num / 256);
				bytes[(i << 2) + 11] = (byte)(num % 256);
				int num2 = (ck_select[i].Checked ? messageConfigData.MaxLen : 0) / 8;
				num2 = (array[i] = ((num + num2 > 2560) ? (2560 - num) : num2));
				num += num2;
				bytes[(i << 2) + 12] = (byte)(num2 / 256);
				bytes[(i << 2) + 13] = (byte)(num2 % 256);
			}
			if (CurrentSendOption == SendOption.WriteAddress)
			{
				bytes[9] = 51;
				bytes[43] = 51;
				bytes[44] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
				bytes[45] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
			}
			else if (CurrentSendOption == SendOption.IgnoreAddress)
			{
				bytes[9] = 85;
				bytes[43] = 85;
			}
			else
			{
				bytes[9] = 170;
				bytes[43] = 170;
				bytes[44] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
				bytes[45] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
			}
			CurrentSendOption = SendOption.IgnoreAddress;
			SerialDataList.Add(new SerialSendingData(bytes));
			pg_SendProcess.Value = 1;
			pg_SendProcess.Maximum = 15;
			int num3 = num;
			for (int j = 0; j < CurrentImageHeight; j++)
			{
				bytes = new byte[num3];
				num = 0;
				for (int k = 0; k < 8; k++)
				{
					if (array[k] > 0)
					{
						for (int i = 0; i < array[k]; i++)
						{
							bytes[num++] = GlobalManager.ConfigData.Picdata[j, k * 512 + i];
						}
					}
				}
				SerialDataList.Add(new SerialSendingData(bytes));
			}
			pg_SendProcess.Value = 0;
			bytes = new byte[1];
			SerialDataList.Add(new SerialSendingData(bytes));
			if (ledfile)
			{
				writeToLEDFile(bytes);
				return;
			}
			sendthread.Start();
			DataSemaphore.Release(1);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
			CurrentSendOption = SendOption.IgnoreAddress;
		}
	}

	private void assembleCOMColorArray(bool ledfile = false)
	{
		try
		{
			int[] array = new int[8];
			CurrentPort = new SerialPort(cb_SerialPortName.Text, 115200, Parity.None, 8, StopBits.Two);
			CurrentPort.WriteBufferSize = 2048;
			CurrentPort.Open();
			CurrentPort.DtrEnable = true;
			byte[] array2 = new byte[4] { 119, 97, 110, 103 };
			SerialDataList.Add(new SerialSendingData(array2));
			List<byte> list = new List<byte>();
			list.AddRange(array2);
			array2 = new byte[60];
			array2[0] = 0;
			byte b = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				b = (byte)((messageConfigData.Brightness << 4) & 0xF0);
			}
			array2[1] = b;
			byte b2 = 0;
			for (int i = 7; i >= 0; i--)
			{
				b2 = ((!ck_flash[i].Checked) ? ((byte)(b2 << 1)) : ((byte)((b2 << 1) | 1)));
			}
			array2[2] = b2;
			byte b3 = 0;
			for (int i = 7; i >= 0; i--)
			{
				b3 = ((!ck_lamp[i].Checked) ? ((byte)(b3 << 1)) : ((byte)((b3 << 1) | 1)));
			}
			array2[3] = b3;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				byte b4 = (byte)cb_showmode[i].SelectedIndex;
				b4 = (byte)(b4 | (cb_speed[i].SelectedIndex << 4));
				array2[4 + i] = b4;
			}
			int num = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				int num2 = (ck_select[i].Checked ? messageConfigData.MaxLen : 0) / 8;
				num2 = (array[i] = ((num + num2 > 2560) ? (2560 - num) : num2));
				num += num2;
				array2[12 + i * 2] = (byte)(num2 >> 8);
				array2[13 + i * 2] = (byte)num2;
			}
			array2[28] = 0;
			array2[29] = 0;
			if (CurrentSendOption == SendOption.WriteAddress)
			{
				array2[30] = 1;
				array2[31] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
				array2[32] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
			}
			else if (CurrentSendOption == SendOption.SendToAddress)
			{
				array2[30] = 2;
				array2[31] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
				array2[32] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
			}
			else
			{
				array2[30] = 0;
				array2[31] = 0;
				array2[32] = 0;
			}
			array2[33] = 0;
			DateTime now = DateTime.Now;
			array2[34] = (byte)(now.Year / 100);
			array2[35] = (byte)now.Month;
			array2[36] = (byte)now.Day;
			array2[37] = (byte)now.Hour;
			array2[38] = (byte)now.Minute;
			array2[39] = (byte)now.Second;
			array2[40] = 0;
			list.AddRange(array2);
			SerialDataList.Add(new SerialSendingData(array2));
			int num3 = num;
			int cardType = GlobalManager.ConfigData.CardType;
			int[] array3 = new int[3] { 2, 0, 1 };
			for (int j = 0; j < 8; j++)
			{
				if (!ck_select[j].Checked)
				{
					continue;
				}
				array2 = new byte[array[j] * CurrentImageHeight * 3];
				num = 0;
				if (array[j] > 0)
				{
					for (int i = 0; i < array[j]; i++)
					{
						for (int k = 0; k < CurrentImageHeight; k++)
						{
							if (cardType == 2 || cardType == 3 || cardType == 4 || cardType == 8 || cardType == 5)
							{
								array2[num++] = GlobalManager.ConfigData.PicBluedata[k, j * 512 + i];
								array2[num++] = GlobalManager.ConfigData.PicGreendata[k, j * 512 + i];
								array2[num++] = GlobalManager.ConfigData.PicReddata[k, j * 512 + i];
							}
						}
					}
				}
				list.AddRange(array2);
			}
			int count = list.Count;
			for (int i = 64; i < count; i += 64)
			{
				if (i + 64 <= count)
				{
					SerialDataList.Add(new SerialSendingData(list.GetRange(i, 64).ToArray()));
				}
				else if (count - i > 0)
				{
					SerialDataList.Add(new SerialSendingData(list.GetRange(i, count - i).ToArray()));
				}
			}
			if (ledfile)
			{
				writeToLEDFile(list.ToArray());
				return;
			}
			sendthread.Start();
			DataSemaphore.Release(1);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
		}
	}

	private void NassembleUSBMonoArray(bool ledfile = false)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "LED文件(*.led)|*.led";
		string text = Path.GetDirectoryName(presentWorkFile) + "/data.LED";
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] fileNames = saveFileDialog.FileNames;
		text = fileNames[0];
		FileStream fileStream = new FileStream(text, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Write);
		BinaryWriter binaryWriter = null;
		binaryWriter = new BinaryWriter(fileStream);
		try
		{
			int[] array = new int[8];
			byte[] array2 = new byte[4] { 119, 97, 110, 103 };
			List<byte> list = new List<byte>();
			list.AddRange(array2);
			binaryWriter.Write(array2);
			list.Add(0);
			binaryWriter.Write((byte)0);
			byte b = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				b = (byte)((messageConfigData.Brightness << 4) & 0xF0);
			}
			list.Add(b);
			binaryWriter.Write(b);
			byte b2 = 0;
			for (int i = 7; i >= 0; i--)
			{
				b2 = ((!ck_flash[i].Checked) ? ((byte)(b2 << 1)) : ((byte)((b2 << 1) | 1)));
			}
			list.Add(b2);
			binaryWriter.Write(b2);
			byte b3 = 0;
			for (int i = 7; i >= 0; i--)
			{
				b3 = ((!ck_lamp[i].Checked) ? ((byte)(b3 << 1)) : ((byte)((b3 << 1) | 1)));
			}
			list.Add(b3);
			binaryWriter.Write(b3);
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				byte b4 = (byte)cb_showmode[i].SelectedIndex;
				b4 = (byte)(b4 | (cb_speed[i].SelectedIndex << 4));
				list.Add(b4);
				binaryWriter.Write(b4);
			}
			int num = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				int num2 = (ck_select[i].Checked ? messageConfigData.MaxLen : 0) / 8;
				num2 = (array[i] = ((num + num2 > 2560) ? (2560 - num) : num2));
				num += num2;
				list.Add((byte)(num2 >> 8));
				list.Add((byte)num2);
				binaryWriter.Write((byte)(num2 >> 8));
				binaryWriter.Write((byte)num2);
			}
			list.Add(0);
			list.Add(0);
			binaryWriter.Write((byte)0);
			binaryWriter.Write((byte)0);
			if (CurrentSendOption == SendOption.WriteAddress)
			{
				list.Add(1);
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
				binaryWriter.Write((byte)1);
				binaryWriter.Write((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				binaryWriter.Write((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
			}
			else if (CurrentSendOption == SendOption.SendToAddress)
			{
				list.Add(2);
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
				binaryWriter.Write((byte)2);
				binaryWriter.Write((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				binaryWriter.Write((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
			}
			else
			{
				list.Add(0);
				list.Add(0);
				list.Add(0);
				binaryWriter.Write((byte)0);
				binaryWriter.Write((byte)0);
				binaryWriter.Write((byte)0);
			}
			list.Add(0);
			binaryWriter.Write((byte)0);
			DateTime now = DateTime.Now;
			list.Add((byte)(now.Year / 100));
			list.Add((byte)now.Month);
			list.Add((byte)now.Day);
			list.Add((byte)now.Hour);
			list.Add((byte)now.Minute);
			list.Add((byte)now.Second);
			binaryWriter.Write((byte)(now.Year / 100));
			binaryWriter.Write((byte)now.Month);
			binaryWriter.Write((byte)now.Day);
			binaryWriter.Write((byte)now.Hour);
			binaryWriter.Write((byte)now.Minute);
			binaryWriter.Write((byte)now.Second);
			list.Add(SecurityCode);
			binaryWriter.Write(SecurityCode);
			array2 = new byte[64 - list.Count];
			list.AddRange(array2);
			binaryWriter.Write(array2);
			int num3 = num;
			int cardType = GlobalManager.ConfigData.CardType;
			int[] array3 = new int[3] { 2, 0, 1 };
			for (int j = 0; j < 8; j++)
			{
				if (array[j] <= 0)
				{
					continue;
				}
				array2 = new byte[array[j] * CurrentImageHeight];
				num = 0;
				for (int i = 0; i < array[j]; i++)
				{
					for (int k = 0; k < CurrentImageHeight; k++)
					{
						array2[num++] = GlobalManager.ConfigData.Picdata[k, j * 512 + i];
					}
				}
				list.AddRange(array2);
				binaryWriter.Write(array2);
			}
			binaryWriter.Close();
			fileStream.Close();
			usbsendthread.Start();
			DataSemaphore.Release(1);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
		}
	}

	private void assembleUSBMonoArray(bool ledfile = false)
	{
		try
		{
			int[] array = new int[8];
			byte[] collection = new byte[4] { 119, 97, 110, 103 };
			List<byte> list = new List<byte>();
			list.AddRange(collection);
			list.Add(0);
			byte item = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				item = (byte)((messageConfigData.Brightness << 4) & 0xF0);
			}
			list.Add(item);
			byte b = 0;
			for (int i = 7; i >= 0; i--)
			{
				b = ((!ck_flash[i].Checked) ? ((byte)(b << 1)) : ((byte)((b << 1) | 1)));
			}
			list.Add(b);
			byte b2 = 0;
			for (int i = 7; i >= 0; i--)
			{
				b2 = ((!ck_lamp[i].Checked) ? ((byte)(b2 << 1)) : ((byte)((b2 << 1) | 1)));
			}
			list.Add(b2);
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				byte b3 = (byte)cb_showmode[i].SelectedIndex;
				b3 = (byte)(b3 | (cb_speed[i].SelectedIndex << 4));
				list.Add(b3);
			}
			int num = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				int num2 = (ck_select[i].Checked ? messageConfigData.MaxLen : 0) / 8;
				num2 = (array[i] = ((num + num2 > 2560) ? (2560 - num) : num2));
				num += num2;
				list.Add((byte)(num2 >> 8));
				list.Add((byte)num2);
			}
			list.Add(0);
			list.Add(0);
			if (CurrentSendOption == SendOption.WriteAddress)
			{
				list.Add(1);
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
			}
			else if (CurrentSendOption == SendOption.SendToAddress)
			{
				list.Add(2);
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
			}
			else
			{
				list.Add(0);
				list.Add(0);
				list.Add(0);
			}
			list.Add(0);
			DateTime now = DateTime.Now;
			list.Add((byte)(now.Year / 100));
			list.Add((byte)now.Month);
			list.Add((byte)now.Day);
			list.Add((byte)now.Hour);
			list.Add((byte)now.Minute);
			list.Add((byte)now.Second);
			list.Add(SecurityCode);
			collection = new byte[64 - list.Count];
			list.AddRange(collection);
			int num3 = num;
			int cardType = GlobalManager.ConfigData.CardType;
			int[] array2 = new int[3] { 2, 0, 1 };
			for (int j = 0; j < 8; j++)
			{
				if (array[j] <= 0)
				{
					continue;
				}
				collection = new byte[array[j] * CurrentImageHeight];
				num = 0;
				for (int i = 0; i < array[j]; i++)
				{
					for (int k = 0; k < CurrentImageHeight; k++)
					{
						collection[num++] = GlobalManager.ConfigData.Picdata[k, j * 512 + i];
					}
				}
				list.AddRange(collection);
			}
			SerialDataList.Add(new SerialSendingData(list.ToArray()));
			if (ledfile)
			{
				writeToLEDFile(list.ToArray());
				return;
			}
			usbsendthread.Start();
			DataSemaphore.Release(1);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
		}
	}

	private void NassembleUSBColorArray(bool ledfile = false)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "LED文件(*.led)|*.led";
		string text = Path.GetDirectoryName(presentWorkFile) + "/data.LED";
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] fileNames = saveFileDialog.FileNames;
		text = fileNames[0];
		FileStream fileStream = new FileStream(text, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Write);
		BinaryWriter binaryWriter = null;
		binaryWriter = new BinaryWriter(fileStream);
		try
		{
			int[] array = new int[8];
			byte[] array2 = new byte[4] { 119, 97, 110, 103 };
			List<byte> list = new List<byte>();
			list.AddRange(array2);
			list.Add(0);
			binaryWriter.Write(array2);
			binaryWriter.Write((byte)0);
			byte b = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				b = (byte)((messageConfigData.Brightness << 4) & 0xF0);
			}
			list.Add(b);
			binaryWriter.Write(b);
			byte b2 = 0;
			for (int i = 7; i >= 0; i--)
			{
				b2 = ((!ck_flash[i].Checked) ? ((byte)(b2 << 1)) : ((byte)((b2 << 1) | 1)));
			}
			list.Add(b2);
			binaryWriter.Write(b2);
			byte b3 = 0;
			for (int i = 7; i >= 0; i--)
			{
				b3 = ((!ck_lamp[i].Checked) ? ((byte)(b3 << 1)) : ((byte)((b3 << 1) | 1)));
			}
			list.Add(b3);
			binaryWriter.Write(b3);
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				byte b4 = (byte)cb_showmode[i].SelectedIndex;
				b4 = (byte)(b4 | (cb_speed[i].SelectedIndex << 4));
				list.Add(b4);
				binaryWriter.Write(b4);
			}
			int num = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				int num2 = (ck_select[i].Checked ? messageConfigData.MaxLen : 0) / 8;
				num2 = (array[i] = ((num + num2 > 2560) ? (2560 - num) : num2));
				num += num2;
				list.Add((byte)(num2 >> 8));
				list.Add((byte)num2);
				binaryWriter.Write((byte)(num2 >> 8));
				binaryWriter.Write((byte)num2);
			}
			list.Add(0);
			list.Add(0);
			binaryWriter.Write((byte)0);
			binaryWriter.Write((byte)0);
			if (CurrentSendOption == SendOption.WriteAddress)
			{
				list.Add(1);
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
				binaryWriter.Write((byte)1);
				binaryWriter.Write((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				binaryWriter.Write((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
			}
			else if (CurrentSendOption == SendOption.SendToAddress)
			{
				list.Add(2);
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
				binaryWriter.Write((byte)2);
				binaryWriter.Write((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				binaryWriter.Write((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
			}
			else
			{
				list.Add(0);
				list.Add(0);
				list.Add(0);
				binaryWriter.Write((byte)0);
				binaryWriter.Write((byte)0);
				binaryWriter.Write((byte)0);
			}
			list.Add(0);
			binaryWriter.Write((byte)0);
			DateTime now = DateTime.Now;
			list.Add((byte)(now.Year / 100));
			list.Add((byte)now.Month);
			list.Add((byte)now.Day);
			list.Add((byte)now.Hour);
			list.Add((byte)now.Minute);
			list.Add((byte)now.Second);
			binaryWriter.Write((byte)(now.Year / 100));
			binaryWriter.Write((byte)now.Month);
			binaryWriter.Write((byte)now.Day);
			binaryWriter.Write((byte)now.Hour);
			binaryWriter.Write((byte)now.Minute);
			binaryWriter.Write((byte)now.Second);
			list.Add(SecurityCode);
			binaryWriter.Write(SecurityCode);
			array2 = new byte[64 - list.Count];
			list.AddRange(array2);
			binaryWriter.Write(array2);
			int num3 = num;
			int cardType = GlobalManager.ConfigData.CardType;
			for (int j = 0; j < 8; j++)
			{
				if (!ck_select[j].Checked)
				{
					continue;
				}
				array2 = new byte[array[j] * CurrentImageHeight * 3];
				num = 0;
				if (array[j] > 0)
				{
					for (int i = 0; i < array[j]; i++)
					{
						for (int k = 0; k < CurrentImageHeight; k++)
						{
							if (cardType == 2 || cardType == 3 || cardType == 4 || cardType == 5 || cardType == 8)
							{
								array2[num++] = GlobalManager.ConfigData.PicBluedata[k, j * 512 + i];
								array2[num++] = GlobalManager.ConfigData.PicGreendata[k, j * 512 + i];
								array2[num++] = GlobalManager.ConfigData.PicReddata[k, j * 512 + i];
							}
						}
					}
				}
				list.AddRange(array2);
				binaryWriter.Write(array2);
			}
			binaryWriter.Close();
			fileStream.Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
		}
	}

	private void assembleUSBColorArray(bool ledfile = false)
	{
		try
		{
			int[] array = new int[8];
			byte[] collection = new byte[4] { 119, 97, 110, 103 };
			List<byte> list = new List<byte>();
			list.AddRange(collection);
			list.Add(0);
			byte item = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				item = (byte)((messageConfigData.Brightness << 4) & 0xF0);
			}
			list.Add(item);
			byte b = 0;
			for (int i = 7; i >= 0; i--)
			{
				b = ((!ck_flash[i].Checked) ? ((byte)(b << 1)) : ((byte)((b << 1) | 1)));
			}
			list.Add(b);
			byte b2 = 0;
			for (int i = 7; i >= 0; i--)
			{
				b2 = ((!ck_lamp[i].Checked) ? ((byte)(b2 << 1)) : ((byte)((b2 << 1) | 1)));
			}
			list.Add(b2);
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				byte b3 = (byte)cb_showmode[i].SelectedIndex;
				b3 = (byte)(b3 | (cb_speed[i].SelectedIndex << 4));
				list.Add(b3);
			}
			int num = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				int num2 = (ck_select[i].Checked ? messageConfigData.MaxLen : 0) / 8;
				num2 = (array[i] = ((num + num2 > 2560) ? (2560 - num) : num2));
				num += num2;
				list.Add((byte)(num2 >> 8));
				list.Add((byte)num2);
			}
			list.Add(0);
			list.Add(0);
			if (CurrentSendOption == SendOption.WriteAddress)
			{
				list.Add(1);
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
			}
			else if (CurrentSendOption == SendOption.SendToAddress)
			{
				list.Add(2);
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256));
				list.Add((byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256));
			}
			else
			{
				list.Add(0);
				list.Add(0);
				list.Add(0);
			}
			list.Add(0);
			DateTime now = DateTime.Now;
			list.Add((byte)(now.Year / 100));
			list.Add((byte)now.Month);
			list.Add((byte)now.Day);
			list.Add((byte)now.Hour);
			list.Add((byte)now.Minute);
			list.Add((byte)now.Second);
			list.Add(SecurityCode);
			collection = new byte[64 - list.Count];
			list.AddRange(collection);
			int num3 = num;
			int cardType = GlobalManager.ConfigData.CardType;
			int[] array2 = new int[3] { 2, 0, 1 };
			for (int j = 0; j < 8; j++)
			{
				if (!ck_select[j].Checked)
				{
					continue;
				}
				collection = new byte[array[j] * CurrentImageHeight * 3];
				num = 0;
				if (array[j] > 0)
				{
					for (int i = 0; i < array[j]; i++)
					{
						for (int k = 0; k < CurrentImageHeight; k++)
						{
							if (cardType == 2 || cardType == 3 || cardType == 4 || cardType == 5 || cardType == 8)
							{
								collection[num++] = GlobalManager.ConfigData.PicBluedata[k, j * 512 + i];
								collection[num++] = GlobalManager.ConfigData.PicGreendata[k, j * 512 + i];
								collection[num++] = GlobalManager.ConfigData.PicReddata[k, j * 512 + i];
							}
						}
					}
				}
				list.AddRange(collection);
			}
			SerialDataList.Add(new SerialSendingData(list.ToArray()));
			if (ledfile)
			{
				writeToLEDFile(list.ToArray());
				return;
			}
			usbsendthread.Start();
			DataSemaphore.Release(1);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
		}
	}

	private void writeToLEDFile(byte[] sendArray)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "LED文件(*.led)|*.led";
		string text = Path.GetDirectoryName(presentWorkFile) + "/data.LED";
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			string[] fileNames = saveFileDialog.FileNames;
			text = fileNames[0];
			FileStream fileStream = new FileStream(text, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Write);
			BinaryWriter binaryWriter = null;
			binaryWriter = new BinaryWriter(fileStream);
			binaryWriter.Write(sendArray);
			binaryWriter.Close();
			fileStream.Close();
		}
	}

	private void NwriteToLEDFileColor()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "LED文件(*.led)|*.led";
		string text = Path.GetDirectoryName(presentWorkFile) + "/data.LED";
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] fileNames = saveFileDialog.FileNames;
		text = fileNames[0];
		FileStream fileStream = new FileStream(text, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Write);
		BinaryWriter binaryWriter = null;
		binaryWriter = new BinaryWriter(fileStream);
		try
		{
			int[] array = new int[8];
			byte[] array2 = new byte[6] { 119, 97, 110, 103, 0, 0 };
			array2[5] = (byte)cb_Brightness.SelectedIndex;
			byte[] buffer = array2;
			binaryWriter.Write(buffer);
			int num = 0;
			buffer = new byte[47];
			buffer[0] = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				buffer[i + 1] = (byte)(Convert.ToByte(cb_speed[i].SelectedIndex - 1) << 4);
				buffer[i + 1] += (byte)(ck_flash[i].Checked ? 8 : 0);
				buffer[i + 1] += (byte)(ck_lamp[i].Checked ? 128 : 0);
				byte b = 0;
				b = (byte)cb_showmode[i].SelectedIndex;
				if (b < 8)
				{
					buffer[i + 1] += b;
				}
				else
				{
					buffer[42] |= (byte)(1 << i);
				}
				buffer[(i << 2) + 10] = (byte)(num / 256);
				buffer[(i << 2) + 11] = (byte)(num % 256);
				int num2 = (ck_select[i].Checked ? messageConfigData.MaxLen : 0) / 8;
				num2 = (array[i] = ((num + num2 > 2560) ? (2560 - num) : num2));
				num += num2;
				buffer[(i << 2) + 12] = (byte)(num2 / 256);
				buffer[(i << 2) + 13] = (byte)(num2 % 256);
			}
			if (CurrentSendOption == SendOption.WriteAddress)
			{
				buffer[9] = 51;
				buffer[43] = 51;
				buffer[44] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
				buffer[45] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
			}
			else if (CurrentSendOption == SendOption.IgnoreAddress)
			{
				buffer[9] = 85;
				buffer[43] = 85;
			}
			else
			{
				buffer[9] = 170;
				buffer[43] = 170;
				buffer[44] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
				buffer[45] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
			}
			CurrentSendOption = SendOption.IgnoreAddress;
			binaryWriter.Write(buffer);
			int num3 = num;
			int cardType = GlobalManager.ConfigData.CardType;
			int[] array3 = new int[3] { 2, 0, 1 };
			int[] array4 = array3;
			foreach (int num4 in array4)
			{
				for (int k = 0; k < 8; k++)
				{
					if (!ck_select[k].Checked || array[k] <= 0)
					{
						continue;
					}
					buffer = new byte[array[k] * CurrentImageHeight];
					num = 0;
					for (int i = 0; i < array[k]; i++)
					{
						for (int l = 0; l < CurrentImageHeight; l++)
						{
							switch (num4)
							{
							case 1:
								if (cardType == 2 || cardType == 3 || cardType == 4 || cardType == 8 || cardType == 5)
								{
									buffer[num++] = GlobalManager.ConfigData.PicReddata[l, k * 512 + i];
								}
								break;
							case 2:
								if (cardType == 2 || cardType == 3 || cardType == 4 || cardType == 8 || cardType == 5)
								{
									buffer[num++] = GlobalManager.ConfigData.PicBluedata[l, k * 512 + i];
								}
								break;
							case 0:
								if (cardType == 2 || cardType == 3 || cardType == 4 || cardType == 8 || cardType == 5)
								{
									buffer[num++] = GlobalManager.ConfigData.PicGreendata[l, k * 512 + i];
								}
								break;
							}
						}
					}
				}
				binaryWriter.Write(buffer);
			}
			pg_SendProcess.Value = 0;
			buffer = new byte[535];
			List<byte> list = new List<byte>();
			binaryWriter.Write(buffer);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
		}
		binaryWriter.Close();
		fileStream.Close();
	}

	private void NwriteToLEDFileMono()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "LED文件(*.led)|*.led";
		string text = Path.GetDirectoryName(presentWorkFile) + "/data.LED";
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string[] fileNames = saveFileDialog.FileNames;
		text = fileNames[0];
		FileStream fileStream = new FileStream(text, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Write);
		BinaryWriter binaryWriter = null;
		binaryWriter = new BinaryWriter(fileStream);
		try
		{
			int[] array = new int[8];
			byte[] array2 = new byte[6] { 104, 101, 108, 108, 111, 0 };
			array2[5] = (byte)cb_Brightness.SelectedIndex;
			byte[] buffer = array2;
			binaryWriter.Write(buffer);
			int num = 0;
			buffer = new byte[47];
			buffer[0] = 0;
			for (int i = 0; i < 8; i++)
			{
				MessageConfigData messageConfigData = GlobalManager.ConfigData.MessageConfigDatas[i];
				buffer[i + 1] = (byte)(Convert.ToByte(cb_speed[i].SelectedIndex - 1) << 4);
				buffer[i + 1] += (byte)(ck_flash[i].Checked ? 8 : 0);
				buffer[i + 1] += (byte)(ck_lamp[i].Checked ? 128 : 0);
				byte b = 0;
				b = (byte)cb_showmode[i].SelectedIndex;
				if (b < 8)
				{
					buffer[i + 1] += b;
				}
				else
				{
					buffer[42] |= (byte)(1 << i);
				}
				buffer[(i << 2) + 10] = (byte)(num / 256);
				buffer[(i << 2) + 11] = (byte)(num % 256);
				int num2 = (ck_select[i].Checked ? messageConfigData.MaxLen : 0) / 8;
				num2 = (array[i] = ((num + num2 > 2560) ? (2560 - num) : num2));
				num += num2;
				buffer[(i << 2) + 12] = (byte)(num2 / 256);
				buffer[(i << 2) + 13] = (byte)(num2 % 256);
			}
			if (CurrentSendOption == SendOption.WriteAddress)
			{
				buffer[9] = 51;
				buffer[43] = 51;
				buffer[44] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
				buffer[45] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
			}
			else if (CurrentSendOption == SendOption.IgnoreAddress)
			{
				buffer[9] = 85;
				buffer[43] = 85;
			}
			else
			{
				buffer[9] = 170;
				buffer[43] = 170;
				buffer[44] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) / 256);
				buffer[45] = (byte)(Convert.ToInt32(cb_addr.SelectedItem) % 256);
			}
			CurrentSendOption = SendOption.IgnoreAddress;
			binaryWriter.Write(buffer);
			pg_SendProcess.Value = 1;
			pg_SendProcess.Maximum = 15;
			int num3 = num;
			for (int j = 0; j < CurrentImageHeight; j++)
			{
				buffer = new byte[num3];
				num = 0;
				for (int k = 0; k < 8; k++)
				{
					if (array[k] > 0)
					{
						for (int i = 0; i < array[k]; i++)
						{
							buffer[num++] = GlobalManager.ConfigData.Picdata[j, k * 512 + i];
						}
					}
				}
				binaryWriter.Write(buffer);
			}
			pg_SendProcess.Value = 0;
			buffer = new byte[1];
			binaryWriter.Write(buffer);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
			CurrentSendOption = SendOption.IgnoreAddress;
		}
		binaryWriter.Close();
		fileStream.Close();
	}

	private void Btn_SendAddress_Click(object sender, EventArgs e)
	{
		frmAddressSend frmAddressSend2 = new frmAddressSend();
		frmAddressSend2.ShowDialog(this);
		CurrentSendOption = (SendOption)frmAddressSend2.Option;
		Address = (ushort)frmAddressSend2.Address;
		if (bTipSendAddress > 0)
		{
			bTipSendAddress--;
			if (MessageBox.Show("请确定只连接了一个屏幕", "发送地址", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
			{
				return;
			}
		}
		btnUsbSend_Click(Btn_SendAddress, e);
	}

	private void btnSendAddress_Click(object sender, EventArgs e)
	{
		if (bTipSendAddress > 0)
		{
			bTipSendAddress--;
			if (MessageBox.Show("请确定只连接了一个屏幕", "发送地址", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
			{
				return;
			}
		}
		if (!ushort.TryParse(cmbAddress.Text, out var result))
		{
			bTipSendAddress++;
			MessageBox.Show("Please input number 0-9999", "Wrong ID");
		}
		else if (result > 9999)
		{
			bTipSendAddress++;
			MessageBox.Show("请输入0-9999", "地址错误");
		}
		else
		{
			btnUsbSend_Click(Btn_SendAddress, e);
		}
	}

	private void MainForm_Shown(object sender, EventArgs e)
	{
		Splasher.CloseSplash();
	}

	private void btn_usb_Click(object sender, EventArgs e)
	{
		if (EnSendAddress)
		{
			CurrentSendOption = SendOption.WriteAddress;
		}
		else
		{
			CurrentSendOption = SendOption.IgnoreAddress;
		}
		int num = 0;
		bTipSendAddress = 3;
		bool flag = true;
		for (int i = 0; i < 8; i++)
		{
			if (messageTextBoxes[i].Enabled && ck_select[i].Checked)
			{
				num += GlobalManager.ConfigData.MessageConfigDatas[i].MaxLen;
			}
		}
		if (num == 0)
		{
			MessageBox.Show("当前无内容可发送！");
			return;
		}
		CurrentMessageSend = 0;
		DataSemaphore.Close();
		try
		{
			usbsendthread.Abort();
		}
		catch
		{
		}
		usbsendthread = new Thread(UsbsendArray);
		DataSemaphore = new Semaphore(0, 30);
		SerialDataList.Clear();
		if (IsColor)
		{
			NassembleUSBColorArray();
		}
		else
		{
			NassembleUSBMonoArray();
		}
		pg_SendProcess.Maximum = SerialDataList.Count + 1;
	}

	private void Btn_Lan_Click(object sender, EventArgs e)
	{
	}

	private void Btn_Config_Click(object sender, EventArgs e)
	{
	}

	private void lb_Document_Click(object sender, EventArgs e)
	{
	}

	private void Btn_Skin_Click(object sender, EventArgs e)
	{
	}

	private void btn_font0_Click(object sender, EventArgs e)
	{
	}

	private void BmpPixelShower_Load(object sender, EventArgs e)
	{
	}
}
