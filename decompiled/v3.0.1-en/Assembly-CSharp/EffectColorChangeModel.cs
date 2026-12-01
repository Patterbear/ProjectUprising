using System;
using UnityEngine;

// Token: 0x02000521 RID: 1313
[EffectModel(typeof(EffectColorChange), typeof(CharacterComponent), "Color Change", "Changes the character to a specified color.", "A52A2A")]
[Serializable]
public class EffectColorChangeModel : EffectModel
{
	// Token: 0x04003436 RID: 13366
	[Parameter("Color", "")]
	public Color color = Color.white;

	// Token: 0x04003437 RID: 13367
	[Parameter("Transition Time In", "")]
	public float transitionTime = 0.125f;

	// Token: 0x04003438 RID: 13368
	[Parameter("Transition Time Out", "")]
	public float transitionTimeOut = 0.125f;
}
