using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB
{
	// Token: 0x0200039F RID: 927
	public static class WaitFor
	{
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06001725 RID: 5925 RVA: 0x00061B18 File Offset: 0x0005FD18
		public static WaitForEndOfFrame EndOfFrame
		{
			get
			{
				return WaitFor._endOfFrame;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06001726 RID: 5926 RVA: 0x00061B20 File Offset: 0x0005FD20
		public static WaitForFixedUpdate FixedUpdate
		{
			get
			{
				return WaitFor._fixedUpdate;
			}
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x00061B28 File Offset: 0x0005FD28
		public static WaitForSeconds Get(float seconds)
		{
			if (!WaitFor._timeInterval.ContainsKey(seconds))
			{
				WaitFor._timeInterval.Add(seconds, new WaitForSeconds(seconds));
			}
			return WaitFor._timeInterval[seconds];
		}

		// Token: 0x04000ED3 RID: 3795
		private static Dictionary<float, WaitForSeconds> _timeInterval = new Dictionary<float, WaitForSeconds>(100);

		// Token: 0x04000ED4 RID: 3796
		private static WaitForEndOfFrame _endOfFrame = new WaitForEndOfFrame();

		// Token: 0x04000ED5 RID: 3797
		private static WaitForFixedUpdate _fixedUpdate = new WaitForFixedUpdate();
	}
}
