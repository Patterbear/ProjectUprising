using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000625 RID: 1573
	public class EBMonitor
	{
		// Token: 0x06002C5F RID: 11359 RVA: 0x000B3FC4 File Offset: 0x000B21C4
		public EBMonitor()
		{
			this.Info.Add(new EBMonitor.EBMonitorInfo());
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x000B4008 File Offset: 0x000B2208
		public EBMonitor(EBMonitor toClone)
		{
			this.DisplayRect = toClone.DisplayRect;
			this.Scrollview = toClone.Scrollview;
			foreach (EBMonitor.EBMonitorInfo toClone2 in toClone.Info)
			{
				this.Info.Add(new EBMonitor.EBMonitorInfo(toClone2));
			}
		}

		// Token: 0x04001AF2 RID: 6898
		public Rect DisplayRect;

		// Token: 0x04001AF3 RID: 6899
		public Vector2 Scrollview = new Vector2(0f, 0f);

		// Token: 0x04001AF4 RID: 6900
		public List<EBMonitor.EBMonitorInfo> Info = new List<EBMonitor.EBMonitorInfo>();

		// Token: 0x02000626 RID: 1574
		public class EBMonitorInfo
		{
			// Token: 0x06002C61 RID: 11361 RVA: 0x000B40B8 File Offset: 0x000B22B8
			public EBMonitorInfo()
			{
			}

			// Token: 0x06002C62 RID: 11362 RVA: 0x000B40C0 File Offset: 0x000B22C0
			public EBMonitorInfo(EBMonitor.EBMonitorInfo toClone)
			{
				this.Instance = toClone.Instance;
				this.Members = new MemberInfo[toClone.Members.Length];
				Array.Copy(toClone.Members, this.Members, toClone.Members.Length);
			}

			// Token: 0x06002C63 RID: 11363 RVA: 0x000B410C File Offset: 0x000B230C
			public EBMonitorInfo(object instance, MemberInfo[] members)
			{
				this.Instance = instance;
				this.Members = members;
			}

			// Token: 0x04001AF5 RID: 6901
			public object Instance;

			// Token: 0x04001AF6 RID: 6902
			public MemberInfo[] Members;
		}
	}
}
