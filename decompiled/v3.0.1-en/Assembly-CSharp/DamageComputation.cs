using System;
using EB;
using EB.Replication;
using UnityEngine;

// Token: 0x020008EF RID: 2287
public class DamageComputation : EB.Replication.ISerializable, IPoolable
{
	// Token: 0x17000B32 RID: 2866
	// (get) Token: 0x060044B6 RID: 17590 RVA: 0x00165B94 File Offset: 0x00163D94
	public float InitialAmount
	{
		get
		{
			return this._initialAmount;
		}
	}

	// Token: 0x17000B33 RID: 2867
	// (get) Token: 0x060044B7 RID: 17591 RVA: 0x00165B9C File Offset: 0x00163D9C
	public eDamageType DamageType
	{
		get
		{
			return this._damageType;
		}
	}

	// Token: 0x17000B34 RID: 2868
	// (get) Token: 0x060044B8 RID: 17592 RVA: 0x00165BA4 File Offset: 0x00163DA4
	public float FinalAmount
	{
		get
		{
			return this._finalAmount;
		}
	}

	// Token: 0x17000B35 RID: 2869
	// (get) Token: 0x060044B9 RID: 17593 RVA: 0x00165BAC File Offset: 0x00163DAC
	public GameObject Attacker
	{
		get
		{
			return this._attacker;
		}
	}

	// Token: 0x17000B36 RID: 2870
	// (get) Token: 0x060044BA RID: 17594 RVA: 0x00165BB4 File Offset: 0x00163DB4
	public bool DidCrit
	{
		get
		{
			return this._didCrit;
		}
	}

	// Token: 0x17000B37 RID: 2871
	// (get) Token: 0x060044BB RID: 17595 RVA: 0x00165BBC File Offset: 0x00163DBC
	public bool DidDeflect
	{
		get
		{
			return this._didDeflect;
		}
	}

	// Token: 0x17000B38 RID: 2872
	// (get) Token: 0x060044BC RID: 17596 RVA: 0x00165BC4 File Offset: 0x00163DC4
	public bool WasWeak
	{
		get
		{
			return this._wasWeak;
		}
	}

	// Token: 0x17000B39 RID: 2873
	// (get) Token: 0x060044BD RID: 17597 RVA: 0x00165BCC File Offset: 0x00163DCC
	public bool WasStrong
	{
		get
		{
			return this._wasStrong;
		}
	}

	// Token: 0x17000B3A RID: 2874
	// (get) Token: 0x060044BE RID: 17598 RVA: 0x00165BD4 File Offset: 0x00163DD4
	public bool WasDirectionallyShielded
	{
		get
		{
			return this._wasDirectionalShielded;
		}
	}

	// Token: 0x17000B3B RID: 2875
	// (get) Token: 0x060044BF RID: 17599 RVA: 0x00165BDC File Offset: 0x00163DDC
	public eEffectChainType SourceChainType
	{
		get
		{
			return this._sourceChainType;
		}
	}

	// Token: 0x060044C0 RID: 17600 RVA: 0x00165BE4 File Offset: 0x00163DE4
	public void Initialize(float initialAmount, eDamageType damageType, eEffectChainType chainType, Vector3? direction)
	{
		this._initialAmount = initialAmount;
		this._damageType = damageType;
		this._sourceChainType = chainType;
		this._direction = direction;
	}

	// Token: 0x060044C1 RID: 17601 RVA: 0x00165C04 File Offset: 0x00163E04
	public void OnPoolActivate()
	{
		this.Reset();
	}

	// Token: 0x060044C2 RID: 17602 RVA: 0x00165C0C File Offset: 0x00163E0C
	public void OnPoolDeactivate()
	{
		this.Reset();
	}

	// Token: 0x060044C3 RID: 17603 RVA: 0x00165C14 File Offset: 0x00163E14
	private void Reset()
	{
		this._damageType = eDamageType.None;
		this._initialAmount = 0f;
		this._finalAmount = 0f;
		this._attacker = null;
		this._didCrit = false;
		this._didDeflect = false;
		this._wasWeak = false;
		this._wasStrong = false;
		this._wasDirectionalShielded = false;
		this._direction = null;
		this._sourceChainType = eEffectChainType.Ability;
	}

