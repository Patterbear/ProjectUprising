using System;
using UnityEngine;

// Token: 0x020004EF RID: 1263
public class EffectCameraShake : Effect
{
	// Token: 0x060029B1 RID: 10673 RVA: 0x000F5818 File Offset: 0x000F3A18
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectCameraShakeModel effectCameraShakeModel = model as EffectCameraShakeModel;
		this._intensity = effectCameraShakeModel.intensity;
		this._localOnly = effectCameraShakeModel.localOnly;
	}

	// Token: 0x060029B2 RID: 10674 RVA: 0x000F5850 File Offset: 0x000F3A50
	protected override void Reset()
	{
		base.Reset();
		this._intensity = default(Vector3);
		this._localOnly = false;
		this._playerCamera = null;
	}

	// Token: 0x060029B3 RID: 10675 RVA: 0x000F5880 File Offset: 0x000F3A80
	public override void Start()
	{
		if (this._localOnly && base.Owner != PlayerManager.LocalPlayerGameObject())
		{
			return;
		}
		Camera main = Camera.main;
		if (main != null)
		{
			this._playerCamera = main.gameObject.GetComponent<PlayerCameraComponent>();
			if (this._playerCamera != null)
			{
				this._playerCamera.StartShake(this._intensity, base.Model.duration);
			}
		}
	}

	// Token: 0x060029B4 RID: 10676 RVA: 0x000F5900 File Offset: 0x000F3B00
	protected override void Stop()
	{
		if (this._localOnly && base.Owner != PlayerManager.LocalPlayerGameObject())
		{
			return;
		}
		if (this._playerCamera != null)
		{
			this._playerCamera.EndShake();
		}
	}

	// Token: 0x04003343 RID: 13123
	private Vector3 _intensity;

	// Token: 0x04003344 RID: 13124
	private bool _localOnly;

	// Token: 0x04003345 RID: 13125
	private PlayerCameraComponent _playerCamera;
}
