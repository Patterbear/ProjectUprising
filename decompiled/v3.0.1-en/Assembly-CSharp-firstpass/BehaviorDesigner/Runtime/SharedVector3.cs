using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200026C RID: 620
	[Serializable]
	public class SharedVector3 : SharedVariable
	{
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x00025CF4 File Offset: 0x00023EF4
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x00025CFC File Offset: 0x00023EFC
		public Vector3 Value
		{
			get
			{
				return this.mValue;
			}
			set
			{
				if (this.mValue != value)
				{
					base.ValueChanged();
				}
				this.mValue = value;
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00025D1C File Offset: 0x00023F1C
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00025D2C File Offset: 0x00023F2C
		public override void SetValue(object value)
		{
			this.mValue = (Vector3)value;
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00025D3C File Offset: 0x00023F3C
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x00025D4C File Offset: 0x00023F4C
		public static implicit operator SharedVector3(Vector3 value)
		{
			return new SharedVector3
			{
				mValue = value
			};
		}

		// Token: 0x0400081E RID: 2078
		[SerializeField]
		private Vector3 mValue;
	}
}
