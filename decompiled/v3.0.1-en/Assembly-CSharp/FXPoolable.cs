using System;
using EB.Rendering;
using UnityEngine;

// Token: 0x02000474 RID: 1140
public class FXPoolable : MonoBehaviour, IPoolable
{
	// Token: 0x0600249B RID: 9371 RVA: 0x000DDE90 File Offset: 0x000DC090
	private void Awake()
	{
		if (!this.ignoreForceLayerSet && base.GetComponent<ProjectileComponent>() == null && this.isTransparent)
		{
			if (GameEngine.Instance == null)
			{
				Debug.LogWarning("Could not find game engine.");
			}
			else
			{
				base.gameObject.layer = GameEngine.TransparentFXLayer;
				foreach (object obj in base.transform)
				{
					Transform transform = (Transform)obj;
					if (transform.gameObject.layer != LayerMask.NameToLayer("Warp") && transform.gameObject.layer != LayerMask.NameToLayer("WarpAndScene"))
					{
						transform.gameObject.layer = GameEngine.TransparentFXLayer;
					}
				}
			}
		}
		this.lodObjects = new Transform[3];
		this.lodObjects[0] = base.transform.FindChild("LOD100");
		this.lodObjects[1] = base.transform.FindChild("LOD200");
		this.lodObjects[2] = base.transform.FindChild("LOD300");
		if (GameEngine.IsAvailable)
		{
			this._initialLOD = PerformanceManager.ParticleLOD;
			this._activeLOD = this._initialLOD;
			this.UpdateQuality();
		}
	}

	// Token: 0x0600249C RID: 9372 RVA: 0x000DE010 File Offset: 0x000DC210
	private void OnEnable()
	{
		this.UpdateQuality();
		if (this._particleSystems == null)
		{
			if (this.isAmbientFX)
			{
				this._particleSystems = new ParticleSystem[0];
			}
			else
			{
				this._particleSystems = base.gameObject.GetComponentsInChildren<ParticleSystem>();
				int num = this._particleSystems.Length;
				for (int i = 0; i < num; i++)
				{
					this._particleSystems[i].playOnAwake = false;
				}
			}
		}
		if (!this.isProjectile)
		{
			if (this._animations == null)
			{
				this._animations = base.gameObject.GetComponentsInChildren<Animation>();
			}
			if (this._projectors == null)
			{
				this._projectors = base.gameObject.GetComponentsInChildren<Projector>();
			}
			if (this._trailRenderers == null)
			{
				this._trailRenderers = base.gameObject.GetComponentsInChildren<GenericTrailRendererInstance>();
			}
		}
	}

	// Token: 0x0600249D RID: 9373 RVA: 0x000DE0E4 File Offset: 0x000DC2E4
	public void OnPoolActivate()
	{
		this.UpdateQuality();
		FXPoolable.PrewarmAndDistanceWorkaround(this._particleSystems);
		if (!this.isProjectile)
		{
			for (int i = 0; i < this._animations.Length; i++)
			{
				this._animations[i].Play();
			}
		}
	}

	// Token: 0x0600249E RID: 9374 RVA: 0x000DE134 File Offset: 0x000DC334
	public void OnPoolDeactivate()
	{
		for (int i = 0; i < this._particleSystems.Length; i++)
		{
			if (this._particleSystems[i] != null)
			{
				this._particleSystems[i].Clear();
			}
		}
		DynamicPointLightInstance component = base.gameObject.GetComponent<DynamicPointLightInstance>();
		if (component != null)
		{
			component.Stop();
		}
		if (this._trailRenderers != null)
		{
			for (int j = 0; j < this._trailRenderers.Length; j++)
			{
				if (this._trailRenderers[j] != null)
				{
					this._trailRenderers[j].Stop();
				}
			}
		}
	}

	// Token: 0x0600249F RID: 9375 RVA: 0x000DE1DC File Offset: 0x000DC3DC
	private void OnDestroy()
	{
		if (this._projectors != null)
		{
			for (int i = 0; i < this._projectors.Length; i++)
			{
				Projector projector = this._projectors[i];
				if (projector != null && projector.material != null && projector.material.name.EndsWith("-Instance"))
				{
					UnityEngine.Object.Destroy(projector.material);
				}
			}
		}
	}

