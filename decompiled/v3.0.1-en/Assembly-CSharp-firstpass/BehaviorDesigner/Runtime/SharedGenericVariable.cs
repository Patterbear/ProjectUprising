using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000260 RID: 608
	[Serializable]
	public class SharedGenericVariable : SharedVariable
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x000256F4 File Offset: 0x000238F4
		// (set) Token: 0x06000B12 RID: 2834 RVA: 0x000256FC File Offset: 0x000238FC
		public GenericVariable Value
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

		// Token: 0x06000B13 RID: 2835 RVA: 0x00025708 File Offset: 0x00023908
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x00025710 File Offset: 0x00023910
		public override void SetValue(object value)
		{
			this.mValue = (GenericVariable)value;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00025720 File Offset: 0x00023920
		public override string ToString()
		{
			return (this.mValue != null) ? this.mValue.ToString() : "null";
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00025750 File Offset: 0x00023950
		public static implicit operator SharedGenericVariable(GenericVariable value)
		{
			return new SharedGenericVariable
			{
				mValue = value
			};
		}

		// Token: 0x0400080F RID: 2063
		[SerializeField]
		private GenericVariable mValue;
	}
}
