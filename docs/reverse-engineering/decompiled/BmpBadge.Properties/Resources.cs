using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace BmpBadge.Properties;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
public class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("BmpBadge.Properties.Resources", typeof(Resources).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	public static Bitmap Animation
	{
		get
		{
			object obj = ResourceManager.GetObject("Animation", resourceCulture);
			return (Bitmap)obj;
		}
	}

	public static Bitmap ff0000ff
	{
		get
		{
			object obj = ResourceManager.GetObject("ff0000ff", resourceCulture);
			return (Bitmap)obj;
		}
	}

	public static Bitmap ff00ff00
	{
		get
		{
			object obj = ResourceManager.GetObject("ff00ff00", resourceCulture);
			return (Bitmap)obj;
		}
	}

	public static Bitmap ff00ffff
	{
		get
		{
			object obj = ResourceManager.GetObject("ff00ffff", resourceCulture);
			return (Bitmap)obj;
		}
	}

	public static Bitmap ffff0000
	{
		get
		{
			object obj = ResourceManager.GetObject("ffff0000", resourceCulture);
			return (Bitmap)obj;
		}
	}

	public static Bitmap ffff00ff
	{
		get
		{
			object obj = ResourceManager.GetObject("ffff00ff", resourceCulture);
			return (Bitmap)obj;
		}
	}

	public static Bitmap ffffff00
	{
		get
		{
			object obj = ResourceManager.GetObject("ffffff00", resourceCulture);
			return (Bitmap)obj;
		}
	}

	public static Bitmap ffffffff
	{
		get
		{
			object obj = ResourceManager.GetObject("ffffffff", resourceCulture);
			return (Bitmap)obj;
		}
	}

	public static Bitmap Snow
	{
		get
		{
			object obj = ResourceManager.GetObject("Snow", resourceCulture);
			return (Bitmap)obj;
		}
	}

	public static Bitmap Split
	{
		get
		{
			object obj = ResourceManager.GetObject("Split", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal Resources()
	{
	}
}
