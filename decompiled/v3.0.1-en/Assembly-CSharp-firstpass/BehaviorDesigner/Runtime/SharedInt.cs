using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000261 RID: 609
	[Serializable]
	public class SharedInt : SharedVariable
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00025774 File Offset: 0x00023974
		// (set) Token: 0x06000B19 RID: 2841 RVA: 0x0002577C File Offset: 0x0002397C
		public int Value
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

		// Token: 0x06000B1A RID: 2842 RVA: 0x00025798 File Offset: 0x00023998
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x000257A8 File Offset: 0x000239A8
		public override void SetValue(object value)
		{
			this.mValue = (int)value;
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x000257B8 File Offset: 0x000239B8
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x000257C8 File Offset: 0x000239C8
		public static implicit operator SharedInt(int value)
		{
			return new SharedInt
			{
				mValue = value
			};
		}

		// Token: 0x04000810 RID: 2064
		[SerializeField]
		private int mValue;
	}
}
