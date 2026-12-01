using System;
using UnityEngine;

// Token: 0x0200054C RID: 1356
public class LinkedEffectValue : IReferencedValue<float>
{
	// Token: 0x06002B38 RID: 11064 RVA: 0x000FD068 File Offset: 0x000FB268
	public LinkedEffectValue(IReferencedValueModel model)
	{
		this._model = model;
	}

	// Token: 0x06002B39 RID: 11065 RVA: 0x000FD078 File Offset: 0x000FB278
	public LinkedEffectValue(IReferencedValueModel model, Effect effect, GameObject owner) : this(model)
	{
		this._owner = new WeakReference(owner);
		this._effect = new WeakReference(effect);
	}

	// Token: 0x06002B3A RID: 11066 RVA: 0x000FD09C File Offset: 0x000FB29C
	public LinkedEffectValue(IReferencedValueModel model, Effect effect, GameObject owner, EffectContext context) : this(model, effect, owner)
	{
		this._context = context;
	}

	// Token: 0x170005FD RID: 1533
	// (get) Token: 0x06002B3B RID: 11067 RVA: 0x000FD0B0 File Offset: 0x000FB2B0
	public float Value
	{
		get
		{
			return this.GetValue();
		}
	}

	// Token: 0x06002B3C RID: 11068 RVA: 0x000FD0B8 File Offset: 0x000FB2B8
	private float GetValue()
	{
		EqCompiler compiledExpression = this._model.CompiledExpression;
		if (compiledExpression.GetVariableList() != null)
		{
			foreach (string text in compiledExpression.GetVariableList())
			{
				float num = 0f;
				if (text.StartsWith("Stat_"))
				{
					string value = text.Substring(5);
					eStatType stat = (eStatType)((int)Enum.Parse(typeof(eStatType), value));
					num = this.GetStatValue(stat);
				}
				else if (text.StartsWith("TargetStat_"))
				{
					string value2 = text.Substring(11);
					eStatType stat2 = (eStatType)((int)Enum.Parse(typeof(eStatType), value2));
					num = this.GetTargetStatValue(stat2);
				}
				else if (text.StartsWith("Resource_"))
				{
					string value3 = text.Substring(9);
					eResourceType resource = (eResourceType)((int)Enum.Parse(typeof(eResourceType), value3));
					num = this.GetResourceValue(resource);
				}
				else if (text.StartsWith("TargetResource_"))
				{
					string value4 = text.Substring(15);
					eResourceType resource2 = (eResourceType)((int)Enum.Parse(typeof(eResourceType), value4));
					num = this.GetTargetResourceValue(resource2);
				}
				else if (text == "DungeonLevel")
				{
					float num2 = (float)GameStateManager.Instance.GetDungeonLevel();
					if (num2 >= 0f)
					{
						num = num2;
					}
				}
				else if (text == "DungeonScalar" || text == "DungeonScalarMetapower")
				{
					float metapowerScale = GameStateManager.Instance.GetDungeonScalars().metapowerScale;
					if (metapowerScale >= 0f)
					{
						num = metapowerScale;
					}
				}
				else if (text == "DungeonScalarDamage")
				{
					float damageScale = GameStateManager.Instance.GetDungeonScalars().damageScale;
					if (damageScale >= 0f)
					{
						num = damageScale;
					}
				}
				else if (text == "DungeonScalarHealth")
				{
					float healthScale = GameStateManager.Instance.GetDungeonScalars().healthScale;
					if (healthScale >= 0f)
					{
						num = healthScale;
					}
				}
				else if (text == "CharacterLevel")
				{
					num = this.GetCharacterLevel();
				}
				else
				{
					num = ((this._context == null || this._context[text] == null) ? num : this._context[text].Value);
				}
				compiledExpression.SetVariable(text, (double)num);
			}
		}
		return (float)compiledExpression.Calculate();
	}

	// Token: 0x06002B3D RID: 11069 RVA: 0x000FD35C File Offset: 0x000FB55C
	public float GetCharacterLevel()
	{
		GameObject gameObject = this._owner.Target as GameObject;
		if (gameObject == null || !gameObject.activeInHierarchy)
		{
			return (float)this._context.Stats.Level;
		}
		StatsComponent component = gameObject.GetComponent<StatsComponent>();
		if (component == null)
		{
			Debug.LogWarning("Tried to use CharacterLevel in a formula that does not have a character with stats.");
			return (float)this._context.Stats.Level;
		}
		return (float)component.Level;
	}

	// Token: 0x06002B3E RID: 11070 RVA: 0x000FD3DC File Offset: 0x000FB5DC
	public float GetStatValue(eStatType stat)
	{
		GameObject gameObject = this._owner.Target as GameObject;
		if (gameObject == null || !gameObject.activeInHierarchy)
		{
			return this._context.GetStatValue(stat);
		}
		StatsComponent component = gameObject.GetComponent<StatsComponent>();
		if (component == null)
		{
			Debug.LogWarning("Tried to use " + stat + " in a formula that does not have a character with stats.");
			return this._context.GetStatValue(stat);
		}
		return component.GetStat(stat).Value;
	}

	// Token: 0x06002B3F RID: 11071 RVA: 0x000FD464 File Offset: 0x000FB664
	public float GetTargetStatValue(eStatType stat)
	{
		GameObject gameObject = null;
		Effect effect = this._effect.Target as Effect;
		if (effect != null)
		{
			gameObject = effect.GetReceiverComponent().gameObject;
		}
		if (gameObject == null)
		{
			return 0f;
		}
		StatsComponent component = gameObject.GetComponent<StatsComponent>();
		if (null != component)
		{
			return component.GetStat(stat).Value;
		}
		return 0f;
	}

	// Token: 0x06002B40 RID: 11072 RVA: 0x000FD4D0 File Offset: 0x000FB6D0
	public float GetResourceValue(eResourceType resource)
	{
		GameObject gameObject = this._owner.Target as GameObject;
		if (gameObject == null)
		{
			return 0f;
		}
		return gameObject.GetComponent<StatsComponent>().GetResource(resource).Value;
	}

	// Token: 0x06002B41 RID: 11073 RVA: 0x000FD514 File Offset: 0x000FB714
	public float GetTargetResourceValue(eResourceType resource)
	{
		GameObject gameObject = null;
		Effect effect = this._effect.Target as Effect;
		if (effect != null)
		{
			Component receiverComponent = effect.GetReceiverComponent();
			if (receiverComponent == null)
			{
				return 0f;
			}
			gameObject = receiverComponent.gameObject;
		}
		if (gameObject == null)
		{
			return 0f;
		}
		StatsComponent component = gameObject.GetComponent<StatsComponent>();
		if (component == null)
		{
			return 0f;
		}
		CappedResource resource2 = component.GetResource(resource);
		if (resource2 == null)
		{
			DebugSystem.LogError("GetTargetResourceValue capped Resource is null for " + resource);
			return 0f;
		}
		return resource2.Value;
	}

	// Token: 0x040034D7 RID: 13527
	private IReferencedValueModel _model;

	// Token: 0x040034D8 RID: 13528
	private WeakReference _owner;

	// Token: 0x040034D9 RID: 13529
	private WeakReference _effect;

	// Token: 0x040034DA RID: 13530
	private EffectContext _context;
}
