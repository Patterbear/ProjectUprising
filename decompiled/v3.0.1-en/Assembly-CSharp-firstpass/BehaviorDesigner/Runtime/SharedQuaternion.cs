using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000265 RID: 613
	[Serializable]
	public class SharedQuaternion : SharedVariable
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x00025954 File Offset: 0x00023B54
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x0002595C File Offset: 0x00023B5C
		public Quaternion Value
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

		// Token: 0x06000B36 RID: 2870 RVA: 0x0002597C File Offset: 0x00023B7C
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0002598C File Offset: 0x00023B8C
		public override void SetValue(object value)
		{
			this.mValue = (Quaternion)value;
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0002599C File Offset: 0x00023B9C
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x000259AC File Offset: 0x00023BAC
		public static implicit operator SharedQuaternion(Quaternion value)
		{
			return new SharedQuaternion
			{
				mValue = value
			};
		}

		// Token: 0x04000814 RID: 2068
		[SerializeField]
		private Quaternion mValue;
	}
}
