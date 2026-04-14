
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Eto;
using Eto.Drawing;
using EtoTest.Sections.Behaviors;

namespace EtoTest
{
	public class Settings
	{
		static string AppSettingsFolder => EtoEnvironment.GetFolderPath(EtoSpecialFolder.ApplicationSettings);
		static string SettingsFile => Path.Combine(AppSettingsFolder, "mainform.json");

		public string InitialSection { get; set; }

		public bool SaveInitialSection { get; set; }

		public string LastUnitTestFilter { get; set; }

		public Rectangle? LastFormPosition { get; set; }
		
		public string LastTheme { get; set; }

		bool _GridViewSection_SaveColumnDisplayIndexes;
		public bool GridViewSection_SaveColumnDisplayIndexes
		{
			get => _GridViewSection_SaveColumnDisplayIndexes;
			set
			{
				_GridViewSection_SaveColumnDisplayIndexes = value;
				if (!value)
				{
					GridViewSection_ColumnWidths = null;
					GridViewSection_ColumnAutoSize = null;
					GridViewSection_DisplayIndexes = null;
					GridViewSection_VisibleIndexes = null;
				}
			}
		}
		public List<int> GridViewSection_ColumnWidths { get; set; }
		public List<bool> GridViewSection_ColumnAutoSize { get; set; }
		public List<int> GridViewSection_DisplayIndexes { get; set; }
		public List<bool> GridViewSection_VisibleIndexes { get; set; }
		public WindowsSection.SettingsWindow WindowSettings { get; set; } = new WindowsSection.SettingsWindow();


		public static Settings Load()
		{
			try
			{
				if (File.Exists(SettingsFile))
					return JsonSerializer.Deserialize<Settings>(File.ReadAllText(SettingsFile)) ?? new Settings();
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error reading settings: {ex}");
			}
			return new Settings();
		}

		public void Save()
		{
			try
			{
				var str = JsonSerializer.Serialize(this);
				File.WriteAllText(SettingsFile, str);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error writing settings: {ex}");
			}

		}
	}
}

