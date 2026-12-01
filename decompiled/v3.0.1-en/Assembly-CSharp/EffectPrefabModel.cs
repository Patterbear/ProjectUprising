using System;
using EB.Replication;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000532 RID: 1330
[EffectModel(typeof(EffectPrefab), typeof(IEffectReceiverComponent), "Effect Prefab", "Instantiate a prefab for VFX or other effects.", "F5DC4E")]
[Serializable]
public class EffectPrefabModel : EffectModel
{
	// Token: 0x170005F8 RID: 1528
	// (get) Token: 0x06002B03 RID: 11011 RVA: 0x000FCBAC File Offset: 0x000FADAC
	[Parameter("Prefab", "")]
	public GameObject Prefab
	{
		get
		{
			if (this._prefabRef == null)
			{
				return null;
			}
			return this._prefabRef.Value as GameObject;
		}
	}

	// Token: 0x06002B04 RID: 11012 RVA: 0x000FCBCC File Offset: 0x000FADCC
	public override void Preload()
	{
		if (this.Prefab != null)
		{
			if (this.replicated)
			{
				Manager.RegisterPrefab(this.Prefab);
			}
			else
			{
				ObjectManager.instance.Preload(this.Prefab);
			}
		}
		base.Preload();
	}

	// Token: 0x04003458 RID: 13400
	[SerializeField]
	public ResourcesReference _prefabRef;

	// Token: 0x04003459 RID: 13401
	[Parameter("Network Replicated", "")]
	public bool replicated;

	// Token: 0x0400345A RID: 13402
	[Parameter("Caster Only", "")]
	public bool casterOnly;

	// Token: 0x0400345B RID: 13403
	[Parameter("Effect Location", "")]
	public EffectPrefabModel.eLocation location;

	// Token: 0x0400345C RID: 13404
	[Parameter("Effect Attachment", "")]
	public EffectPrefabModel.eAttachment attachment;

	// Token: 0x0400345D RID: 13405
	[Parameter("Offset Type", "")]
	public EffectPrefabModel.eOffsetType offsetType;

	// Token: 0x0400345E RID: 13406
	[Parameter("Offset", "")]
	public Vector3 offset;

	// Token: 0x0400345F RID: 13407
	[Parameter("Effect Orientation", "")]
	public EffectPrefabModel.eOrientation orientation;

	// Token: 0x04003460 RID: 13408
	[Parameter("Invert Orientation", "")]
	public bool invertOrientation;

	// Token: 0x04003461 RID: 13409
	[Parameter("Force Fixed Orientation", "")]
	public bool forceFixedOrientation;

	// Token: 0x04003462 RID: 13410
	[Parameter("Update Every Frame", "")]
	public bool updateEveryFrame;

	// Token: 0x04003463 RID: 13411
	[Parameter("Clear Transform After Attaching", "")]
	public bool clearTransformAfterAttach;

	// Token: 0x04003464 RID: 13412
	[Parameter("Bone Name (Optional)", "")]
	public string boneName;

	// Token: 0x04003465 RID: 13413
	[Parameter("Bone Required", "")]
	public bool boneRequired;

	// Token: 0x04003466 RID: 13414
	[AutoEditIgnore]
	[Parameter("Modifier (Applied to prefab)", "")]
	public EffectModel effectModifier;

	// Token: 0x04003467 RID: 13415
	[Parameter("Emission Grace Period", "")]
	[FormerlySerializedAs("emissionGracePeriod")]
	public float emissionGracePeriodFloat;

	// Token: 0x02000533 RID: 1331
	public enum eLocation
	{
		// Token: 0x04003469 RID: 13417
		SourceFeet,
		// Token: 0x0400346A RID: 13418
		SourceCenter,
		// Token: 0x0400346B RID: 13419
		TargetFeet,
		// Token: 0x0400346C RID: 13420
		TargetCenter,
		// Token: 0x0400346D RID: 13421
		SourceBone,
		// Token: 0x0400346E RID: 13422
		TargetBone,
		// Token: 0x0400346F RID: 13423
		SourceHead,
		// Token: 0x04003470 RID: 13424
		TargetHead
	}

	// Token: 0x02000534 RID: 1332
	public enum eAttachment
	{
		// Token: 0x04003472 RID: 13426
		None,
		// Token: 0x04003473 RID: 13427
		Source,
		// Token: 0x04003474 RID: 13428
		Target
	}

	// Token: 0x02000535 RID: 1333
	public enum eOffsetType
	{
		// Token: 0x04003476 RID: 13430
		Absolute,
		// Token: 0x04003477 RID: 13431
		Relative
	}

	// Token: 0x02000536 RID: 1334
	public enum eOrientation
	{
		// Token: 0x04003479 RID: 13433
		Default,
		// Token: 0x0400347A RID: 13434
		Casting,
		// Token: 0x0400347B RID: 13435
		Source,
		// Token: 0x0400347C RID: 13436
		Target,
		// Token: 0x0400347D RID: 13437
		BeamCasting,
		// Token: 0x0400347E RID: 13438
		AimDirection
	}
}