	// Token: 0x060044C4 RID: 17604 RVA: 0x00165C80 File Offset: 0x00163E80
	public DamageComputation.eDamageFlags GetFlags()
	{
		DamageComputation.eDamageFlags eDamageFlags = (DamageComputation.eDamageFlags)0;
		if (this._didCrit)
		{
			eDamageFlags |= DamageComputation.eDamageFlags.Crit;
		}
		if (this._didDeflect)
		{
			eDamageFlags |= DamageComputation.eDamageFlags.Deflect;
		}
		if (this._wasDirectionalShielded)
		{
			eDamageFlags |= DamageComputation.eDamageFlags.DirectionalShielded;
		}
		return eDamageFlags;
	}

	// Token: 0x060044C5 RID: 17605 RVA: 0x00165CC0 File Offset: 0x00163EC0
	public void ReadFlags(DamageComputation.eDamageFlags flags)
	{
		this._didCrit = ((flags & DamageComputation.eDamageFlags.Crit) > (DamageComputation.eDamageFlags)0);
		this._didDeflect = ((flags & DamageComputation.eDamageFlags.Deflect) > (DamageComputation.eDamageFlags)0);
		this._wasDirectionalShielded = ((flags & DamageComputation.eDamageFlags.DirectionalShielded) > (DamageComputation.eDamageFlags)0);
	}

	// Token: 0x060044C6 RID: 17606 RVA: 0x00165CF4 File Offset: 0x00163EF4
	public float GetSourceStatValue(eStatType statType)
	{
		if (this._sourceStats != null)
		{
			return this._sourceStats.GetStat(statType).Value;
		}
		return this._context.GetStatValue(statType);
	}

	// Token: 0x060044C7 RID: 17607 RVA: 0x00165D30 File Offset: 0x00163F30
	public float GetSourceStatRatingValue(eStatType statType, int level)
	{
		if (this._sourceStats != null)
		{
			return this._sourceStats.GetStat(statType).GetRatingValue(level);
		}
		return this._context.Stats.GetRatingValue(statType, level);
	}

