using System;
using System.Threading;
using UnityEngine;

namespace EB
{
	// Token: 0x020003EB RID: 1003
	public class FusionMemory
	{
		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x00067234 File Offset: 0x00065434
		public static FusionMemory instance
		{
			get
			{
				if (FusionMemory.instanceInternal == null)
				{
					FusionMemory.instanceInternal = new FusionMemory();
				}
				return FusionMemory.instanceInternal;
			}
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x00067250 File Offset: 0x00065450
		private uint FusionMem()
		{
			return this._currentMem;
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x00067258 File Offset: 0x00065458
		private void StartDebugThread()
		{
			if (!this._started)
			{
				this._started = true;
				Thread thread = new Thread(delegate()
				{
					AndroidJNI.AttachCurrentThread();
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Debug");
					if (androidJavaClass == null)
					{
						return;
					}
					for (;;)
					{
						long num = androidJavaClass.CallStatic<long>("getPss", new object[0]);
						this._currentMem = (uint)num * 1024U;
						Thread.Sleep(10000);
					}
				});
				thread.Start();
			}
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x00067290 File Offset: 0x00065490
		public static uint Memory()
		{
			return FusionMemory.instance.FusionMem();
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x0006729C File Offset: 0x0006549C
		public static void ReportMemory(string s)
		{
			Debug.Log(s + FusionMemory.instance.FusionMem(), new object[0]);
		}

		// Token: 0x0400101B RID: 4123
		private const int kDebugThreadSleep = 10000;

		// Token: 0x0400101C RID: 4124
		private static FusionMemory instanceInternal;

		// Token: 0x0400101D RID: 4125
		private bool _started;

		// Token: 0x0400101E RID: 4126
		private uint _currentMem;
	}
}
