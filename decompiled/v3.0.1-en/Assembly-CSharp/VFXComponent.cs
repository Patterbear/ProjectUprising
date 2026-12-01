using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x0200036E RID: 878
public class VFXComponent : MonoBehaviour, IEffectReceiverComponent
{
	// Token: 0x1700047D RID: 1149
	// (get) Token: 0x06001F4D RID: 8013 RVA: 0x000CA0EC File Offset: 0x000C82EC
	public EffectReceiver EffectReceiver
	{
		get
		{
			return this._effectReceiver;
		}
	}

	// Token: 0x06001F4E RID: 8014 RVA: 0x000CA0F4 File Offset: 0x000C82F4
	private void OnEnable()
	{
		this._effectReceiver = new EffectReceiver(base.gameObject);
	}

	// Token: 0x06001F4F RID: 8015 RVA: 0x000CA108 File Offset: 0x000C8308
	private void Update()
	{
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Update();
		}
	}

	// Token: 0x06001F50 RID: 8016 RVA: 0x000CA120 File Offset: 0x000C8320
	private void OnDisable()
	{
		Coroutines.Run(this.ClearReceiverDelayed());
	}

	// Token: 0x06001F51 RID: 8017 RVA: 0x000CA130 File Offset: 0x000C8330
	private IEnumerator ClearReceiverDelayed()
	{
		yield return null;
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Clear();
			this._effectReceiver = null;
		}
		yield break;
	}

	// Token: 0x06001F52 RID: 8018 RVA: 0x000CA14C File Offset: 0x000C834C
	public EffectReceiver GetEffectReceiver()
	{
		return this._effectReceiver;
	}

	// Token: 0x040017ED RID: 6125
	private EffectReceiver _effectReceiver;
}