	// Token: 0x060024A0 RID: 9376 RVA: 0x000DE258 File Offset: 0x000DC458
	public static void PrewarmAndDistanceWorkaround(ParticleSystem[] particleSystems)
	{
		int num = particleSystems.Length;
		for (int i = 0; i < num; i++)
		{
			ParticleSystem particleSystem = particleSystems[i];
			if (particleSystem != null)
			{
				particleSystem.Clear();
				particleSystem.Simulate(0.005f);
				particleSystem.Play();
			}
		}
	}

	// Token: 0x060024A1 RID: 9377 RVA: 0x000DE2A4 File Offset: 0x000DC4A4
	public void ToggleAllSystems()
	{
		ParticleSystem[] particleSystems = this._particleSystems;
		for (int i = 0; i < particleSystems.Length; i++)
		{
			if (particleSystems[i] != null)
			{
				ParticleSystem.EmissionModule emission = particleSystems[i].emission;
				if (emission.enabled)
				{
					emission.enabled = false;
					emission.enabled = true;
				}
			}
		}
		if (this._trailRenderers != null)
		{
			for (int j = 0; j < this._trailRenderers.Length; j++)
			{
				if (this._trailRenderers[j] != null)
				{
					this._trailRenderers[j].Stop();
					this._trailRenderers[j].Play();
				}
			}
		}
	}

	// Token: 0x060024A2 RID: 9378 RVA: 0x000DE350 File Offset: 0x000DC550
	public void WrapUpEffect(float wrapDuration = 1f)
	{
		if (this._trailRenderers != null)
		{
			for (int i = 0; i < this._trailRenderers.Length; i++)
			{
				if (this._trailRenderers[i] != null)
				{
					this._trailRenderers[i].StartFadingAsCatchUp(wrapDuration);
				}
			}
		}
	}

	// Token: 0x060024A3 RID: 9379 RVA: 0x000DE3A4 File Offset: 0x000DC5A4
	private void UpdateQuality()
	{
		this._activeLOD = this._initialLOD;
		if (this._useLowerQuality)
		{
			this._activeLOD = Mathf.Max(100, this._activeLOD - 100);
		}
		if (this.lodObjects[0] != null)
		{
			this.lodObjects[0].gameObject.SetActive(this._activeLOD >= 100);
		}
		if (this.lodObjects[1] != null)
		{
			this.lodObjects[1].gameObject.SetActive(this._activeLOD >= 200);
		}
		if (this.lodObjects[2] != null)
		{
			this.lodObjects[2].gameObject.SetActive(this._activeLOD >= 300);
		}
	}

	// Token: 0x060024A4 RID: 9380 RVA: 0x000DE47C File Offset: 0x000DC67C
	public int GetCurrentLOD()
	{
		return this._activeLOD;
	}

	// Token: 0x060024A5 RID: 9381 RVA: 0x000DE484 File Offset: 0x000DC684
	public void ToggleLowerQuality(bool useLowQuality)
	{
		this._useLowerQuality = useLowQuality;
		this.UpdateQuality();
	}

	// Token: 0x060024A6 RID: 9382 RVA: 0x000DE494 File Offset: 0x000DC694
	public void OnOverrideEvent(VFXOverrideEvent evt)
	{
	}

	// Token: 0x0400304C RID: 12364
	private bool _useLowerQuality;

	// Token: 0x0400304D RID: 12365
	private ParticleSystem[] _particleSystems;

	// Token: 0x0400304E RID: 12366
	private Animation[] _animations;

	// Token: 0x0400304F RID: 12367
	private AudioSource[] _audioSources;

	// Token: 0x04003050 RID: 12368
	private Projector[] _projectors;

	// Token: 0x04003051 RID: 12369
	private GenericTrailRendererInstance[] _trailRenderers;

	// Token: 0x04003052 RID: 12370
	private int _initialLOD;

	// Token: 0x04003053 RID: 12371
	private int _activeLOD = 100;

	// Token: 0x04003054 RID: 12372
	public bool isTransparent = true;

	// Token: 0x04003055 RID: 12373
	public bool isProjectile;

	// Token: 0x04003056 RID: 12374
	public bool ignoreForceLayerSet;

	// Token: 0x04003057 RID: 12375
	private Transform[] lodObjects;

	// Token: 0x04003058 RID: 12376
	public bool isAmbientFX;
}
