using Eto;
using Eto.Drawing;
using Eto.Forms;

namespace EtoTest
{
	public static class TestIcons
	{
		public static Icon TestIcon => Icon.FromResource("EtoTest.Images.TestIcon.ico");

		public static Bitmap TestImage => Platform.Instance.Supports<Bitmap>() ? Bitmap.FromResource("EtoTest.Images.TestImage.png") : null;

		public static Bitmap Textures => Bitmap.FromResource("EtoTest.Images.Textures.png");

		public static Bitmap TexturesIndexed => Bitmap.FromResource("EtoTest.Images.Textures.gif");

		public static Icon Logo => Icon.FromResource("EtoTest.Images.Logo.png");

		public static Bitmap LogoBitmap => Bitmap.FromResource("EtoTest.Images.Logo.png");

		public static Icon Logo288 => Icon.FromResource("EtoTest.Images.LogoWith288DPI.png");

		public static Bitmap Logo288Bitmap => Bitmap.FromResource("EtoTest.Images.LogoWith288DPI.png");

		public static Cursor TestCursor => Cursor.FromResource("EtoTest.Images.Busy.cur");
	}
}
