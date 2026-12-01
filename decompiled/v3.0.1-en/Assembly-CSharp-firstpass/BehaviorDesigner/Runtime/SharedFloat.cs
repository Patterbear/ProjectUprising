using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200025C RID: 604
	[Serializable]
	public class SharedFloat : SharedVariable
	{
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x0002554C File Offset: 0x0002374C
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x00025554 File Offset: 0x00023754
		public float Value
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

		// Token: 0x06000AFD RID: 2813 RVA: 0x00025570 File Offset: 0x00023770
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00025580 File Offset: 0x00023780
		public override void SetValue(object value)
		{
			this.mValue = (float)value;
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x00025590 File Offset: 0x00023790
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x000255A0 File Offset: 0x000237A0
		public static implicit operator SharedFloat(float value)
		{
			return new SharedFloat
			{
				mValue = value
			};
		}

		// Token: 0x0400080A RID: 2058
		[SerializeField]
		private float mValue;
	}
}