	// Token: 0x060044C8 RID: 17608 RVA: 0x00165D74 File Offset: 0x00163F74
	public float Execute(GameObject source, GameObject target, EffectContext context)
	{
		if (source == null || target == null)
		{
			return 0f;
		}
		StatsComponent component = source.GetComponent<StatsComponent>();
		StatsComponent component2 = target.GetComponent<StatsComponent>();
		this._sourceStats = component;
		this._context = context;
		int level;
		eTeamId team;
		if (component != null)
		{
			level = component.Level;
			team = component.Team;
		}
		else
		{
			level = context.Stats.Level;
			team = context.Stats.Team;
		}
		float sourceStatRatingValue = this.GetSourceStatRatingValue(eStatType.PowerRating, level);
		float num = this.GetSourceStatRatingValue(eStatType.ArmorPenetrationRating, level) + this.GetSourceStatValue(eStatType.ArmorPenetration);
		float num2 = this.GetSourceStatRatingValue(eStatType.CritRating, level) + this.GetSourceStatValue(eStatType.Crit);
		float sourceStatValue = this.GetSourceStatValue(eStatType.CritMagnitude);
		float sourceStatValue2 = this.GetSourceStatValue(eStatType.DeflectionMagnitude);
		float num3 = 1f;
		float num4 = 1f;
		float num5 = 1f;
		float num6 = 1f;
		float num7 = 1f;
		float num8 = UnityEngine.Random.Range(0.9f, 1.1f);
		float value = component2.ArmorRating.Value;
		float num9 = 1f + component2.ProtectionRating.GetRatingValue(level);
		float num10 = 1f + sourceStatRatingValue;
		float value2 = value * num9;
		float num11 = Stat.CalculateRatingValue(value2, component2.ArmorRating.RatingConstant, component2.ArmorRating.RatingMultiplier, level);
		num11 -= num;
		num11 = Mathf.Max(0f, num11);
		num11 = 1f - num11;
		float num12 = 1f - component2.DamageReduction.Value / 100f;
		num12 = Mathf.Max(0f, num12);
		float attackMultiplier = this.DamageType.GetAttackMultiplier(component2.ElementalType);
		float num13 = 1f + this.GetSourceStatRatingValue(eStatType.AbilityPowerRating, level);
		Vector3? direction = this._direction;
		if (direction != null)
		{
			StatsComponent statsComponent = component2;
			Vector3? direction2 = this._direction;
			num3 = statsComponent.GetDamageReductionFromDirection(direction2.Value);
		}
		if (attackMultiplier > 1f)
		{
			this._wasStrong = true;
		}
		if (attackMultiplier < 1f)
		{
			this._wasWeak = true;
		}
		if (num3 < 1f)
		{
			this._wasDirectionalShielded = true;
		}
		if (UnityEngine.Random.value <= num2)
		{
			num5 = 1f + sourceStatValue;
			this._didCrit = true;
		}
		if (context.ChainType == eEffectChainType.AutoAttack && context.Combat.IsMelee && UnityEngine.Random.value <= component2.DeflectionRating.GetRatingValue(level) + component2.Deflection.Value)
		{
			num4 = 1f - sourceStatValue2;
			num4 = Mathf.Max(0f, num4);
			this._didDeflect = true;
		}
		float num14;
		if (team == eTeamId.Player)
		{
			num14 = GlobalBalanceData.Instance.GetNumPlayersPlayerDamageMultiplier();
		}
		else
		{
			num14 = GlobalBalanceData.Instance.GetNumPlayersMonsterDamageMultiplier();
		}
		if (this._sourceStats != null)
		{
			num6 += this._sourceStats.ElementDamage[this.DamageType.ToElement()] + this._sourceStats.ElementDamageRating.GetRatingValueByKey(this.DamageType.ToElement(), level);
			if (context.Ability != null)
			{
				AbilityModel abilityModel = context.Ability.Model;
				if (abilityModel.baseAbility != null)
				{
					abilityModel = abilityModel.baseAbility;
				}
				num6 += this._sourceStats.AbilityDamage[abilityModel.GetId()];
			}
			MetaStat metaStat = null;
			eDamageType elementalType = component2.ElementalType;
			switch (elementalType)
			{
			case eDamageType.Explosive:
				metaStat = this._sourceStats.ElementVsFireDamage;
				break;
			default:
				if (elementalType != eDamageType.Toxic)
				{
					if (elementalType == eDamageType.Disruption)
					{
						metaStat = this._sourceStats.ElementVsArcaneDamage;
					}
				}
				else
				{
					metaStat = this._sourceStats.ElementVsNatureDamage;
				}
				break;
			case eDamageType.Chemical:
				metaStat = this._sourceStats.ElementVsIceDamage;
				break;
			}
			if (metaStat != null)
			{
				num6 += metaStat[this.DamageType.ToElement()];
			}
		}
		if (component2 != null)
		{
			num7 = num7 - component2.ElementProtection[this.DamageType.ToElement()] - component2.ElementProtectionRating.GetRatingValueByKey(this.DamageType.ToElement(), component2.Level);
			num7 = Mathf.Max(0f, num7);
		}
		float num15 = this.InitialAmount;
		if (!this.IsOfType(eDamageType.True))
		{
			num15 *= num11 * num12 * num3 * num10 * num13 * attackMultiplier * num4 * num5 * num6 * num7 * num14 * num8;
		}
		if (component != null && component.shouldLogDamage)
		{
			this.LogDamage("--------------------------------");
			if (context.Ability != null && context.ChainType == eEffectChainType.Ability)
			{
				this.LogDamage("Ability: " + context.Ability.Model.GetName());
			}
			else if (context.Combat != null && context.ChainType == eEffectChainType.AutoAttack)
			{
				this.LogDamage("Auto Attack: " + context.Combat.AttackSet.GetName());
			}
			if (this.IsOfType(eDamageType.True))
			{
				this.LogDamage("Damage Type: " + this._damageType);
				this.LogDamage("Final Damage: " + num15);
			}
			else
			{
				this.LogDamage("Crit Chance: " + num2 * 100f + "%");
				this.LogDamage("Deflection Chance: " + (component2.DeflectionRating.GetRatingValue(level) + component2.Deflection.Value) * 100f + "%");
				this.LogDamage("Base Damage: " + this.InitialAmount);
				this.LogDamage("Attack Length: " + this._context["AttackLength"]);
				this.LogDamage("Mitigation: " + num11);
				this.LogDamage("Armor Penetration (factored into mitigation): " + num);
				this.LogDamage("Directional Mitigation: " + num3);
				this.LogDamage("Dmg Reduction Mitigation: " + num12);
				this.LogDamage("Power: " + num10);
				this.LogDamage("Damage Type: " + this._damageType);
				this.LogDamage(string.Concat(new object[]
				{
					"Elemental Vulnerability: ",
					attackMultiplier,
					" (",
					this.DamageType,
					" vs. ",
					component2.ElementalType,
					")"
				}));
				this.LogDamage("Secondary Stat Damage Bonus: " + num6);
				this.LogDamage("Secondary Stat Mitigation: " + num7);
				this.LogDamage("Deflection Mitigation: " + num4);
				this.LogDamage("Crit Bonus: " + num5);
				this.LogDamage("Ability Power: " + num13);
				this.LogDamage(string.Concat(new object[]
				{
					"Num Players Multiplier (",
					PlayerManager.sPlayerControllers.Count,
					"): ",
					num14
				}));
				this.LogDamage("Random Multiplier: " + num8);
				this.LogDamage("Final Damage: " + num15);
			}
		}
		this._attacker = source;
		this._finalAmount = num15;
		this._sourceStats = null;
		this._context = null;
		return num15;
	}

