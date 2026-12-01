using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200047C RID: 1148
public class ParticleEmitterPoolLogic : MonoBehaviour, IPoolable
{
	// Token: 0x060024CE RID: 9422 RVA: 0x000DF25C File Offset: 0x000DD45C
	private void Awake()
	{
		this._autodestuctAnimators = new List<ParticleAnimator>();
		ParticleAnimator[] componentsInChildren = base.gameObject.GetComponentsInChildren<ParticleAnimator>();
		foreach (ParticleAnimator particleAnimator in componentsInChildren)
		{
			if (particleAnimator.autodestruct)
			{
				particleAnimator.autodestruct = false;
			}
			this._autodestuctAnimators.Add(particleAnimator);
		}
	}

	// Token: 0x060024CF RID: 9423 RVA: 0x000DF2B8 File Offset: 0x000DD4B8
	public void OnPoolActivate()
	{
		Debug.Log("EmitterPoolLogic::OnPoolActivate");
		if (this._particleEmitters != null)
		{
			foreach (ParticleEmitter particleEmitter in this._particleEmitters)
			{
				particleEmitter.emit = true;
			}
		}
		else
		{
			this._particleEmitters = base.gameObject.GetComponentsInChildren<ParticleEmitter>();
		}
	}

	// Token: 0x060024D0 RID: 9424 RVA: 0x000DF318 File Offset: 0x000DD518
	public void OnPoolDeactivate()
	{
		Debug.Log("EmitterPoolLogic::OnPoolDeactivate");
	}

	// Token: 0x0400306C RID: 12396
	private ParticleEmitter[] _particleEmitters;

	// Token: 0x0400306D RID: 12397
	private List<ParticleAnimator> _autodestuctAnimators;
}
