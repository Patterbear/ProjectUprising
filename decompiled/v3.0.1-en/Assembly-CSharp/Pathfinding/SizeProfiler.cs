using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000D1 RID: 209
	public class SizeProfiler
	{
		// Token: 0x06000792 RID: 1938 RVA: 0x00045E68 File Offset: 0x00044068
		public static void Initialize()
		{
			SizeProfiler.profiles.Clear();
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00045E74 File Offset: 0x00044074
		[Conditional("ASTAR_SizeProfile")]
		public static void Begin(string s, BinaryWriter stream)
		{
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00045E78 File Offset: 0x00044078
		[Conditional("ASTAR_SizeProfile")]
		public static void Begin(string s, BinaryWriter stream, bool autoClosing)
		{
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00045E7C File Offset: 0x0004407C
		[Conditional("ASTAR_SizeProfile")]
		public static void Begin(string s, Stream stream, bool autoClosing)
		{
			if (SizeProfiler.hasClosed || SizeProfiler.profiles.ContainsKey(SizeProfiler.lastOpen))
			{
			}
			SizeProfiler.ProfileSizePoint value = default(SizeProfiler.ProfileSizePoint);
			if (!SizeProfiler.profiles.ContainsKey(s))
			{
				SizeProfiler.profiles[s] = default(SizeProfiler.ProfileSizePoint);
			}
			else
			{
				value = SizeProfiler.profiles[s];
			}
			if (value.open)
			{
				Debug.LogWarning("Opening an already open entry (" + s + ")");
			}
			value.lastBegin = stream.Position;
			value.open = true;
			if (autoClosing)
			{
				SizeProfiler.hasClosed = false;
				SizeProfiler.lastOpen = s;
			}
			SizeProfiler.profiles[s] = value;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00045F38 File Offset: 0x00044138
		[Conditional("ASTAR_SizeProfile")]
		public static void End(string s, BinaryWriter stream)
		{
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00045F3C File Offset: 0x0004413C
		[Conditional("ASTAR_SizeProfile")]
		public static void End(string s, Stream stream)
		{
			if (!SizeProfiler.profiles.ContainsKey(s))
			{
				Debug.LogError("Can't end profile before one has started (" + s + ")");
				return;
			}
			SizeProfiler.ProfileSizePoint value = SizeProfiler.profiles[s];
			if (!value.open)
			{
				Debug.LogWarning("Cannot close an already closed entry (" + s + ")");
				return;
			}
			SizeProfiler.hasClosed = true;
			value.totalSize += stream.Position - value.lastBegin;
			value.open = false;
			SizeProfiler.profiles[s] = value;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00045FD4 File Offset: 0x000441D4
		[Conditional("ASTAR_SizeProfile")]
		public static void Log()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("============================\n\t\t\t\tSize Profile results:\n============================\n");
			foreach (KeyValuePair<string, SizeProfiler.ProfileSizePoint> keyValuePair in SizeProfiler.profiles)
			{
				stringBuilder.Append(keyValuePair.Key);
				stringBuilder.Append("\tused\t");
				stringBuilder.Append(AstarMath.FormatBytes((int)keyValuePair.Value.totalSize));
				stringBuilder.Append("\n");
			}
			Debug.Log(stringBuilder.ToString());
		}

		// Token: 0x040005D3 RID: 1491
		private static Dictionary<string, SizeProfiler.ProfileSizePoint> profiles = new Dictionary<string, SizeProfiler.ProfileSizePoint>();

		// Token: 0x040005D4 RID: 1492
		private static string lastOpen = string.Empty;

		// Token: 0x040005D5 RID: 1493
		private static bool hasClosed = false;

		// Token: 0x020000D2 RID: 210
		public struct ProfileSizePoint
		{
			// Token: 0x040005D6 RID: 1494
			public long lastBegin;

			// Token: 0x040005D7 RID: 1495
			public long totalSize;

			// Token: 0x040005D8 RID: 1496
			public bool open;
		}
	}
}
