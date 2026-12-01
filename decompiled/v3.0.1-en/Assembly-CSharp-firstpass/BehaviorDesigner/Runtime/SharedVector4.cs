using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200026D RID: 621
	[Serializable]
	public class SharedVector4 : SharedVariable
	{
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00025D70 File Offset: 0x00023F70
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x00025D78 File Offset: 0x00023F78
		public Vector4 Value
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

		// Token: 0x06000B74 RID: 2932 RVA: 0x00025D98 File Offset: 0x00023F98
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x00025DA8 File Offset: 0x00023FA8
		public override void SetValue(object value)
		{
			this.mValue = (Vector4)value;
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x00025DB8 File Offset: 0x00023FB8
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x00025DC8 File Offset: 0x00023FC8
		public static implicit operator SharedVector4(Vector4 value)
		{
			return new SharedVector4
			{
				mValue = value
			};
		}

		// Token: 0x0400081F RID: 2079
		[SerializeField]
		private Vector4 mValue;
	}
}
