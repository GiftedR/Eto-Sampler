using System;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Text;
using Eto.Forms;

namespace EtoTest
{
	public static class Log
	{
		static StringBuilder s_deferredLog;

		public static void Write(object sender, string message, params object[] args)
		{
			var sb = new StringBuilder();
			sb.AppendFormat("[{0:HH:mm:ss}] ", DateTime.Now);
			if (sender != null)
				sb.AppendFormat("Sender: {0}, ", sender);
			if (args?.Length > 0)
				sb.AppendFormat(message, args);
			else
				sb.Append(message);
			sb.Append("\n");

			var form = Application.Instance?.MainForm as MainForm;
			var eventLog = form?.EventLog;
			if (eventLog != null)
			{
				eventLog.Append(sb.ToString(), true);
				return;
			}

			if (Application.Instance != null)
			{
				if (s_deferredLog == null)
				{
					// so we can show log events before the main form is shown
					Application.Instance.Initialized += (s2, e) =>
					{
						var eventLog2 = (Application.Instance.MainForm as MainForm)?.EventLog;
						if (eventLog2 != null)
						{
							eventLog2.Append(s_deferredLog.ToString(), true);
							s_deferredLog.Clear();
						}
					};
					s_deferredLog = new StringBuilder();
				}
				s_deferredLog.Append(sb.ToString());
			}

			Console.WriteLine(sb.ToString());
		}

		public static string DataToHumanReadable(long dataSize, bool isBits = false)
		{
			if (isBits) return DataToHumanReadable(dataSize / 8);

			StringBuilder sb = new();
			if (dataSize > PBTOBYTE)
			{
				sb.Append(dataSize / PBTOBYTE);
				sb.Append(" PB");
			}
			else if (dataSize > TBTOBYTE)
			{
				sb.Append(dataSize / TBTOBYTE);
				sb.Append(" TB");
			}
			else if (dataSize > GBTOBYTE)
			{
				sb.Append(dataSize / GBTOBYTE);
				sb.Append(" GB");
			}
			else if (dataSize > MBTOBYTE)
			{
				sb.Append(dataSize / MBTOBYTE);
				sb.Append(" MB");
			}
			else if (dataSize > KBTOBYTE)
			{
				sb.Append(dataSize / KBTOBYTE);
				sb.Append(" KB");
			}
			else
			{
				sb.Append(dataSize);
				sb.Append(" B");
			}

			return sb.ToString();
		}

		private const long KBTOBYTE = 1000;
		private const long MBTOBYTE = 1000000;
		private const long GBTOBYTE = 1000000000;
		private const long TBTOBYTE = 1000000000000;
		private const long PBTOBYTE = 1000000000000000;
	}
}
