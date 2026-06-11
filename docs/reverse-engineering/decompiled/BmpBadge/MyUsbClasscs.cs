using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace BmpBadge;

public class MyUsbClasscs
{
	public struct SP_DEVICE_INTERFACE_DATA
	{
		public int cbSize;

		public Guid interfaceClassGuid;

		public int flags;

		public int reserved;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class SP_DEVINFO_DATA
	{
		public int cbSize = Marshal.SizeOf(typeof(SP_DEVINFO_DATA));

		public Guid classGuid = Guid.Empty;

		public int devInst = 0;

		public int reserved = 0;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	internal struct SP_DEVICE_INTERFACE_DETAIL_DATA
	{
		internal int cbSize;

		internal short devicePath;
	}

	public enum DIGCF
	{
		DIGCF_DEFAULT = 1,
		DIGCF_PRESENT = 2,
		DIGCF_ALLCLASSES = 4,
		DIGCF_PROFILE = 8,
		DIGCF_DEVICEINTERFACE = 0x10
	}

	private Guid guidHID = Guid.Empty;

	private IntPtr hDevInfo;

	public List<MyUsbDevice> lstDevices = new List<MyUsbDevice>();

	public Mutex MtxUsbDevice = new Mutex();

	public Mutex MtxUsbAttack = new Mutex();

	public EventHandler evhUpdateDevices;

	[DllImport("hid.dll")]
	public static extern void HidD_GetHidGuid(ref Guid HidGuid);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern IntPtr SetupDiGetClassDevs(ref Guid ClassGuid, uint Enumerator, IntPtr HwndParent, DIGCF Flags);

	[DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool SetupDiEnumDeviceInterfaces(IntPtr hDevInfo, IntPtr devInfo, ref Guid interfaceClassGuid, uint memberIndex, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData);

	[DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr deviceInfoSet, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData, IntPtr deviceInterfaceDetailData, int deviceInterfaceDetailDataSize, ref int requiredSize, SP_DEVINFO_DATA deviceInfoData);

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

	public MyUsbClasscs()
	{
		ThreadPool.UnsafeQueueUserWorkItem(UsbAttackCheckThread, null);
	}

	public void UsbAttackCheckThread(object obj)
	{
		Guid HidGuid = default(Guid);
		int requiredSize = 0;
		MtxUsbAttack.WaitOne();
		lstDevices.Clear();
		HidD_GetHidGuid(ref HidGuid);
		bool flag = true;
		byte b = 0;
		int num = 0;
		bool flag2;
		do
		{
			hDevInfo = SetupDiGetClassDevs(ref HidGuid, 0u, IntPtr.Zero, (DIGCF)18);
			SP_DEVICE_INTERFACE_DATA deviceInterfaceData = default(SP_DEVICE_INTERFACE_DATA);
			deviceInterfaceData.cbSize = Marshal.SizeOf(deviceInterfaceData);
			flag2 = SetupDiEnumDeviceInterfaces(hDevInfo, IntPtr.Zero, ref HidGuid, b, ref deviceInterfaceData);
			SP_DEVINFO_DATA deviceInfoData = new SP_DEVINFO_DATA();
			flag2 = SetupDiGetDeviceInterfaceDetail(hDevInfo, ref deviceInterfaceData, IntPtr.Zero, 0, ref requiredSize, deviceInfoData);
			IntPtr intPtr = Marshal.AllocHGlobal(requiredSize);
			Marshal.StructureToPtr(new SP_DEVICE_INTERFACE_DETAIL_DATA
			{
				cbSize = Marshal.SizeOf(typeof(SP_DEVICE_INTERFACE_DETAIL_DATA))
			}, intPtr, fDeleteOld: false);
			flag2 = SetupDiGetDeviceInterfaceDetail(hDevInfo, ref deviceInterfaceData, intPtr, requiredSize, ref requiredSize, deviceInfoData);
			IntPtr ptr = (IntPtr)((int)intPtr + 4);
			string text = Marshal.PtrToStringAuto(ptr);
			if (flag2)
			{
				int count = lstDevices.Count;
				b++;
				if (text.IndexOf("vid_0416&pid_5020") >= 0)
				{
					MtxUsbDevice.WaitOne();
					MyUsbDevice myUsbDevice = new MyUsbDevice();
					myUsbDevice.PathName = text;
					myUsbDevice.ShowName = "USB" + num;
					lstDevices.Add(myUsbDevice);
					num++;
					MtxUsbDevice.ReleaseMutex();
				}
			}
		}
		while (flag2);
		if (evhUpdateDevices != null)
		{
			evhUpdateDevices(this, null);
		}
		MtxUsbAttack.ReleaseMutex();
	}
}
