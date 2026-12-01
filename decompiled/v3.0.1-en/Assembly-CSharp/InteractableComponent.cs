using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000306 RID: 774
public class InteractableComponent : BaseComponent
{
	// Token: 0x14000032 RID: 50
	// (add) Token: 0x060019BE RID: 6590 RVA: 0x000B11D8 File Offset: 0x000AF3D8
	// (remove) Token: 0x060019BF RID: 6591 RVA: 0x000B11F4 File Offset: 0x000AF3F4
	public event Action<GameObject> onInteract = delegate(GameObject player)
	{
	};

	// Token: 0x060019C0 RID: 6592 RVA: 0x000B1210 File Offset: 0x000AF410
	public static int GetInteractableLayer()
	{
		if (InteractableComponent._interacableLayer < 0)
		{
			InteractableComponent._interacableLayer = LayerMask.NameToLayer("Interactable");
		}
		return InteractableComponent._interacableLayer;
	}

	// Token: 0x060019C1 RID: 6593 RVA: 0x000B1234 File Offset: 0x000AF434
	public static bool IsGameObjectInteractable(GameObject obj)
	{
		return null != obj && InteractableComponent.GetInteractableLayer() == obj.layer;
	}

	// Token: 0x060019C2 RID: 6594 RVA: 0x000B1254 File Offset: 0x000AF454
	public virtual void Awake()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		this._stats = (IInteractable)base.GetComponent(typeof(IInteractable));
		if (this._stats == null)
		{
			this._stats = base.gameObject.AddComponent<InteractableStatsComponent>();
		}
		if (this._allowSelectable && base.GetComponent<Selectable>() == null)
		{
			base.gameObject.AddComponent<Selectable>();
		}
		if (base.GetComponent<Collider>() == null)
		{
			DebugSystem.Log("Interactable " + base.gameObject.name + " does not have a collider!", LogType.Error);
			base.gameObject.SetActive(false);
			return;
		}
		base.gameObject.layer = LayerMask.NameToLayer("Interactable");
	}

	// Token: 0x060019C3 RID: 6595 RVA: 0x000B1324 File Offset: 0x000AF524
	public virtual void Start()
	{
		if (this.snapInteractionPointsToNavmesh)
		{
			foreach (Transform transform in this.interactionPoints)
			{
				if (transform != null && transform.transform != null)
				{
					transform.transform.position = AStarPathfindingUtils.CalculatePointOnNavMeshOptimized(transform.transform.position, 0.1f, null);
				}
				else
				{
					DebugSystem.LogError("Interactable " + base.gameObject.name + " has a null interaction point!");
				}
			}
		}
	}

	// Token: 0x060019C4 RID: 6596 RVA: 0x000B13F8 File Offset: 0x000AF5F8
	public virtual void Interact(GameObject player)
	{
		if (this.CanInteractNow())
		{
			this.FinishInteractInternal(player);
		}
	}

	// Token: 0x060019C5 RID: 6597 RVA: 0x000B140C File Offset: 0x000AF60C
	public Vector3 GetClosestInteractionPoint(Vector3 origin)
	{
		if (this != null)
		{
			return this.GetClosestInteractionPointTransform(origin).position;
		}
		DebugSystem.LogError("Error: Could not get interaction points for object.");
		return Vector3.zero;
	}

	// Token: 0x060019C6 RID: 6598 RVA: 0x000B1444 File Offset: 0x000AF644
	public Transform GetClosestInteractionPointTransform(Vector3 origin)
	{
		float num = float.MaxValue;
		Transform result = base.transform;
		foreach (Transform transform in this.interactionPoints)
		{
			if (transform == null)
			{
				DebugSystem.LogError("Interactable " + base.gameObject.name + " has a null interaction point!");
			}
			else
			{
				float distSqXZ = GameUtils.GetDistSqXZ(origin, transform.position);
				if (distSqXZ < num)
				{
					num = distSqXZ;
					result = transform;
				}
			}
		}
		return result;
	}

	// Token: 0x060019C7 RID: 6599 RVA: 0x000B14FC File Offset: 0x000AF6FC
	public virtual bool IsAlive()
	{
		return !this.disableInteraction;
	}

	// Token: 0x060019C8 RID: 6600 RVA: 0x000B1508 File Offset: 0x000AF708
	public void SetSelectable(bool makeSelectable)
	{
		this._allowSelectable = makeSelectable;
		Selectable component = base.GetComponent<Selectable>();
		if (this._allowSelectable)
		{
			if (component == null)
			{
				base.gameObject.AddComponent<Selectable>();
			}
		}
		else if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x060019C9 RID: 6601 RVA: 0x000B1560 File Offset: 0x000AF760
	protected bool CanInteractNow()
	{
		return !UIWindowingSystem.Instance.IsUIBlockingScreen;
	}

	// Token: 0x060019CA RID: 6602 RVA: 0x000B1570 File Offset: 0x000AF770
	protected void FinishInteractInternal(GameObject player)
	{
		if (null != this && null != player && null != base.gameObject)
		{
			string message = string.Format("InteractableComponent: Player {0}({1}) Interact with {2}({3}) ", new object[]
			{
				player.name,
				player.GetInstanceID(),
				base.gameObject.name,
				base.gameObject.GetInstanceID()
			});
			FusionAudio.LogDebugInfo(message);
			if (this.audioEventInteract != FusionAudio.eEvent.None)
			{
				FusionAudio.PostEvent(this.audioEventInteract, base.gameObject);
				message = string.Format("InteractableComponent: {0}({1}) played {2} for interact audio event", base.gameObject.name, base.gameObject.GetInstanceID(), this.audioEventInteract.ToString());
				FusionAudio.LogDebugInfo(message);
			}
			EventManager.instance.Raise(new OnInteractEvent(player, base.gameObject));
			this.onInteract(player);
		}
	}

	// Token: 0x04001493 RID: 5267
	private const string InteractableLayerName = "Interactable";

	// Token: 0x04001494 RID: 5268
	protected IInteractable _stats;

	// Token: 0x04001495 RID: 5269
	[Parameter("Interaction Range", "Interaction")]
	public float interactionRange = 3f;

	// Token: 0x04001496 RID: 5270
	[Parameter("Interaction Points", "Interaction")]
	public List<Transform> interactionPoints = new List<Transform>();

	// Token: 0x04001497 RID: 5271
	[Parameter("Deselect on Interact", "Miscellaneous")]
	public bool deselectOnInteract = true;

	// Token: 0x04001498 RID: 5272
	[Parameter("Local Only", "Miscellaneous")]
	public bool localOnly;

	// Token: 0x04001499 RID: 5273
	[Parameter("Disable Interaction", "Miscellaneous")]
	public bool disableInteraction;

	// Token: 0x0400149A RID: 5274
	[Parameter("Interact on Tap", "Miscellaneous")]
	public bool interactOnTap;

	// Token: 0x0400149B RID: 5275
	[Parameter("Snap Interaction Points to Navmesh", "Interaction")]
	public bool snapInteractionPointsToNavmesh = true;

	// Token: 0x0400149C RID: 5276
	[HideInInspector]
	public FusionAudio.eEvent audioEventInteract;

	// Token: 0x0400149D RID: 5277
	private bool _allowSelectable = true;

	// Token: 0x0400149E RID: 5278
	private static int _interacableLayer = -1;
}
