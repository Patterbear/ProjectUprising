using System;
using UnityEngine;

// Token: 0x02000302 RID: 770
public class HealthRegenerationStation : AnimatedInteractableComponent
{
	// Token: 0x06001989 RID: 6537 RVA: 0x000B0950 File Offset: 0x000AEB50
	public override void Awake()
	{
		base.Awake();
		EffectModel healthRegen = GlobalBuffData.Instance.healthRegen;
		if (healthRegen != null)
		{
			healthRegen.Preload();
		}
		this.disableInteraction = false;
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x000B0988 File Offset: 0x000AEB88
	public override void Start()
	{
		base.Start();
		if (Application.isPlaying)
		{
			if (GlobalPrefabData.Instance.bactaTankGlass != null)
			{
				this._animationContainer = GlobalPrefabData.Instance.bactaTankGlass.GetNextPooledInstance<GameObject>();
				if (null != this._animationContainer)
				{
					this._animationContainer.transform.position = base.gameObject.transform.position;
					this._animationContainer.transform.rotation = base.gameObject.transform.rotation;
					this._animationContainer.transform.parent = base.transform;
					this._animators = this._animationContainer.GetComponentsInChildren<Animator>();
				}
			}
			Transform transform = base.gameObject.transform.FindChild("GameObjectForTrap");
			if (null == transform)
			{
				transform = new GameObject("GameObjectForTrap")
				{
					transform = 
					{
						position = base.gameObject.transform.position,
						rotation = base.gameObject.transform.rotation
					},
					layer = base.gameObject.layer
				}.transform;
				transform.parent = base.transform;
			}
			this._trapComp = transform.gameObject.AddComponent<TrapComponent>();
			TrapStatsComponent trapStatsComponent = transform.gameObject.AddComponent<TrapStatsComponent>();
			trapStatsComponent.Team = eTeamId.Enemy;
			this._trapComp.Effect = TrapEffectCatalog.Instance.GetModel("SW/HealingStation/BurninKonn");
		}
	}

	// Token: 0x0600198B RID: 6539 RVA: 0x000B0B08 File Offset: 0x000AED08
	public override void Interact(GameObject player)
	{
		if (base.CanInteractNow())
		{
			base.Interact(player);
			this.disableInteraction = true;
		}
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x000B0B24 File Offset: 0x000AED24
	public override void FinishInteract()
	{
		if (this._isInteracting)
		{
			if (this._animators != null && this._animators.Length > 0)
			{
				foreach (Animator animator in this._animators)
				{
					int stateNameHash = Animator.StringToHash("Base Layer." + FUSION_SetPropAnimationState.ePropAnimationState.Open.ToString());
					animator.Play(stateNameHash);
				}
			}
			if (null != this._trapComp)
			{
				this._trapComp.Trigger();
				EffectModel healthRegen = GlobalBuffData.Instance.healthRegen;
				if (healthRegen != null)
				{
					EffectContext effectContext = EffectContext.Create();
					effectContext.Initialize(this._trapComp.gameObject, this._currentPlayer, null);
					healthRegen.CreateAndCast(this._trapComp.gameObject, this._currentPlayer, effectContext);
				}
			}
			base.FinishInteract();
		}
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x000B0C0C File Offset: 0x000AEE0C
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (null != this._animationContainer)
		{
			ObjectManager.SafeDestroyManagedObject(this._animationContainer, 0f, false);
			this._animationContainer = null;
		}
	}

	// Token: 0x04001486 RID: 5254
	private TrapComponent _trapComp;

	// Token: 0x04001487 RID: 5255
	private Animator[] _animators;

	// Token: 0x04001488 RID: 5256
	private GameObject _animationContainer;
}
