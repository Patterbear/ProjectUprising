using System;
using UnityEngine;

// Token: 0x020004EB RID: 1259
public class EffectAudioEvent : Effect
{
	// Token: 0x06002991 RID: 10641 RVA: 0x000F4680 File Offset: 0x000F2880
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectAudioEventModel effectAudioEventModel = model as EffectAudioEventModel;
		this._startEvent = effectAudioEventModel.startEvent;
		if (effectAudioEventModel.isGendered)
		{
			PlayerController component = owner.GetComponent<PlayerController>();
			if (component != null)
			{
				eGender gender = component.Gender;
				if (gender != eGender.Male)
				{
					if (gender == eGender.Female)
					{
						this._startEvent = effectAudioEventModel.femaleEvent;
					}
				}
				else
				{
					this._startEvent = effectAudioEventModel.maleEvent;
				}
			}
		}
		this._audioPosition = effectAudioEventModel.audioPosition;
		this._audioLocator = null;
	}

	// Token: 0x06002992 RID: 10642 RVA: 0x000F4718 File Offset: 0x000F2918
	protected override void Reset()
	{
		base.Reset();
		this._startEvent = FusionAudio.eEvent.None;
		this._audioPosition = EffectAudioEventModel.ePosition.Not_3D;
		this._audioLocator = null;
	}

	// Token: 0x06002993 RID: 10643 RVA: 0x000F4738 File Offset: 0x000F2938
	public override void Start()
	{
		base.Start();
		if (this._audioPosition == EffectAudioEventModel.ePosition.Target && base.Context.Target == null)
		{
			this._audioLocator = EffectAudioEventModel.GetNewAudioLocatorAt(base.Context.TargetPosition);
		}
		this.PostEvent(this._startEvent);
	}

	// Token: 0x06002994 RID: 10644 RVA: 0x000F4790 File Offset: 0x000F2990
	protected override void Stop()
	{
		base.Stop();
		this.StopEvent(this._startEvent);
		if (this._audioLocator != null)
		{
			ObjectManager.instance.DestroyManagedObject(this._audioLocator, 0f, false);
		}
	}

	// Token: 0x06002995 RID: 10645 RVA: 0x000F47D8 File Offset: 0x000F29D8
	protected override void ApplyToTarget(GameObject target)
	{
		base.ApplyToTarget(target);
		this.PostEvent(this._startEvent);
	}

	// Token: 0x06002996 RID: 10646 RVA: 0x000F47F0 File Offset: 0x000F29F0
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		base.ApplyAtPosition(targetPosition);
		if (this._audioPosition == EffectAudioEventModel.ePosition.Target)
		{
			this._audioLocator = EffectAudioEventModel.GetNewAudioLocatorAt(targetPosition);
		}
		this.PostEvent(this._startEvent);
		if (this._audioLocator != null)
		{
			ObjectManager.instance.DestroyManagedObject(this._audioLocator, 0f, false);
		}
	}

	// Token: 0x06002997 RID: 10647 RVA: 0x000F4850 File Offset: 0x000F2A50
	private void PostEvent(FusionAudio.eEvent evt)
	{
		EffectAudioEventModel effectAudioEventModel = base.Model as EffectAudioEventModel;
		if (base.Context.Muted)
		{
			return;
		}
		if (effectAudioEventModel.isClassSpecific && base.Context.Source != null)
		{
			PlayerController component = base.Context.Source.GetComponent<PlayerController>();
			if (component != null && (component.ClassId & effectAudioEventModel.charClass) == (eClass)0)
			{
				return;
			}
		}
		GameObject target = this.GetTarget();
		if (target == null)
		{
			FusionAudio.PostEvent(evt, true);
		}
		else
		{
			FusionAudio.PostEvent(evt, target);
		}
	}

	// Token: 0x06002998 RID: 10648 RVA: 0x000F48F4 File Offset: 0x000F2AF4
	private void StopEvent(FusionAudio.eEvent evt)
	{
		GameObject target = this.GetTarget();
		if (target == null)
		{
			FusionAudio.PostEvent(evt, false);
		}
		else
		{
			FusionAudio.PostEvent(evt, target, false);
		}
	}

	// Token: 0x06002999 RID: 10649 RVA: 0x000F492C File Offset: 0x000F2B2C
	private GameObject GetTarget()
	{
		EffectAudioEventModel.ePosition audioPosition = this._audioPosition;
		if (audioPosition == EffectAudioEventModel.ePosition.Source)
		{
			return base.Context.Source;
		}
		if (audioPosition != EffectAudioEventModel.ePosition.Target)
		{
			return null;
		}
		if (base.Context.Target != null)
		{
			return base.Context.Target;
		}
		return this._audioLocator;
	}

	// Token: 0x04003328 RID: 13096
	private FusionAudio.eEvent _startEvent;

	// Token: 0x04003329 RID: 13097
	private EffectAudioEventModel.ePosition _audioPosition;

	// Token: 0x0400332A RID: 13098
	private GameObject _audioLocator;
}
