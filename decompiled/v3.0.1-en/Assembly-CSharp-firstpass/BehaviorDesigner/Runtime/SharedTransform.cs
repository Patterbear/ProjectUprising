using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000268 RID: 616
	[Serializable]
	public class SharedTransform : SharedVariable
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x00025AE4 File Offset: 0x00023CE4
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x00025AEC File Offset: 0x00023CEC
		public Transform Value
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

		// Token: 0x06000B4B RID: 2891 RVA: 0x00025B0C File Offset: 0x00023D0C
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x00025B14 File Offset: 0x00023D14
		public override void SetValue(object value)
		{
			this.mValue = (Transform)value;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00025B24 File Offset: 0x00023D24
		public override string ToString()
		{
			return (!(this.mValue == null)) ? this.mValue.name : "null";
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x00025B58 File Offset: 0x00023D58
		public static implicit operator SharedTransform(Transform value)
		{
			return new SharedTransform
			{
				mValue = value
			};
		}

		// Token: 0x04000817 RID: 2071
		[SerializeField]
		private Transform mValue;
	}
}
