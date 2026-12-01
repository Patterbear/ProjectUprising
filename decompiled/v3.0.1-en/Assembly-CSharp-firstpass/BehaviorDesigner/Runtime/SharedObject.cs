using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000263 RID: 611
	[Serializable]
	public class SharedObject : SharedVariable
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x0002584C File Offset: 0x00023A4C
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x00025854 File Offset: 0x00023A54
		public UnityEngine.Object Value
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

		// Token: 0x06000B28 RID: 2856 RVA: 0x00025860 File Offset: 0x00023A60
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x00025868 File Offset: 0x00023A68
		public override void SetValue(object value)
		{
			this.mValue = (UnityEngine.Object)value;
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00025878 File Offset: 0x00023A78
		public override string ToString()
		{
			return (!(this.mValue == null)) ? this.mValue.name : "null";
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x000258AC File Offset: 0x00023AAC
		public static explicit operator SharedObject(UnityEngine.Object value)
		{
			return new SharedObject
			{
				mValue = value
			};
		}

		// Token: 0x04000812 RID: 2066
		[SerializeField]
		private UnityEngine.Object mValue;
	}
}
