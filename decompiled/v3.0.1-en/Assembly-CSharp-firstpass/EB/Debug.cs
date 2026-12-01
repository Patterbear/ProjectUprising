using System;
using System.Collections;
using EB.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x0200034E RID: 846
	public static class Debug
	{
		// Token: 0x060014AC RID: 5292 RVA: 0x00054694 File Offset: 0x00052894
		public static string Format(object message, params object[] args)
		{
			string text = (args.Length != 0) ? string.Format(Debug._provider, message.ToString(), args) : message.ToString();
			return text.Substring(0, Mathf.Min(text.Length, 60000));
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x000546E0 File Offset: 0x000528E0
		public static void LogChannelIf(bool condition, string channel, object message, params object[] args)
		{
			if (condition)
			{
				Debug.Log(string.Concat(new object[]
				{
					"[",
					channel,
					"] ",
					message
				}), args);
			}
		}

		// Token: 0x060014AE RID: 5294 RVA: 0x00054714 File Offset: 0x00052914
		public static void LogIf(bool condition, object message, params object[] args)
		{
			if (condition)
			{
				Debug.Log(message, args);
			}
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x00054724 File Offset: 0x00052924
		public static void LogChannel(string channel, object message, params object[] args)
		{
			Debug.Log(string.Concat(new object[]
			{
				"[",
				channel,
				"] ",
				message
			}), args);
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x00054750 File Offset: 0x00052950
		public static void Log(object message, params object[] args)
		{
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(DateTime.UtcNow.ToString() + " I:" + Debug.Format(message, args));
			}
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x000547BC File Offset: 0x000529BC
		public static void LogChannelWarning(string channel, object message, params object[] args)
		{
			Debug.LogWarning(string.Concat(new object[]
			{
				"[",
				channel,
				"] ",
				message
			}), args);
		}

		// Token: 0x060014B2 RID: 5298 RVA: 0x000547E8 File Offset: 0x000529E8
		public static void LogWarning(object message, params object[] args)
		{
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(DateTime.UtcNow.ToString() + " W: " + Debug.Format(message, args));
			}
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x00054854 File Offset: 0x00052A54
		public static void LogChannelError(string channel, object message, params object[] args)
		{
			Debug.LogError(string.Concat(new object[]
			{
				"[",
				channel,
				"] ",
				message
			}), args);
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x00054880 File Offset: 0x00052A80
		public static void LogError(object message, params object[] args)
		{
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(DateTime.UtcNow.ToString() + " E: " + Debug.Format(message, args));
			}
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x000548EC File Offset: 0x00052AEC
		public static void Dump(Hashtable table)
		{
			ArrayList arrayList = new ArrayList();
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				foreach (object obj in Debug._buffer)
				{
					string value = (string)obj;
					arrayList.Add(value);
				}
			}
			table["log"] = arrayList;
		}

		// Token: 0x04000D8F RID: 3471
		private const string PREFIX_WARN = " W: ";

		// Token: 0x04000D90 RID: 3472
		private const string PREFIX_ERROR = " E: ";

		// Token: 0x04000D91 RID: 3473
		public static bool _enableLogging = true;

		// Token: 0x04000D92 RID: 3474
		private static CircularBuffer _buffer = new CircularBuffer(256);

		// Token: 0x04000D93 RID: 3475
		public static int MaxLength = 13000;

		// Token: 0x04000D94 RID: 3476
		private static Debug.FormatProvider _provider = new Debug.FormatProvider();

		// Token: 0x0200034F RID: 847
		private class FormatProvider : IFormatProvider, ICustomFormatter
		{
			// Token: 0x060014B7 RID: 5303 RVA: 0x000549A8 File Offset: 0x00052BA8
			public object GetFormat(Type formatType)
			{
				return this;
			}

			// Token: 0x060014B8 RID: 5304 RVA: 0x000549AC File Offset: 0x00052BAC
			public string Format(string format, object arg, IFormatProvider formatProvider)
			{
				string text = string.Empty;
				if (arg != null)
				{
					text = arg.ToString();
					if (arg is ICollection)
					{
						text = (JSON.Stringify(arg) ?? text);
					}
				}
				else
				{
					text = "null";
				}
				return text;
			}
		}
	}
}