	// Token: 0x060044C9 RID: 17609 RVA: 0x0016659C File Offset: 0x0016479C
	private void LogDamage(string log)
	{
		DebugSystem.Log(log, "Damage", LogType.Log);
	}

	// Token: 0x060044CA RID: 17610 RVA: 0x001665AC File Offset: 0x001647AC
	public bool IsOfType(eDamageType type)
	{
		return (type & this._damageType) == type;
	}

	// Token: 0x060044CB RID: 17611 RVA: 0x001665BC File Offset: 0x001647BC
	public void Serialize(EB.BitStream bs)
	{
		if (bs.isReading)
		{
			int flags = 0;
			ViewId viewId = default(ViewId);
			bs.Serialize(ref this._finalAmount);
			bs.Serialize(ref viewId);
			bs.Serialize(ref flags);
			this.ReadFlags((DamageComputation.eDamageFlags)flags);
			this._attacker = Manager.GetObjectFromViewId(viewId);
		}
		else
		{
			ViewId viewId2 = this._attacker.GetComponent<ReplicationView>().viewId;
			int flags2 = (int)this.GetFlags();
			bs.Serialize(ref this._finalAmount);
			bs.Serialize(ref viewId2);
			bs.Serialize(ref flags2);
		}
	}

	// Token: 0x04004A58 RID: 19032
	private eDamageType _damageType;

	// Token: 0x04004A59 RID: 19033
	private float _initialAmount;

	// Token: 0x04004A5A RID: 19034
	private float _finalAmount;

	// Token: 0x04004A5B RID: 19035
	private GameObject _attacker;

	// Token: 0x04004A5C RID: 19036
	private bool _didCrit;

	// Token: 0x04004A5D RID: 19037
	private bool _didDeflect;

	// Token: 0x04004A5E RID: 19038
	private bool _wasWeak;

	// Token: 0x04004A5F RID: 19039
	private bool _wasStrong;

	// Token: 0x04004A60 RID: 19040
	private bool _wasDirectionalShielded;

	// Token: 0x04004A61 RID: 19041
	private eEffectChainType _sourceChainType;

	// Token: 0x04004A62 RID: 19042
	private Vector3? _direction;

	// Token: 0x04004A63 RID: 19043
	private StatsComponent _sourceStats;

	// Token: 0x04004A64 RID: 19044
	private EffectContext _context;

	// Token: 0x020008F0 RID: 2288
	[Flags]
	public enum eDamageFlags
	{
		// Token: 0x04004A66 RID: 19046
		Crit = 1,
		// Token: 0x04004A67 RID: 19047
		Deflect = 4,
		// Token: 0x04004A68 RID: 19048
		DirectionalShielded = 8
	}
}
