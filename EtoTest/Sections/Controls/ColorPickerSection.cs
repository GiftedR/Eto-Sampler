using System.ComponentModel;
using Eto.Drawing;
using Eto.Forms;

namespace EtoTest.Sections.Controls
{
	[Section("Controls", typeof(ColorPicker))]
	public class ColorPickerSection : Panel, INotifyPropertyChanged
	{
		bool allowAlpha;

		public event PropertyChangedEventHandler PropertyChanged;

		public bool AllowAlpha
		{
			get { return allowAlpha; }
			set
			{
				if (allowAlpha != value)
				{
					allowAlpha = value;
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AllowAlpha)));
				}
			}
		}

		public ColorPickerSection()
		{
			Content = new StackLayout
			{
				Spacing = 5,
				Padding = 10,
				Items = 
				{
					CreateAllowAlpha(),
					TableLayout.Horizontal(5, "Default", Default()),
					TableLayout.Horizontal(5, "Initial Value", InitialValue())
				}
			};
		}

		Control CreateAllowAlpha()
		{
			CheckBox checkBox = new CheckBox { Text = "AllowAlpha" };
			checkBox.CheckedBinding.Bind(this, c => c.AllowAlpha);
			return checkBox;
		}

		Control Default()
		{
			ColorPicker control = new();
			control.Bind(c => c.AllowAlpha, this, c => c.AllowAlpha);
			LogEvents(control);
			return control;
		}

		Control InitialValue()
		{
			ColorPicker control = new ColorPicker { Value = Colors.Blue };
			control.Bind(c => c.AllowAlpha, this, c => c.AllowAlpha);
			LogEvents(control);
			return control;
		}

		void LogEvents(ColorPicker control)
		{
			control.ValueChanged += delegate
			{
				Log.Write(control, "SelectedColorChanged, Color: {0}", control.Value);
			};
		}
	}
}

