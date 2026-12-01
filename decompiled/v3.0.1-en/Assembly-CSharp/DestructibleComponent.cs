using System;
using UnityEngine;

// Token: 0x020002C6 RID: 710
public class DestructibleComponent : BaseComponent
{
	// Token: 0x1400002F RID: 47
	// (add) Token: 0x060017D8 RID: 6104 RVA: 0x000A70BC File Offset: 0x000A52BC
	// (remove) Token: 0x060017D9 RID: 6105 RVA: 0x000A70D8 File Offset: 0x000A52D8
	public event Action<GameObject> onDestroy = delegate(GameObject killer)
	{
	};

	// Token: 0x060017DA RID: 6106 RVA: 0x000A70F4 File Offset: 0x000A52F4
	public void Awake()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		if (this._deathPrefab != null)
		{
			ObjectManager.instance.Preload(this._deathPrefab);
		}
		if (base.GetComponent<Rigidbody>() == null)
		{
			base.gameObject.AddComponent<Rigidbody>();
		}
		base.gameObject.GetComponent<Rigidbody>().isKinematic = true;
		base.gameObject.GetComponent<Rigidbody>().useGravity = false;
		this._stats = base.GetComponent<DestructibleStatsComponent>();
		if (this._stats == null)
		{
			this._stats = base.gameObject.AddComponent<DestructibleStatsComponent>();
		}
		this._stats.onDeath += this.OnDeath;
		if (base.GetComponent<Selectable>() == null)
		{
			base.gameObject.AddComponent<Selectable>();
		}
		if (base.GetComponent<Collider>() == null)
		{
			Debug.LogError("This destructible does not have a have a collider!", base.gameObject);
			base.gameObject.SetActive(false);
			return;
		}
		this._navmeshCut = base.GetComponent<NavmeshCut>();
		if (this._navmeshCut == null)
		{
			this._navmeshCut = base.gameObject.AddComponent<NavmeshCut>();
			Bounds bounds = default(Bounds);
			GameUtils.CalculateRenderBounds(base.gameObject, ref bounds);
			this._navmeshCut.rectangleSize = new Vector2(bounds.size.x, bounds.size.z);
			this._navmeshCut.height = bounds.size.y;
		}
		this._navmeshCut.isActive = true;
		base.gameObject.layer = LayerMask.NameToLayer("Enemy");
	}

	// Token: 0x060017DB RID: 6107 RVA: 0x000A72B0 File Offset: 0x000A54B0
	private void OnDeath(GameObject gameObject, GameObject killer, bool isForcedKill)
	{
		EventManager.instance.Raise(new OnDestructEvent(killer, gameObject));
		switch (this.materialType)
		{
		case DestructibleComponent.eDestructibleMaterialType.clay:
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_PropDestroy_Clay, gameObject);
			break;
		case DestructibleComponent.eDestructibleMaterialType.stone:
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_PropDestroy_Stone, gameObject);
			break;
		case DestructibleComponent.eDestructibleMaterialType.wood:
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_PropDestroy_Wood, gameObject);
			break;
		case DestructibleComponent.eDestructibleMaterialType.poisonous_barrel_breakables:
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_PropDestroy_Poision, gameObject);
			break;
		}
		if (this._deathPrefab != null)
		{
			GameObject obj = (GameObject)ObjectManager.instance.GetNext(this._deathPrefab, base.transform.position, Quaternion.identity, string.Empty);
			UnityEngine.Object.Destroy(obj, 3f);
		}
		UnityEngine.Object.Destroy(gameObject, 0.05f);
		this.onDestroy(killer);
	}

	// Token: 0x0400132F RID: 4911
	public DestructibleComponent.eDestructibleMaterialType materialType;

	// Token: 0x04001330 RID: 4912
	private DestructibleStatsComponent _stats;

	// Token: 0x04001331 RID: 4913
	private NavmeshCut _navmeshCut;

	// Token: 0x04001332 RID: 4914
	public GameObject _deathPrefab;

	// Token: 0x020002C7 RID: 711
	public enum eDestructibleMaterialType
	{
		// Token: 0x04001336 RID: 4918
		clay,
		// Token: 0x04001337 RID: 4919
		stone,
		// Token: 0x04001338 RID: 4920
		wood,
		// Token: 0x04001339 RID: 4921
		poisonous_barrel_breakables
	}
}
