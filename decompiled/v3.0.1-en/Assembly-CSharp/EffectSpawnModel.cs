using System;
using System.Collections.Generic;

// Token: 0x02000544 RID: 1348
[EffectModel(typeof(EffectSpawn), typeof(CharacterComponent), "Effect Spawn", "Spawn new character(s).", "4EF5D1")]
[Serializable]
public class EffectSpawnModel : EffectModel
{
	// Token: 0x06002B21 RID: 11041 RVA: 0x000FCE2C File Offset: 0x000FB02C
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"inheritDuration",
			"duration",
			"endEvents"
		};
	}

	// Token: 0x06002B22 RID: 11042 RVA: 0x000FCE4C File Offset: 0x000FB04C
	public override void SetRequiredParameterValues()
	{
		this.duration = 0f;
	}

	// Token: 0x06002B23 RID: 11043 RVA: 0x000FCE5C File Offset: 0x000FB05C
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

	// Token: 0x040034C7 RID: 13511
	[Parameter("Characters", "")]
	public List<CharacterModel> characterModels = new List<CharacterModel>();

	// Token: 0x040034C8 RID: 13512
	[Parameter("Count", "")]
	public int count;

	// Token: 0x040034C9 RID: 13513
	[Parameter("Radius", "")]
	public float radius;

	// Token: 0x040034CA RID: 13514
	[Parameter("Animation Index", "")]
	public eSpawnAnimation animationIndex = eSpawnAnimation.None;

	// Token: 0x040034CB RID: 13515
	[Parameter("Spawn From Closets", "")]
	public bool spawnFromClosets;
}
