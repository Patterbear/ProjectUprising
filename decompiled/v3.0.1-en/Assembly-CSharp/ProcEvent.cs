using System;
using UnityEngine;

// Token: 0x02000901 RID: 2305
public class ProcEvent
{
	// Token: 0x06004527 RID: 17703 RVA: 0x00167868 File Offset: 0x00165A68
	public ProcEvent(ProcEvent.eType type)
	{
		this.Type = type;
	}

	// Token: 0x140000B9 RID: 185
	// (add) Token: 0x06004528 RID: 17704 RVA: 0x00167878 File Offset: 0x00165A78
	// (remove) Token: 0x06004529 RID: 17705 RVA: 0x00167894 File Offset: 0x00165A94
	public event ProcEvent.ProcEventHandler onFire;

	// Token: 0x17000B51 RID: 2897
	// (get) Token: 0x0600452A RID: 17706 RVA: 0x001678B0 File Offset: 0x00165AB0
	public float TimeSinceLastProc
	{
		get
		{
			return Time.time - this._lastFireTimestamp;
		}
	}

	// Token: 0x17000B52 RID: 2898
	// (get) Token: 0x0600452B RID: 17707 RVA: 0x001678C0 File Offset: 0x00165AC0
	// (set) Token: 0x0600452C RID: 17708 RVA: 0x001678C8 File Offset: 0x00165AC8
	public ProcEvent.eType Type { get; set; }

	// Token: 0x0600452D RID: 17709 RVA: 0x001678D4 File Offset: 0x00165AD4
	public void Fire(ProcEvent.eType evt, GameObject source, GameObject target, float amount)
	{
		if (this.onFire != null)
		{
			this.onFire(evt, source, target, amount);
			this._lastFireTimestamp = Time.time;
		}
	}

	// Token: 0x04004A9F RID: 19103
	private float _lastFireTimestamp;

	// Token: 0x02000902 RID: 2306
	public enum eType
	{
		// Token: 0x04004AA3 RID: 19107
		AttackHit,
		// Token: 0x04004AA4 RID: 19108
		DealDamage,
		// Token: 0x04004AA5 RID: 19109
		Crit,
		// Token: 0x04004AA6 RID: 19110
		Deflect,
		// Token: 0x04004AA7 RID: 19111
		TakeDamage = 5,
		// Token: 0x04004AA8 RID: 19112
		SpendResource,
		// Token: 0x04004AA9 RID: 19113
		Combo1,
		// Token: 0x04004AAA RID: 19114
		Combo2,
		// Token: 0x04004AAB RID: 19115
		Combo3,
		// Token: 0x04004AAC RID: 19116
		Combo4 = 15,
		// Token: 0x04004AAD RID: 19117
		Combo5,
		// Token: 0x04004AAE RID: 19118
		ComboAny,
		// Token: 0x04004AAF RID: 19119
		DirectionallyShielded = 10,
		// Token: 0x04004AB0 RID: 19120
		Death,
		// Token: 0x04004AB1 RID: 19121
		AnimationEvent,
		// Token: 0x04004AB2 RID: 19122
		EnterCombat,
		// Token: 0x04004AB3 RID: 19123
		LeaveCombat,
		// Token: 0x04004AB4 RID: 19124
		TempHealth0 = 18,
		// Token: 0x04004AB5 RID: 19125
		KillingBlow,
		// Token: 0x04004AB6 RID: 19126
		ConditionApplied,
		// Token: 0x04004AB7 RID: 19127
		BuffApplied,
		// Token: 0x04004AB8 RID: 19128
		DoTApplied,
		// Token: 0x04004AB9 RID: 19129
		StartedMoving,
		// Token: 0x04004ABA RID: 19130
		StoppedMoving,
		// Token: 0x04004ABB RID: 19131
		IsMoving,
		// Token: 0x04004ABC RID: 19132
		ConditionRemoved,
		// Token: 0x04004ABD RID: 19133
		BuffRemoved,
		// Token: 0x04004ABE RID: 19134
		DoTRemoved
	}

	// Token: 0x02000BA5 RID: 2981
	// (Invoke) Token: 0x060059D0 RID: 22992
	public delegate void ProcEventHandler(ProcEvent.eType evt, GameObject source, GameObject target, float amount);
}
