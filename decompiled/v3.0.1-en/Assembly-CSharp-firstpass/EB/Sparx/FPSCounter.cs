using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000580 RID: 1408
	public class FPSCounter
	{
		// Token: 0x0600265E RID: 9822 RVA: 0x0009D490 File Offset: 0x0009B690
		public FPSCounter()
		{
			this._BucketedFrames = new Dictionary<FPSCounter.FRAME_BUCKETS, int>();
			this._BucketFrameTimes = new int[Enum.GetValues(typeof(FPSCounter.FRAME_BUCKETS)).Length];
			int num = 0;
			foreach (object obj in Enum.GetValues(typeof(FPSCounter.FRAME_BUCKETS)))
			{
				FPSCounter.FRAME_BUCKETS frame_BUCKETS = (FPSCounter.FRAME_BUCKETS)((int)obj);
				this._BucketFrameTimes[num] = (int)frame_BUCKETS;
				num++;
			}
			this.ResetAndStartCounter();
		}

		// Token: 0x0600265F RID: 9823 RVA: 0x0009D548 File Offset: 0x0009B748
		public void Update()
		{
			if (this._Paused)
			{
				return;
			}
			this._Frames++;
			int num = Mathf.FloorToInt(1f / Time.deltaTime);
			for (int i = this._BucketFrameTimes.Length - 1; i >= 0; i--)
			{
				if (num >= this._BucketFrameTimes[i])
				{
					Dictionary<FPSCounter.FRAME_BUCKETS, int> bucketedFrames;
					Dictionary<FPSCounter.FRAME_BUCKETS, int> dictionary = bucketedFrames = this._BucketedFrames;
					FPSCounter.FRAME_BUCKETS key2;
					FPSCounter.FRAME_BUCKETS key = key2 = (FPSCounter.FRAME_BUCKETS)this._BucketFrameTimes[i];
					int num2 = bucketedFrames[key2];
					dictionary[key] = num2 + 1;
					break;
				}
			}
		}

		// Token: 0x06002660 RID: 9824 RVA: 0x0009D5D4 File Offset: 0x0009B7D4
		public void ResetAndStartCounter()
		{
			Debug.Log("PerformanceFPS: ResetAndStartCounter", new object[0]);
			this._Paused = false;
			this._Frames = 0;
			this._ElapsedTime = 0f;
			this._StartTime = Time.time;
			foreach (object obj in Enum.GetValues(typeof(FPSCounter.FRAME_BUCKETS)))
			{
				FPSCounter.FRAME_BUCKETS key = (FPSCounter.FRAME_BUCKETS)((int)obj);
				this._BucketedFrames[key] = 0;
			}
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x0009D688 File Offset: 0x0009B888
		public void PauseCounter()
		{
			if (!this._Paused)
			{
				this._ElapsedTime += Time.time - this._StartTime;
				this._Paused = true;
				Debug.Log("PerformanceFPS: PauseCounter, _ElapsedTime = " + this._ElapsedTime, new object[0]);
			}
		}

		// Token: 0x06002662 RID: 9826 RVA: 0x0009D6E0 File Offset: 0x0009B8E0
		public void UnPauseCounter()
		{
			if (this._Paused)
			{
				this._StartTime = Time.time;
				this._Paused = false;
				Debug.Log("PerformanceFPS: UnPauseCounter", new object[0]);
			}
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x0009D710 File Offset: 0x0009B910
		public float GetCurrentFPS()
		{
			float time = Time.time;
			float num = this._ElapsedTime;
			if (!this._Paused)
			{
				num += time - this._StartTime;
			}
			Debug.Log(string.Concat(new object[]
			{
				"PerformanceFPS: GetCurrentFPS ",
				this._Frames,
				" ",
				num
			}), new object[0]);
			if (num >= 5f)
			{
				return (float)this._Frames / num;
			}
			return -1f;
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x0009D798 File Offset: 0x0009B998
		public int GetTotalFrames()
		{
			return this._Frames;
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x0009D7A0 File Offset: 0x0009B9A0
		public Dictionary<FPSCounter.FRAME_BUCKETS, int> GetCurrentFrameBuckets()
		{
			return this._BucketedFrames;
		}

		// Token: 0x040017AF RID: 6063
		private bool _Paused;

		// Token: 0x040017B0 RID: 6064
		private int _Frames;

		// Token: 0x040017B1 RID: 6065
		private float _StartTime;

		// Token: 0x040017B2 RID: 6066
		private float _ElapsedTime;

		// Token: 0x040017B3 RID: 6067
		private Dictionary<FPSCounter.FRAME_BUCKETS, int> _BucketedFrames;

		// Token: 0x040017B4 RID: 6068
		private int[] _BucketFrameTimes;

		// Token: 0x02000581 RID: 1409
		public enum FRAME_BUCKETS
		{
			// Token: 0x040017B6 RID: 6070
			Slow,
			// Token: 0x040017B7 RID: 6071
			Over_11 = 11,
			// Token: 0x040017B8 RID: 6072
			Over_13 = 13,
			// Token: 0x040017B9 RID: 6073
			Over_15 = 15,
			// Token: 0x040017BA RID: 6074
			Over_17 = 17,
			// Token: 0x040017BB RID: 6075
			Over_19 = 19,
			// Token: 0x040017BC RID: 6076
			Over_21 = 21,
			// Token: 0x040017BD RID: 6077
			Over_23 = 23,
			// Token: 0x040017BE RID: 6078
			Over_25 = 25,
			// Token: 0x040017BF RID: 6079
			Over_27 = 27,
			// Token: 0x040017C0 RID: 6080
			Over_29 = 29,
			// Token: 0x040017C1 RID: 6081
			Over_31 = 31,
			// Token: 0x040017C2 RID: 6082
			Over_33 = 33,
			// Token: 0x040017C3 RID: 6083
			Over_35 = 35,
			// Token: 0x040017C4 RID: 6084
			Over_37 = 37,
			// Token: 0x040017C5 RID: 6085
			Over_39 = 39,
			// Token: 0x040017C6 RID: 6086
			Over_41 = 41,
			// Token: 0x040017C7 RID: 6087
			Over_43 = 43,
			// Token: 0x040017C8 RID: 6088
			Over_45 = 45
		}
	}
}
