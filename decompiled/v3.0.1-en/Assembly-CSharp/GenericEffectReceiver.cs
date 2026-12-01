using System;
using UnityEngine;

// Token: 0x02000301 RID: 769
public class GenericEffectReceiver : MonoBehaviour, IEffectReceiverComponent
{
	// Token: 0x1700036F RID: 879
	// (get) Token: 0x06001983 RID: 6531 RVA: 0x000B08EC File Offset: 0x000AEAEC
	public EffectReceiver EffectReceiver
	{
		get
		{
			return this._effectReceiver;
		}
	}

	// Token: 0x06001984 RID: 6532 RVA: 0x000B08F4 File Offset: 0x000AEAF4
	private void OnEnable()
	{
		this._effectReceiver = new EffectReceiver(base.gameObject);
	}

	// Token: 0x06001985 RID: 6533 RVA: 0x000B0908 File Offset: 0x000AEB08
	private void Update()
	{
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Update();
		}
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x000B0920 File Offset: 0x000AEB20
	private void OnDisable()
	{
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Clear();
			this._effectReceiver = null;
		}
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x000B0940 File Offset: 0x000AEB40
	public EffectReceiver GetEffectReceiver()
	{
		return this._effectReceiver;
	}

	// Token: 0x04001485 RID: 5253
	private EffectReceiver _effectReceiver;
}
