using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000264 RID: 612
	[Serializable]
	public class SharedObjectList : SharedVariable
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x000258D0 File Offset: 0x00023AD0
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x000258D8 File Offset: 0x00023AD8
		public List<UnityEngine.Object> Value
		{
			get
			{
				return this.mValue;
			}
			set
			{
				this.mValue = value;
			}
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x000258E4 File Offset: 0x00023AE4
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x000258EC File Offset: 0x00023AEC
		public override void SetValue(object value)
		{
			this.mValue = (List<UnityEngine.Object>)value;
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x000258FC File Offset: 0x00023AFC
		public override string ToString()
		{
			return (this.mValue != null) ? (this.mValue.Count + " Objects") : "null";
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x00025930 File Offset: 0x00023B30
		public static implicit operator SharedObjectList(List<UnityEngine.Object> value)
		{
			return new SharedObjectList
			{
				mValue = value
			};
		}

		// Token: 0x04000813 RID: 2067
		[SerializeField]
		private List<UnityEngine.Object> mValue;
	}
}
