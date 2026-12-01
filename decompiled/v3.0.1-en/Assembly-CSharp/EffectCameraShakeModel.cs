using System;
using UnityEngine;

// Token: 0x02000520 RID: 1312
[EffectModel(typeof(EffectCameraShake), typeof(IEffectReceiverComponent), "Camera Shake", "Shake the camera for a certain duration.", "F5DC4E")]
[Serializable]
public class EffectCameraShakeModel : EffectModel
{
	// Token: 0x06002ADB RID: 10971 RVA: 0x000FC824 File Offset: 0x000FAA24
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"targetType"
		};
	}

	// Token: 0x04003434 RID: 13364
	[Parameter("Local Only", "")]
	public bool localOnly = true;

	// Token: 0x04003435 RID: 13365
	[Parameter("Intensity", "")]
	public Vector3 intensity = Vector3.one;
}
