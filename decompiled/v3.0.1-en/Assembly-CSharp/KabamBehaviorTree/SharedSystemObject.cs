using System;
using BehaviorDesigner.Runtime;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001C8 RID: 456
	[Serializable]
	public class SharedSystemObject : SharedVariable
	{
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000FDB RID: 4059 RVA: 0x00082D40 File Offset: 0x00080F40
		// (set) Token: 0x06000FDC RID: 4060 RVA: 0x00082D48 File Offset: 0x00080F48
		public object Value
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

		// Token: 0x06000FDD RID: 4061 RVA: 0x00082D54 File Offset: 0x00080F54
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x00082D5C File Offset: 0x00080F5C
		public override void SetValue(object value)
		{
			this.mValue = value;
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x00082D68 File Offset: 0x00080F68
		public override string ToString()
		{
			return (this.mValue != null) ? this.mValue.ToString() : "null";
		}

		// Token: 0x04000C8F RID: 3215
		[SerializeField]
		private object mValue;
	}
}
