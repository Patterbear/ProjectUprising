using System;
using UnityEngine;

// Token: 0x0200054A RID: 1354
public class GlobalEffectReceiver : MonoBehaviour, IEffectReceiverComponent
{
	// Token: 0x170005FB RID: 1531
	// (get) Token: 0x06002B2F RID: 11055 RVA: 0x000FCF98 File Offset: 0x000FB198
	public static GlobalEffectReceiver Instance
	{
		get
		{
			return GlobalEffectReceiver._instance;
		}
	}

	// Token: 0x170005FC RID: 1532
	// (get) Token: 0x06002B30 RID: 11056 RVA: 0x000FCFA0 File Offset: 0x000FB1A0
	public EffectReceiver EffectReceiver
	{
		get
		{
			return this._effectReceiver;
		}
	}

	// Token: 0x06002B31 RID: 11057 RVA: 0x000FCFA8 File Offset: 0x000FB1A8
	private void OnEnable()
	{
		this._effectReceiver = new EffectReceiver(base.gameObject);
	}

	// Token: 0x06002B32 RID: 11058 RVA: 0x000FCFBC File Offset: 0x000FB1BC
	private void Update()
	{
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Update();
		}
	}

	// Token: 0x06002B33 RID: 11059 RVA: 0x000FCFD4 File Offset: 0x000FB1D4
	private void OnDisable()
	{
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Clear();
			this._effectReceiver = null;
		}
	}

	// Token: 0x06002B34 RID: 11060 RVA: 0x000FCFF4 File Offset: 0x000FB1F4
	public EffectReceiver GetEffectReceiver()
	{
		return this._effectReceiver;
	}

	// Token: 0x06002B35 RID: 11061 RVA: 0x000FCFFC File Offset: 0x000FB1FC
	public static void BeginDungeon()
	{
		if (GlobalEffectReceiver._instance != null)
		{
			Debug.LogWarning("Global Effect Receiver did not get cleaned up from last dungeon.");
			GlobalEffectReceiver.EndDungeon();
		}
		GameObject gameObject = new GameObject("GlobalEffectReceiver");
		GlobalEffectReceiver._instance = gameObject.AddComponent<GlobalEffectReceiver>();
	}

	// Token: 0x06002B36 RID: 11062 RVA: 0x000FD040 File Offset: 0x000FB240
	public static void EndDungeon()
	{
		if (GlobalEffectReceiver._instance != null)
		{
			UnityEngine.Object.Destroy(GlobalEffectReceiver._instance.gameObject);
			GlobalEffectReceiver._instance = null;
		}
	}

	// Token: 0x040034D2 RID: 13522
	private static GlobalEffectReceiver _instance;

	// Token: 0x040034D3 RID: 13523
	private EffectReceiver _effectReceiver;

	// Token: 0x040034D4 RID: 13524
	public bool drawDebugAOEs;

	// Token: 0x040034D5 RID: 13525
	public bool drawTargetFinders;

	// Token: 0x040034D6 RID: 13526
	public bool drawDamageDirections;
}
