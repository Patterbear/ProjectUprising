using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000266 RID: 614
	[Serializable]
	public class SharedRect : SharedVariable
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x000259D0 File Offset: 0x00023BD0
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x000259D8 File Offset: 0x00023BD8
		public Rect Value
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

		// Token: 0x06000B3D RID: 2877 RVA: 0x000259F8 File Offset: 0x00023BF8
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x00025A08 File Offset: 0x00023C08
		public override void SetValue(object value)
		{
			this.mValue = (Rect)value;
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x00025A18 File Offset: 0x00023C18
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x00025A28 File Offset: 0x00023C28
		public static implicit operator SharedRect(Rect value)
		{
			return new SharedRect
			{
				mValue = value
			};
		}

		// Token: 0x04000815 RID: 2069
		[SerializeField]
		private Rect mValue;
	}
}
