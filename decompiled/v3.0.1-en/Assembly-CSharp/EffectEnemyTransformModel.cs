using System;
using System.Collections.Generic;

// Token: 0x02000528 RID: 1320
[EffectModel(typeof(EffectEnemyTransform), typeof(CharacterComponent), "Enemy Transform", "Transform an EnemyCharacter into another character(s). See the class definition to configure the final character class and count", "4EF5D1")]
[Serializable]
public class EffectEnemyTransformModel : EffectModel
{
	// Token: 0x06002AEC RID: 10988 RVA: 0x000FC9A8 File Offset: 0x000FABA8
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"inheritDuration",
			"duration",
			"endEvents"
		};
	}

	// Token: 0x06002AED RID: 10989 RVA: 0x000FC9C8 File Offset: 0x000FABC8
	public override void SetRequiredParameterValues()
	{
		this.duration = -1f;
	}

	// Token: 0x06002AEE RID: 10990 RVA: 0x000FC9D8 File Offset: 0x000FABD8
	public override void Preload()
	{
		if (this.characterModels != null)
		{
			foreach (CharacterModel characterModel in this.characterModels)
			{
				characterModel.Preload();
			}
		}
		base.Preload();
	}

	// Token: 0x0400344A RID: 13386
	[Parameter("Characters", "")]
	public List<CharacterModel> characterModels = new List<CharacterModel>();

	// Token: 0x0400344B RID: 13387
	[Parameter("Count", "")]
	public int count;

	// Token: 0x0400344C RID: 13388
	[Parameter("Radius", "")]
	public float radius;

	// Token: 0x0400344D RID: 13389
	[Parameter("Animation Index", "")]
	public eSpawnAnimation animationIndex = eSpawnAnimation.Transform;
}
