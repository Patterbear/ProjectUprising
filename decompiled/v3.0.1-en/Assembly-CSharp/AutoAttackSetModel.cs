using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200027F RID: 639
[TestWith("AutoAttackSetTests")]
public class AutoAttackSetModel : BaseDataModel, IEnumerable
{
	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x06001493 RID: 5267 RVA: 0x000977A8 File Offset: 0x000959A8
	public string IconPath
	{
		get
		{
			if (this.iconRef != null)
			{
				return this.iconRef.fileName;
			}
			return string.Empty;
		}
	}

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x06001494 RID: 5268 RVA: 0x000977C8 File Offset: 0x000959C8
	public bool IsRanged
	{
		get
		{
			return this.isRanged;
		}
	}

	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x06001495 RID: 5269 RVA: 0x000977D0 File Offset: 0x000959D0
	public bool IsMelee
	{
		get
		{
			return !this.isRanged;
		}
	}

	// Token: 0x170002F8 RID: 760
	// (get) Token: 0x06001496 RID: 5270 RVA: 0x000977DC File Offset: 0x000959DC
	public int Count
	{
		get
		{
			return this.attacks.Count;
		}
	}

	// Token: 0x170002F9 RID: 761
	public AutoAttackModel this[int index]
	{
		get
		{
			return this.attacks[index];
		}
	}

	// Token: 0x170002FA RID: 762
	// (get) Token: 0x06001498 RID: 5272 RVA: 0x000977FC File Offset: 0x000959FC
	// (set) Token: 0x06001499 RID: 5273 RVA: 0x00097804 File Offset: 0x00095A04
	public bool IsValid { get; set; }

	// Token: 0x0600149A RID: 5274 RVA: 0x00097810 File Offset: 0x00095A10
	public override string GetName()
	{
		return this.autoAttackName;
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x00097818 File Offset: 0x00095A18
	public override void SetName(string newName)
	{
		if (this.autoAttackName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.autoAttackName = newName;
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x00097838 File Offset: 0x00095A38
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x0600149D RID: 5277 RVA: 0x00097840 File Offset: 0x00095A40
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x0600149E RID: 5278 RVA: 0x0009785C File Offset: 0x00095A5C
	public IEnumerator GetEnumerator()
	{
		return this.attacks.GetEnumerator();
	}

	// Token: 0x0600149F RID: 5279 RVA: 0x00097870 File Offset: 0x00095A70
	public override void Preload()
	{
		if (this.passiveEffects != null)
		{
			this.passiveEffects.Preload();
		}
		if (this.idleToAim != null)
		{
			this.idleToAim.Preload();
		}
		if (this.aimToIdle != null)
		{
			this.aimToIdle.Preload();
		}
		for (int i = 0; i < this.attacks.Count; i++)
		{
			this.attacks[i].Preload();
		}
	}

	// Token: 0x060014A0 RID: 5280 RVA: 0x00097900 File Offset: 0x00095B00
	public void PreloadPassivesOnly()
	{
		if (this.passiveEffects != null)
		{
			this.passiveEffects.Preload();
		}
	}

	// Token: 0x0400116A RID: 4458
	public string autoAttackName = "Auto Attack";

	// Token: 0x0400116B RID: 4459
	public bool isExpanded;

	// Token: 0x0400116C RID: 4460
	public int id;

	// Token: 0x0400116D RID: 4461
	[Localized(false)]
	public string displayName;

	// Token: 0x0400116E RID: 4462
	[Localized(false)]
	public string description;

	// Token: 0x0400116F RID: 4463
	public eElement element;

	// Token: 0x04001170 RID: 4464
	public eClass classId;

	// Token: 0x04001171 RID: 4465
	public bool isRanged;

	// Token: 0x04001172 RID: 4466
	public float range = 2.5f;

	// Token: 0x04001173 RID: 4467
	public float rangeVariationBracket;

	// Token: 0x04001174 RID: 4468
	public float coneWidthDegrees = 120f;

	// Token: 0x04001175 RID: 4469
	public GenderAnimClipPair idleToAim;

	// Token: 0x04001176 RID: 4470
	public GenderAnimClipPair aimToIdle;

	// Token: 0x04001177 RID: 4471
	public List<AutoAttackModel> attacks;

	// Token: 0x04001178 RID: 4472
	public bool useIdleToAimAnimation;

	// Token: 0x04001179 RID: 4473
	public bool useAimToIdleAnimation;

	// Token: 0x0400117A RID: 4474
	public AutoAttackSetModel.eSetType setType;

	// Token: 0x0400117B RID: 4475
	public float movementSlowFactor;

	// Token: 0x0400117C RID: 4476
	public string iconName;

	// Token: 0x0400117D RID: 4477
	public ResourcesReference iconRef;

	// Token: 0x0400117E RID: 4478
	public EffectModel passiveEffects;

	// Token: 0x02000280 RID: 640
	public enum eSetType
	{
		// Token: 0x04001181 RID: 4481
		Combo,
		// Token: 0x04001182 RID: 4482
		Random
	}
}
