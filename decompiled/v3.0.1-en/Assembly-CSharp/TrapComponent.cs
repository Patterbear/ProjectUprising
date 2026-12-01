using System;
using UnityEngine;

// Token: 0x02000368 RID: 872
public class TrapComponent : MonoBehaviour
{
	// Token: 0x17000475 RID: 1141
	// (get) Token: 0x06001F29 RID: 7977 RVA: 0x000C9980 File Offset: 0x000C7B80
	// (set) Token: 0x06001F2A RID: 7978 RVA: 0x000C99B8 File Offset: 0x000C7BB8
	public TrapEffectModel Effect
	{
		get
		{
			if (this._effect != null)
			{
				return this._effect;
			}
			return TrapEffectCatalog.Instance.GetModel(this.effectID);
		}
		set
		{
			this._effect = value;
			if (this._effect != null)
			{
				this.effectID = this._effect.GetId();
			}
			if (Application.isPlaying && this.Effect != null && this.Effect.effect != null)
			{
				this.Effect.effect.Preload();
			}
		}
	}

	// Token: 0x06001F2B RID: 7979 RVA: 0x000C9A30 File Offset: 0x000C7C30
	public void Start()
	{
		if (this.Effect != null && this.Effect.effect != null)
		{
			this.Effect.effect.Preload();
		}
	}

	// Token: 0x06001F2C RID: 7980 RVA: 0x000C9A74 File Offset: 0x000C7C74
	public void Trigger()
	{
		if (this.Effect == null || this.Effect.effect == null)
		{
			return;
		}
		if (base.gameObject.GetComponent<TrapStatsComponent>() == null)
		{
			base.gameObject.AddComponent<TrapStatsComponent>();
		}
		EffectContext effectContext = EffectContext.Create();
		effectContext.Initialize(base.gameObject, base.gameObject, null);
		this.Effect.effect.CreateAndCast(base.gameObject, base.gameObject, effectContext);
	}

	// Token: 0x040017D3 RID: 6099
	private TrapEffectModel _effect;

	// Token: 0x040017D4 RID: 6100
	public int effectID;
}
