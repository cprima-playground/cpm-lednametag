using System;
using System.Diagnostics;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;
using SplashDialog;

namespace BmpBadge;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
		Splasher.Splash = new SplashScreen();
		Splasher.ShowSplash();
		Application.ThreadException += Application_ThreadException;
		AppDomain currentDomain = AppDomain.CurrentDomain;
		currentDomain.UnhandledException += currentDomain_UnhandledException;
		Application.ThreadExit += Application_ThreadExit;
		try
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			WindowsPrincipal windowsPrincipal = new WindowsPrincipal(current);
			if (windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator))
			{
				Application.Run(new MainForm());
			}
			else
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo();
				processStartInfo.UseShellExecute = true;
				processStartInfo.WorkingDirectory = Environment.CurrentDirectory;
				processStartInfo.FileName = Application.ExecutablePath;
				processStartInfo.Verb = "runas";
				Process.Start(processStartInfo);
			}
			Splasher.CloseSplash();
		}
		catch (UnauthorizedAccessException)
		{
			MessageBox.Show("对端口的访问被拒绝");
		}
	}

	private static void Application_ThreadExit(object sender, EventArgs e)
	{
		try
		{
			throw new Exception("The method or operation is not implemented.");
		}
		catch
		{
		}
	}

	private static void currentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		try
		{
			throw new Exception("The method or operation is not implemented.");
		}
		catch
		{
		}
	}

	private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
	{
		try
		{
			throw new Exception("The method or operation is not implemented.");
		}
		catch
		{
		}
	}
}
