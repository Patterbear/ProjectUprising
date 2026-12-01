using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x020001C9 RID: 457
	[Serializable]
	public class SharedVector3Array : SharedVariable
	{
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x00082DA0 File Offset: 0x00080FA0
		// (set) Token: 0x06000FE2 RID: 4066 RVA: 0x00082DA8 File Offset: 0x00080FA8
		public Vector3[] Value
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

		// Token: 0x06000FE3 RID: 4067 RVA: 0x00082DC4 File Offset: 0x00080FC4
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x00082DCC File Offset: 0x00080FCC
		public override void SetValue(object value)
		{
			this.mValue = (Vector3[])value;
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x00082DDC File Offset: 0x00080FDC
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x00082DEC File Offset: 0x00080FEC
		public static implicit operator SharedVector3Array(Vector3[] value)
		{
			return new SharedVector3Array
			{
				mValue = value
			};
		}

		// Token: 0x04000C90 RID: 3216
		[SerializeField]
		private Vector3[] mValue;
	}
}
