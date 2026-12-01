using System;

namespace UnityEngine.Networking
{
	// Token: 0x02000008 RID: 8
	internal class FloatConversion
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00003D48 File Offset: 0x00001F48
		public static float ToSingle(uint value)
		{
			UIntFloat uintFloat = default(UIntFloat);
			uintFloat.intValue = value;
			return uintFloat.floatValue;
		}
	}
}
