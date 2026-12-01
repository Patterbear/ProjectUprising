using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200025A RID: 602
	[Serializable]
	public class SharedBool : SharedVariable
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x00025458 File Offset: 0x00023658
		// (set) Token: 0x06000AEE RID: 2798 RVA: 0x00025460 File Offset: 0x00023660
		public bool Value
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

		// Token: 0x06000AEF RID: 2799 RVA: 0x0002547C File Offset: 0x0002367C
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0002548C File Offset: 0x0002368C
		public override void SetValue(object value)
		{
			this.mValue = (bool)value;
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0002549C File Offset: 0x0002369C
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x000254AC File Offset: 0x000236AC
		public static implicit operator SharedBool(bool value)
		{
			return new SharedBool
			{
				mValue = value
			};
		}

		// Token: 0x04000808 RID: 2056
		[SerializeField]
		private bool mValue;
	}
}
