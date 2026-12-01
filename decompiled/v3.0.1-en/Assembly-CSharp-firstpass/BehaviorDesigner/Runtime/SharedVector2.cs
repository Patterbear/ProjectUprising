using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200026B RID: 619
	[Serializable]
	public class SharedVector2 : SharedVariable
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x00025C78 File Offset: 0x00023E78
		// (set) Token: 0x06000B65 RID: 2917 RVA: 0x00025C80 File Offset: 0x00023E80
		public Vector2 Value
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

		// Token: 0x06000B66 RID: 2918 RVA: 0x00025CA0 File Offset: 0x00023EA0
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00025CB0 File Offset: 0x00023EB0
		public override void SetValue(object value)
		{
			this.mValue = (Vector2)value;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x00025CC0 File Offset: 0x00023EC0
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00025CD0 File Offset: 0x00023ED0
		public static implicit operator SharedVector2(Vector2 value)
		{
			return new SharedVector2
			{
				mValue = value
			};
		}

		// Token: 0x0400081D RID: 2077
		[SerializeField]
		private Vector2 mValue;
	}
}
