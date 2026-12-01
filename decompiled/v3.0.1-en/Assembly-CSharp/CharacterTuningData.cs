using System;
using EB;
using EB.Replication;
using UnityEngine;

// Token: 0x020004A6 RID: 1190
public class CharacterTuningData : EB.Replication.ISerializable
{
	// Token: 0x1700056A RID: 1386
	// (get) Token: 0x060026BA RID: 9914 RVA: 0x000E77A8 File Offset: 0x000E59A8
	public int Seed
	{
		get
		{
			return this._seed;
		}
	}

	// Token: 0x1700056B RID: 1387
	// (get) Token: 0x060026BB RID: 9915 RVA: 0x000E77B0 File Offset: 0x000E59B0
	public float AttackRangeModifier
	{
		get
		{
			return this._attackRangeModifier;
		}
	}

	// Token: 0x1700056C RID: 1388
	// (get) Token: 0x060026BC RID: 9916 RVA: 0x000E77B8 File Offset: 0x000E59B8
	public float MovementSpeedModifier
	{
		get
		{
			return this._movementSpeedModifier;
		}
	}

	// Token: 0x1700056D RID: 1389
	// (get) Token: 0x060026BD RID: 9917 RVA: 0x000E77C0 File Offset: 0x000E59C0
	public float AttackSpeedModifier
	{
		get
		{
			return this._attackSpeedModifier;
		}
	}

	// Token: 0x060026BE RID: 9918 RVA: 0x000E77C8 File Offset: 0x000E59C8
	public void Roll(int characterID)
	{
		this._seed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
		CharacterModel model = CharacterCatalog.Instance.GetModel(characterID);
		if (model.autoAttack == null)
		{
			DebugSystem.LogError("CharacterModel " + model.name + " has a null auto-attack set");
		}
		this._attackRangeModifier = UnityEngine.Random.Range(-model.autoAttack.rangeVariationBracket, model.autoAttack.rangeVariationBracket);
		this._movementSpeedModifier = UnityEngine.Random.Range(-model.speedVariation, model.speedVariation);
		this._attackSpeedModifier = UnityEngine.Random.Range(-model.attackSpeedVariation, model.attackSpeedVariation);
	}

	// Token: 0x060026BF RID: 9919 RVA: 0x000E7874 File Offset: 0x000E5A74
	public void Serialize(EB.BitStream bs)
	{
		bs.Serialize(ref this._seed);
		bs.Serialize(ref this._attackRangeModifier);
		bs.Serialize(ref this._movementSpeedModifier);
		bs.Serialize(ref this._attackSpeedModifier);
	}

	// Token: 0x0400313B RID: 12603
	private int _seed;

	// Token: 0x0400313C RID: 12604
	private float _attackRangeModifier;

	// Token: 0x0400313D RID: 12605
	private float _movementSpeedModifier;

	// Token: 0x0400313E RID: 12606
	private float _attackSpeedModifier;
}
