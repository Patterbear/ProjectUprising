using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000267 RID: 615
	[Serializable]
	public class SharedString : SharedVariable
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00025A58 File Offset: 0x00023C58
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x00025A60 File Offset: 0x00023C60
		public string Value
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

		// Token: 0x06000B44 RID: 2884 RVA: 0x00025A80 File Offset: 0x00023C80
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00025A88 File Offset: 0x00023C88
		public override void SetValue(object value)
		{
			this.mValue = (string)value;
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00025A98 File Offset: 0x00023C98
		public override string ToString()
		{
			return (!string.IsNullOrEmpty(this.mValue)) ? this.mValue.ToString() : string.Empty;
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00025AC0 File Offset: 0x00023CC0
		public static implicit operator SharedString(string value)
		{
			return new SharedString
			{
				mValue = value
			};
		}

		// Token: 0x04000816 RID: 2070
		[SerializeField]
		private string mValue = string.Empty;
	}
}
