using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace BmpBadge;

public class MyUsbDevice
{
	public struct HIDP_CAPS
	{
		public ushort Usage;

		public ushort UsagePage;

		public ushort InputReportByteLength;

		public ushort OutputReportByteLength;

		public ushort FeatureReportByteLength;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
		public ushort[] Reserved;

		public ushort NumberLinkCollectionNodes;

		public ushort NumberInputButtonCaps;

		public ushort NumberInputValueCaps;

		public ushort NumberInputDataIndices;

		public ushort NumberOutputButtonCaps;

		public ushort NumberOutputValueCaps;

		public ushort NumberOutputDataIndices;

		public ushort NumberFeatureButtonCaps;

		public ushort NumberFeatureValueCaps;

		public ushort NumberFeatureDataIndices;
	}

	private static uint GENERIC_READ = 2147483648u;

	private static uint GENERIC_WRITE = 1073741824u;

	private static uint FILE_SHARE_READ = 1u;

	private static uint FILE_SHARE_WRITE = 2u;

	private static uint OPEN_EXISTING = 3u;

	public string ShowName;

	public string DeviceName;

	public string PathName;

	public int Index;

	public int HandleWrite = -1;

	public int HandleRead = -1;

	public bool Working = false;

	public EventHandler evhReceiveData;

	public byte[] RecvBuff = new byte[66];

	public uint RecvLen;

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern int CreateFile(string lpFileName, uint dwDesiredAccess, uint dwShareMode, uint lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, uint hTemplateFile);

	[DllImport("Kernel32.dll", SetLastError = true)]
	private static extern bool WriteFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToWrite, ref uint lpNumberOfBytesWritten, IntPtr lpOverlapped);

	[DllImport("Kernel32.dll", SetLastError = true)]
	private static extern bool ReadFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToRead, ref uint lpNumberOfBytesRead, IntPtr lpOverlapped);

	[DllImport("hid.dll")]
	public static extern bool HidD_FreePreparsedData(ref IntPtr PreparsedData);

	[DllImport("kernel32.dll")]
	public static extern int CloseHandle(int hObject);

	[DllImport("hid.dll", SetLastError = true)]
	private static extern int HidP_GetCaps(int pPHIDP_PREPARSED_DATA, ref HIDP_CAPS myPHIDP_CAPS);

	[DllImport("hid.dll", SetLastError = true)]
	private static extern int HidD_GetPreparsedData(int hObject, ref int pPHIDP_PREPARSED_DATA);

	[DllImport("hid.dll", SetLastError = true)]
	private static extern int HidDSetFeature(int hObject, byte[] lpBuffer, uint nNumberOfBytesToWrite);

	public bool OpenDevice()
	{
		HandleWrite = -1;
		HandleRead = -1;
		try
		{
			HandleWrite = CreateFile(PathName, GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ | FILE_SHARE_WRITE, 0u, OPEN_EXISTING, 0u, 0u);
			HandleRead = CreateFile(PathName, GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ | FILE_SHARE_WRITE, 0u, OPEN_EXISTING, 0u, 0u);
			if (HandleWrite == -1 || HandleRead == -1)
			{
				HandleRead = -1;
				HandleWrite = -1;
				return false;
			}
			return true;
		}
		catch
		{
		}
		return false;
	}

	public void CloseDevice()
	{
		CloseHandle(HandleWrite);
		HandleRead = -1;
	}

	public uint WriteDevice(byte[] InData, uint DataLen)
	{
		uint num = 0u;
		uint lpNumberOfBytesWritten = 0u;
		uint num2 = 0u;
		byte[] array = new byte[65];
		Overlapped overlapped = new Overlapped();
		try
		{
			while (DataLen != 0)
			{
				uint num3 = ((DataLen < array.Length - 1) ? DataLen : ((uint)(array.Length - 1)));
				Array.Clear(array, 0, 65);
				Array.Copy(InData, num2 * 64, array, 1L, num3);
				array[0] = 0;
				if (WriteFile((IntPtr)HandleWrite, array, 65u, ref lpNumberOfBytesWritten, IntPtr.Zero))
				{
					if (lpNumberOfBytesWritten == 65)
					{
						num += lpNumberOfBytesWritten;
						num2++;
						DataLen -= num3;
					}
					else
					{
						MessageBox.Show("实际发送长度:" + lpNumberOfBytesWritten);
					}
					continue;
				}
				int lastWin32Error = Marshal.GetLastWin32Error();
				string message = new Win32Exception(lastWin32Error).Message;
				Console.WriteLine(lastWin32Error + ":" + message);
				MessageBox.Show(lastWin32Error + ":" + message);
				break;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
		return num;
	}

	public void ReceiveThread(object obj)
	{
		uint num = 0u;
		int handleRead = HandleRead;
		while (true)
		{
			bool flag = true;
			try
			{
				num = 0u;
				if (ReadFile((IntPtr)HandleRead, RecvBuff, 65u, ref num, IntPtr.Zero) && num != 0 && HandleRead == handleRead)
				{
					RecvLen = num;
					if (evhReceiveData != null)
					{
						evhReceiveData(this, null);
					}
					continue;
				}
				break;
			}
			catch
			{
				break;
			}
		}
	}
}
