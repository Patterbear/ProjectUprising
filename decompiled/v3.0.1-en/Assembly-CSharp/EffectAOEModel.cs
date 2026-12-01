using System;
using UnityEngine;

// Token: 0x02000516 RID: 1302
[EffectModel(typeof(EffectAOE), typeof(IEffectReceiverComponent), "AOE Effect", "Casts an effect in a radius. If Expansion Time is set, the radius will grow from 0 to the specified radius in the given amount of time.", "FF9F05")]
[Serializable]
public class EffectAOEModel : EffectModel
{
	// Token: 0x06002ACF RID: 10959 RVA: 0x000FC6DC File Offset: 0x000FA8DC
	public override void Preload()
	{
		base.Preload();
		ObjectManager.instance.Preload(EffectAOEModel.AOESensorName, string.Empty);
	}

	// Token: 0x040033EB RID: 13291
	[Parameter("Radius", "")]
	public LinkedEffectValueModel radiusFormula;

	// Token: 0x040033EC RID: 13292
	[Parameter("Radius Min", "")]
	public LinkedEffectValueModel radiusMinFormula;

	// Token: 0x040033ED RID: 13293
	[Parameter("Expansion Time", "")]
	public float expansionTime;

	// Token: 0x040033EE RID: 13294
	[Parameter("Radius Min Expansion Time", "")]
	public float expansionTimeRadiusMin;

	// Token: 0x040033EF RID: 13295
	[Parameter("Cone Angle", "")]
	public LinkedEffectValueModel coneAngle;

	// Token: 0x040033F0 RID: 13296
	[Parameter("Repeat Tick", "")]
	public float repeatTick;

	// Token: 0x040033F1 RID: 13297
	[Parameter("Targeting Type", "")]
	public EffectAOEModel.eTargetingType targetingType;

	// Token: 0x040033F2 RID: 13298
	[Parameter("Sorting Type", "")]
	public EffectAOEModel.eSortingType sortingType;

	// Token: 0x040033F3 RID: 13299
	[Parameter("Min Distance Between Positions", "Position Targeting")]
	public float minDistanceBetweenPositions = 1f;

	// Token: 0x040033F4 RID: 13300
	[Parameter("Min # of Positions", "Position Targeting")]
	public int minPositions = 1;

	// Token: 0x040033F5 RID: 13301
	[Parameter("Max # of Positions", "Position Targeting")]
	public int maxPositions = 5;

	// Token: 0x040033F6 RID: 13302
	[Parameter("Remember Previous Positions", "Position Targeting")]
	public bool rememberPreviousPositions;

	// Token: 0x040033F7 RID: 13303
	[Parameter("Sphere Cast Length", "Character Targeting")]
	public LinkedEffectValueModel sphereCastLength;

	// Token: 0x040033F8 RID: 13304
	[Parameter("Max Victims", "Character Targeting")]
	public int maxVictims = 100;

	// Token: 0x040033F9 RID: 13305
	[Parameter("Count Destructibles", "Character Targeting")]
	public bool shouldCountDestructibles;

	// Token: 0x040033FA RID: 13306
	[Parameter("Ignore Owner", "Character Targeting")]
	public bool ignoreOwner;

	// Token: 0x040033FB RID: 13307
	[Parameter("Ignore Target", "Character Targeting")]
	public bool ignoreTarget;

	// Token: 0x040033FC RID: 13308
	[Parameter("Target Monster Classes:", "Character Targeting")]
	public eMonsterClass targetClasses = (eMonsterClass)2147483647;

	// Token: 0x040033FD RID: 13309
	[Parameter("Ignore Destructibles", "Character Targeting")]
	public bool ignoreDestructibles;

	// Token: 0x040033FE RID: 13310
	[Parameter("No Repeated Targets", "Character Targeting")]
	public bool ignoreRepeatedTargets;

	// Token: 0x040033FF RID: 13311
	[Parameter("Cycle Targets", "Character Targeting")]
	public bool cycleTargets;

	// Token: 0x04003400 RID: 13312
	[Parameter("No CenterEffect w/Miss", "")]
	public bool ignoreCenterEffectWithTargets;

	// Token: 0x04003401 RID: 13313
	[Parameter("Center On Caster", "")]
	public bool centerOnCaster;

	// Token: 0x04003402 RID: 13314
	[Parameter("Use facing", "")]
	public bool useFacing;

	// Token: 0x04003403 RID: 13315
	[Parameter("Bone Name (Optional)", "")]
	public string boneName;

	// Token: 0x04003404 RID: 13316
	[Parameter("Relative Offset", "")]
	public Vector3 relativeOffset;

	// Token: 0x04003405 RID: 13317
	[Parameter("Effect", "")]
	[AutoEditIgnore]
	public EffectModel effect;

	// Token: 0x04003406 RID: 13318
	[AutoEditIgnore]
	[Parameter("Center Effect", "")]
	public EffectModel centerEffect;

	// Token: 0x04003407 RID: 13319
	public static string AOESensorName = "AOESensor";

	// Token: 0x02000517 RID: 1303
	public enum eTargetingType
	{
		// Token: 0x04003409 RID: 13321
		Characters,
		// Token: 0x0400340A RID: 13322
		Positions
	}

	// Token: 0x02000518 RID: 1304
	public enum eSortingType
	{
		// Token: 0x0400340C RID: 13324
		DeterministicRandom,
		// Token: 0x0400340D RID: 13325
		Distance
	}
}
