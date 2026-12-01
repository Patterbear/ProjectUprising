using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000396 RID: 918
	public static class Time
	{
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060016B1 RID: 5809 RVA: 0x0005F344 File Offset: 0x0005D544
		public static bool Valid
		{
			get
			{
				return Time._offset > 0;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060016B2 RID: 5810 RVA: 0x0005F350 File Offset: 0x0005D550
		// (set) Token: 0x060016B3 RID: 5811 RVA: 0x0005F358 File Offset: 0x0005D558
		public static int Now
		{
			get
			{
				return Time.GetNow();
			}
			set
			{
				Time.SetNow(value);
			}
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x0005F360 File Offset: 0x0005D560
		private static int GetNow()
		{
			if (!Time.Valid)
			{
				return Time.ToPosixTime(DateTime.UtcNow);
			}
			int result;
			try
			{
				result = Mathf.FloorToInt(Time.realtimeSinceStartup) + Time._offset;
			}
			catch
			{
				result = Time.ToPosixTime(DateTime.UtcNow);
			}
			return result;
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x0005F3D0 File Offset: 0x0005D5D0
		public static int Since(DateTime dt)
		{
			int b = (int)(DateTime.Now - dt).TotalSeconds;
			return Mathf.Max(0, b);
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x0005F3FC File Offset: 0x0005D5FC
		public static int Since(int t)
		{
			return Mathf.Max(0, Time.Now - t);
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x0005F40C File Offset: 0x0005D60C
		private static void SetNow(int value)
		{
			Time._offset = value - Mathf.FloorToInt(Time.realtimeSinceStartup);
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x0005F420 File Offset: 0x0005D620
		public static int ToPosixTime(DateTime time)
		{
			if (time.Kind == DateTimeKind.Local)
			{
				time = time.ToUniversalTime();
			}
			return (int)(time - Time._epoc).TotalSeconds;
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x0005F458 File Offset: 0x0005D658
		public static DateTime FromPosixTime(int time)
		{
			return Time._epoc + TimeSpan.FromSeconds((double)time);
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x0005F46C File Offset: 0x0005D66C
		public static float deltaTime
		{
			get
			{
				return Time.deltaTime;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060016BB RID: 5819 RVA: 0x0005F474 File Offset: 0x0005D674
		// (set) Token: 0x060016BC RID: 5820 RVA: 0x0005F47C File Offset: 0x0005D67C
		public static float timeScale
		{
			get
			{
				return Time.timeScale;
			}
			set
			{
				Time.timeScale = value;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060016BD RID: 5821 RVA: 0x0005F484 File Offset: 0x0005D684
		public static float realtimeSinceStartup
		{
			get
			{
				return Time.realtimeSinceStartup;
			}
		}

		// Token: 0x04000EB7 RID: 3767
		private static int _offset = -1;

		// Token: 0x04000EB8 RID: 3768
		private static DateTime _epoc = new DateTime(1970, 1, 1);
	}
}
