using System;
using UnityEngine;

// Token: 0x0200051B RID: 1307
[EffectModel(typeof(EffectBeam), typeof(IEffectReceiverComponent), "VFX Beam", "Instantiate a prefab and scale it to form a beam between start and end points.", "F5DC4E")]
[Serializable]
public class EffectBeamModel : EffectModel
{
	// Token: 0x170005F3 RID: 1523
	// (get) Token: 0x06002AD4 RID: 10964 RVA: 0x000FC754 File Offset: 0x000FA954
	[Parameter("Beam Prefab", "")]
	public GameObject BeamPrefab
	{
		get
		{
			if (this._beamPrefabRef == null)
			{
				return null;
			}
			return this._beamPrefabRef.Value as GameObject;
		}
	}

	// Token: 0x170005F4 RID: 1524
	// (get) Token: 0x06002AD5 RID: 10965 RVA: 0x000FC774 File Offset: 0x000FA974
	[Parameter("Start Prefab", "")]
	public GameObject StartPrefab
	{
		get
		{
			if (this._startPrefabRef == null)
			{
				return null;
			}
			return this._startPrefabRef.Value as GameObject;
		}
	}

	// Token: 0x06002AD6 RID: 10966 RVA: 0x000FC794 File Offset: 0x000FA994
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"isPassive"
		};
	}

	// Token: 0x06002AD7 RID: 10967 RVA: 0x000FC7A4 File Offset: 0x000FA9A4
	public override void Preload()
	{
		if (this.BeamPrefab != null)
		{
			ObjectManager.instance.Preload(this.BeamPrefab);
		}
		if (this.StartPrefab != null)
		{
			ObjectManager.instance.Preload(this.StartPrefab);
		}
		base.Preload();
	}

	// Token: 0x04003419 RID: 13337
	[SerializeField]
	public ResourcesReference _beamPrefabRef;

	// Token: 0x0400341A RID: 13338
	[SerializeField]
	public ResourcesReference _startPrefabRef;

	// Token: 0x0400341B RID: 13339
	[Parameter("Particle Name (Optional)", "")]
	public string particleName;

	// Token: 0x0400341C RID: 13340
	[Parameter("Start Location", "")]
	public EffectBeamModel.eLocation startLocation;

	// Token: 0x0400341D RID: 13341
	[Parameter("Start Bone (Optional)", "")]
	public string startBoneName;

	// Token: 0x0400341E RID: 13342
	[Parameter("Start Attachment", "")]
	public EffectBeamModel.eAttachment startAttachment;

	// Token: 0x0400341F RID: 13343
	[Parameter("Start Offset Type", "")]
	public EffectBeamModel.eOffsetType startOffsetType;

	// Token: 0x04003420 RID: 13344
	[Parameter("Start Offset", "")]
	public Vector3 startOffset;

	// Token: 0x04003421 RID: 13345
	[Parameter("End Location", "")]
	public EffectBeamModel.eLocation endLocation;

	// Token: 0x04003422 RID: 13346
	[Parameter("End Bone (Optional)", "")]
	public string endBoneName;

	// Token: 0x04003423 RID: 13347
	[Parameter("End Attachment", "")]
	public EffectBeamModel.eAttachment endAttachment;

	// Token: 0x04003424 RID: 13348
	[Parameter("End Offset Type", "")]
	public EffectBeamModel.eOffsetType endOffsetType;

	// Token: 0x04003425 RID: 13349
	[Parameter("End Offset", "")]
	public Vector3 endOffset;

	// Token: 0x04003426 RID: 13350
	[Parameter("Min Length", "")]
	public float minLength;

	// Token: 0x04003427 RID: 13351
	[AutoEditIgnore]
	[Parameter("Modifier (Applied to prefab)", "")]
	public EffectModel effectModifier;

	// Token: 0x0200051C RID: 1308
	public enum eLocation
	{
		// Token: 0x04003429 RID: 13353
		Feet,
		// Token: 0x0400342A RID: 13354
		Center,
		// Token: 0x0400342B RID: 13355
		Bone
	}

	// Token: 0x0200051D RID: 1309
	public enum eAttachment
	{
		// Token: 0x0400342D RID: 13357
		NotAttached,
		// Token: 0x0400342E RID: 13358
		Attached
	}

	// Token: 0x0200051E RID: 1310
	public enum eOffsetType
	{
		// Token: 0x04003430 RID: 13360
		Absolute,
		// Token: 0x04003431 RID: 13361
		Relative
	}
}
