using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200025B RID: 603
	[Serializable]
	public class SharedColor : SharedVariable
	{
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x000254D0 File Offset: 0x000236D0
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x000254D8 File Offset: 0x000236D8
		public Color Value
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

		// Token: 0x06000AF6 RID: 2806 RVA: 0x000254F8 File Offset: 0x000236F8
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00025508 File Offset: 0x00023708
		public override void SetValue(object value)
		{
			this.mValue = (Color)value;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00025518 File Offset: 0x00023718
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00025528 File Offset: 0x00023728
		public static implicit operator SharedColor(Color value)
		{
			return new SharedColor
			{
				mValue = value
			};
		}

		// Token: 0x04000809 RID: 2057
		[SerializeField]
		private Color mValue;
	}
}
