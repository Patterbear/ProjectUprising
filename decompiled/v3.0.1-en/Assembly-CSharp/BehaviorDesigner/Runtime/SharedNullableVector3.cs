using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x020001C7 RID: 455
	[Serializable]
	public class SharedNullableVector3 : SharedVariable
	{
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x00082C90 File Offset: 0x00080E90
		// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x00082C98 File Offset: 0x00080E98
		public Vector3? Value
		{
			get
			{
				return this.mValue;
			}
			set
			{
				Vector3? vector = this.mValue;
				if (vector.GetValueOrDefault() != value.GetValueOrDefault() || (vector != null ^ value != null))
				{
					base.ValueChanged();
				}
				this.mValue = value;
			}
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x00082CE8 File Offset: 0x00080EE8
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x00082CF8 File Offset: 0x00080EF8
		public override void SetValue(object value)
		{
			this.mValue = new Vector3?((Vector3)value);
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x00082D0C File Offset: 0x00080F0C
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x00082D1C File Offset: 0x00080F1C
		public static implicit operator SharedNullableVector3(Vector3? value)
		{
			return new SharedNullableVector3
			{
				mValue = value
			};
		}

		// Token: 0x04000C8E RID: 3214
		[SerializeField]
		private Vector3? mValue;
	}
}
