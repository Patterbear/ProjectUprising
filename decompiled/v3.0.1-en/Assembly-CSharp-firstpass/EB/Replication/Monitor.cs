using System;

namespace EB.Replication
{
	// Token: 0x02000420 RID: 1056
	public class Monitor
	{
		// Token: 0x06001A13 RID: 6675 RVA: 0x0006FD9C File Offset: 0x0006DF9C
		public static void RecordRPCReceived()
		{
			Monitor.CheckBuckets();
			Monitor._timeBuckets[Monitor._currentBucket].RecordRPCReceived();
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x0006FDB4 File Offset: 0x0006DFB4
		public static void RecordRPCSent()
		{
			Monitor.CheckBuckets();
			Monitor._timeBuckets[Monitor._currentBucket].RecordRPCSent();
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x0006FDCC File Offset: 0x0006DFCC
		public static void RecordPing(long millisecondTimestamp)
		{
			Monitor.CheckBuckets();
			int num = (int)(Monitor.GetNowMilliseconds() - millisecondTimestamp);
			Monitor._timeBuckets[Monitor._currentBucket].RecordPing(num / 2);
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x0006FDFC File Offset: 0x0006DFFC
		private static void CheckBuckets()
		{
			if (Monitor._timeBuckets == null)
			{
				Monitor._timeBuckets = new Monitor.Bucket[5];
				for (int i = 0; i < Monitor._timeBuckets.Length; i++)
				{
					Monitor._timeBuckets[i] = new Monitor.Bucket();
				}
			}
			int num = Time.Now % Monitor._timeBuckets.Length;
			if (num != Monitor._currentBucket)
			{
				Monitor._currentBucket = num;
				Monitor._timeBuckets[num].Reset();
			}
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x0006FE70 File Offset: 0x0006E070
		public static float GetPing()
		{
			if (Monitor._timeBuckets == null)
			{
				return 0f;
			}
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < Monitor._timeBuckets.Length; i++)
			{
				num += (float)Monitor._timeBuckets[i].totalPingTime;
				num2 += (float)Monitor._timeBuckets[i].totalPings;
			}
			return num / num2;
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x0006FED4 File Offset: 0x0006E0D4
		public static float GetRPCReceivedFrequency()
		{
			if (Monitor._timeBuckets == null)
			{
				return 0f;
			}
			float num = 0f;
			for (int i = 0; i < Monitor._timeBuckets.Length; i++)
			{
				num += (float)Monitor._timeBuckets[i].totalReceived;
			}
			return num / (float)Monitor._timeBuckets.Length;
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x0006FF2C File Offset: 0x0006E12C
		public static float GetRPCSentFrequency()
		{
			if (Monitor._timeBuckets == null)
			{
				return 0f;
			}
			float num = 0f;
			for (int i = 0; i < Monitor._timeBuckets.Length; i++)
			{
				num += (float)Monitor._timeBuckets[i].totalSent;
			}
			return num / (float)Monitor._timeBuckets.Length;
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x0006FF84 File Offset: 0x0006E184
		public static long GetNowMilliseconds()
		{
			DateTime d = DateTime.UtcNow;
			if (d.Kind == DateTimeKind.Local)
			{
				d = d.ToUniversalTime();
			}
			return (long)(d - Monitor._epoc).TotalMilliseconds;
		}

		// Token: 0x04001182 RID: 4482
		private const int kNumBuckets = 5;

		// Token: 0x04001183 RID: 4483
		private static readonly DateTime _epoc = new DateTime(1970, 1, 1);

		// Token: 0x04001184 RID: 4484
		private static Monitor.Bucket[] _timeBuckets;

		// Token: 0x04001185 RID: 4485
		private static int _currentBucket = 0;

		// Token: 0x02000421 RID: 1057
		private class Bucket
		{
			// Token: 0x06001A1C RID: 6684 RVA: 0x0006FFC8 File Offset: 0x0006E1C8
			public void Reset()
			{
				this.totalReceived = 0;
				this.totalSent = 0;
				this.totalPings = 0;
				this.totalPingTime = 0;
			}

			// Token: 0x06001A1D RID: 6685 RVA: 0x0006FFE8 File Offset: 0x0006E1E8
			public void RecordRPCReceived()
			{
				this.totalReceived++;
			}

			// Token: 0x06001A1E RID: 6686 RVA: 0x0006FFF8 File Offset: 0x0006E1F8
			public void RecordRPCSent()
			{
				this.totalSent++;
			}

			// Token: 0x06001A1F RID: 6687 RVA: 0x00070008 File Offset: 0x0006E208
			public void RecordPing(int duration)
			{
				this.totalPings++;
				this.totalPingTime += duration;
			}

			// Token: 0x04001186 RID: 4486
			public int totalReceived;

			// Token: 0x04001187 RID: 4487
			public int totalSent;

			// Token: 0x04001188 RID: 4488
			public int totalPingTime;

			// Token: 0x04001189 RID: 4489
			public int totalPings;
		}
	}
}
