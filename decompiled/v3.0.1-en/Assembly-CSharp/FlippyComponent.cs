using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x020002F9 RID: 761
public class FlippyComponent : InteractableComponent
{
	// Token: 0x1700036E RID: 878
	// (get) Token: 0x06001959 RID: 6489 RVA: 0x000AEFB0 File Offset: 0x000AD1B0
	private Animation FlippyAnimation
	{
		get
		{
			if (this._flippyAnimation == null)
			{
				this._flippyAnimation = base.GetComponentInChildren<Animation>();
			}
			return this._flippyAnimation;
		}
	}

	// Token: 0x0600195A RID: 6490 RVA: 0x000AEFD8 File Offset: 0x000AD1D8
	public static void ShuffleFlippyAngles()
	{
		if (FlippyComponent._distributionAngles == null)
		{
			FlippyComponent.CalculateAngles();
		}
		GameUtils.Shuffle<float>(FlippyComponent._distributionAngles);
	}

	// Token: 0x0600195B RID: 6491 RVA: 0x000AEFF4 File Offset: 0x000AD1F4
	public static Vector3 GetDistributedFlippyPosition(Transform referenceTransform, int index, Simulator rvoSimulator, FlippyComponent.FlippyDistributionArc distributionArc, float flippyDistributionDistance)
	{
		if (FlippyComponent._distributionAngles == null)
		{
			FlippyComponent.CalculateAngles();
			FlippyComponent.ShuffleFlippyAngles();
		}
		Vector3 vector = referenceTransform.position + FlippyComponent.CalculateFlippyLocalOffset(index, referenceTransform, distributionArc, flippyDistributionDistance);
		vector = AStarPathfindingUtils.CalculatePointOnNavMesh(vector, rvoSimulator, 0.5f, null, null);
		vector.y = referenceTransform.position.y;
		vector.y = GameUtils.CalculateGroundHeight(vector, RVOController.DefaultGroundCollision, 1f);
		return vector;
	}

	// Token: 0x0600195C RID: 6492 RVA: 0x000AF070 File Offset: 0x000AD270
	public static void DropSpecificItem(ItemInstance item, Transform referenceTransform, Simulator rvoSimulator, float flippyDistributionDistance)
	{
		Vector3 distributedFlippyPosition = FlippyComponent.GetDistributedFlippyPosition(referenceTransform, 0, rvoSimulator, FlippyComponent.FlippyDistributionArc.FullCircle, flippyDistributionDistance);
		GameObject gameObject = (GameObject)ObjectManager.instance.GetNext("Bundles/VFX/FX_Treasure_Flippy", distributedFlippyPosition, Quaternion.identity, string.Empty);
		gameObject.GetComponent<FlippyComponent>().SetItem(item);
	}

	// Token: 0x0600195D RID: 6493 RVA: 0x000AF0B4 File Offset: 0x000AD2B4
	public static void PickUpAllOutstandingFlippies(GameObject player)
	{
		for (int i = 0; i < FlippyComponent._waitingForAutoPickup.Count; i++)
		{
			FlippyComponent flippyComponent = FlippyComponent._waitingForAutoPickup[i];
			if (flippyComponent != null && !flippyComponent._isAddedToInventory)
			{
				DebugSystem.Log("Auto-picking up outstanding flippy: " + flippyComponent, LogType.Log);
				flippyComponent.PickUp(player);
				flippyComponent._isPickedUp = true;
			}
		}
		FlippyComponent._waitingForAutoPickup.Clear();
	}

	// Token: 0x0600195E RID: 6494 RVA: 0x000AF128 File Offset: 0x000AD328
	public static void ClearOutstandingFlippies()
	{
		FlippyComponent._waitingForAutoPickup.Clear();
	}

	// Token: 0x0600195F RID: 6495 RVA: 0x000AF134 File Offset: 0x000AD334
	public override void Awake()
	{
		base.SetSelectable(false);
		base.Awake();
	}

	// Token: 0x06001960 RID: 6496 RVA: 0x000AF144 File Offset: 0x000AD344
	private static Vector3 CalculateFlippyLocalOffset(int angleIndexRequired, Transform referanceTransform, FlippyComponent.FlippyDistributionArc distributionArc, float flippyDistributionDistance)
	{
		float angle = FlippyComponent._distributionAngles[angleIndexRequired % FlippyComponent._distributionAngles.Length];
		switch (distributionArc)
		{
		case FlippyComponent.FlippyDistributionArc.QuarterCircleForward:
			angle = FlippyComponent.ConvertFlippyAngleToDifferentRange(angle, 0.7853982f, 1.5707964f);
			break;
		case FlippyComponent.FlippyDistributionArc.QuarterCircleBackward:
			angle = FlippyComponent.ConvertFlippyAngleToDifferentRange(angle, 3.9269907f, 1.5707964f);
			break;
		case FlippyComponent.FlippyDistributionArc.HalfCircleForward:
			angle = FlippyComponent.ConvertFlippyAngleToDifferentRange(angle, 0f, 3.1415927f);
			break;
		case FlippyComponent.FlippyDistributionArc.HalfCircleBackward:
			angle = FlippyComponent.ConvertFlippyAngleToDifferentRange(angle, 3.1415927f, 3.1415927f);
			break;
		}
		Vector3 vector = FlippyComponent.CalculateFlippyOffset(angle, flippyDistributionDistance);
		switch (distributionArc)
		{
		case FlippyComponent.FlippyDistributionArc.QuarterCircleForward:
		case FlippyComponent.FlippyDistributionArc.QuarterCircleBackward:
		case FlippyComponent.FlippyDistributionArc.HalfCircleForward:
		case FlippyComponent.FlippyDistributionArc.HalfCircleBackward:
			vector = referanceTransform.rotation * vector;
			break;
		}
		return vector;
	}

	// Token: 0x06001961 RID: 6497 RVA: 0x000AF224 File Offset: 0x000AD424
	private static Vector3 CalculateFlippyOffset(float angle, float flippyDistributionDistance)
	{
		return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * flippyDistributionDistance * UnityEngine.Random.Range(0.5f, 1f);
	}

	// Token: 0x06001962 RID: 6498 RVA: 0x000AF264 File Offset: 0x000AD464
	private static float ConvertFlippyAngleToDifferentRange(float angle, float min, float range)
	{
		float num = range / FlippyComponent.FlippyAngleRange;
		return (angle * num + min) % 6.2831855f;
	}

	// Token: 0x06001963 RID: 6499 RVA: 0x000AF284 File Offset: 0x000AD484
	private static void CalculateAngles()
	{
		FlippyComponent._distributionAngles = new float[6];
		float num = 0f;
		for (int i = 0; i < FlippyComponent._distributionAngles.Length; i++)
		{
			FlippyComponent._distributionAngles[i] = num;
			num += 6.2831855f / (float)FlippyComponent._distributionAngles.Length;
		}
		FlippyComponent.MinFlippyAngle = FlippyComponent._distributionAngles[0];
		FlippyComponent.MaxFlippyAngle = FlippyComponent._distributionAngles[FlippyComponent._distributionAngles.Length - 1];
		FlippyComponent.FlippyAngleRange = FlippyComponent.MaxFlippyAngle - FlippyComponent.MinFlippyAngle;
	}

	// Token: 0x06001964 RID: 6500 RVA: 0x000AF304 File Offset: 0x000AD504
	public override void Interact(GameObject player)
	{
		this.PlayPickUpAudio();
		base.StartCoroutine(this.PickUpCoroutine(player, false));
	}

	// Token: 0x06001965 RID: 6501 RVA: 0x000AF31C File Offset: 0x000AD51C
	public void Initialize()
	{
		this._isPickedUp = false;
		this._isAddedToInventory = false;
		base.transform.localScale = new Vector3(1f, 1f, 1f);
		this._flippyObjectTransform = base.transform.FindChild("LOD100/FlippyObject");
		if (this._flippyObjectTransform != null)
		{
			this._flippyObjectTransform.localScale = new Vector3(1f, 1f, 1f);
		}
		if (this._flyingVFX == null)
		{
			this._flyingVFX = new List<Transform>();
			foreach (object obj in base.transform.FindChild("LOD100"))
			{
				Transform transform = (Transform)obj;
				if (transform.name.StartsWith("flyingVFX"))
				{
					foreach (ParticleSystem particleSystem in transform.GetComponentsInChildren<ParticleSystem>(true))
					{
						this._flyingVFX.Add(particleSystem.transform);
					}
				}
			}
		}
		foreach (Transform transform2 in this._flyingVFX)
		{
			transform2.gameObject.SetActive(false);
		}
		if (base.transform.GetComponent<ParticleSystem>() != null)
		{
			UnityEngine.Object.Destroy(base.transform.GetComponent<ParticleSystem>());
		}
	}

	// Token: 0x06001966 RID: 6502 RVA: 0x000AF4EC File Offset: 0x000AD6EC
	private void FlippyEffects(eItemRarity rarity, Color itemColor)
	{
		Transform transform = base.transform.Find("LOD100/emitSparkle");
		Transform transform2 = base.transform.Find("LOD100/emitHalo");
		Transform transform3 = base.transform.Find("LOD100/emitShadow");
		ParticleSystem particleSystem = null;
		ParticleSystem particleSystem2 = null;
		ParticleSystem particleSystem3 = null;
		if (null != transform)
		{
			particleSystem = transform.GetComponent<ParticleSystem>();
		}
		else
		{
			DebugSystem.LogError("FlippyComponent.SetItem() : sparklesTransform not found");
		}
		if (null != transform2)
		{
			particleSystem2 = transform2.GetComponent<ParticleSystem>();
		}
		else
		{
			DebugSystem.LogError("FlippyComponent.SetItem() : haloTransform not found");
		}
		if (null != transform3)
		{
			particleSystem3 = transform3.GetComponent<ParticleSystem>();
		}
		else
		{
			DebugSystem.LogError("FlippyComponent.SetItem() : shadowTransform not found");
		}
		float haloHeight = rarity.GetHaloHeight();
		if (null != particleSystem3)
		{
			particleSystem3.gameObject.SetActive(true);
		}
		if (null != particleSystem)
		{
			particleSystem.gameObject.SetActive(true);
		}
		if (null != particleSystem2)
		{
			particleSystem2.gameObject.SetActive(true);
		}
		if (null != particleSystem)
		{
			particleSystem.startColor = new Color(itemColor.r, itemColor.g, itemColor.b, particleSystem.startColor.a);
		}
		if (null != particleSystem2)
		{
			particleSystem2.startColor = new Color(itemColor.r, itemColor.g, itemColor.b, particleSystem2.startColor.a);
		}
		if (null != particleSystem3)
		{
			particleSystem3.startColor = new Color(itemColor.r, itemColor.g, itemColor.b, particleSystem3.startColor.a);
		}
		if (null != particleSystem2)
		{
			particleSystem2.GetComponent<ParticleSystemRenderer>().lengthScale = haloHeight;
		}
	}

	// Token: 0x06001967 RID: 6503 RVA: 0x000AF6C4 File Offset: 0x000AD8C4
	public void SetItem(ItemInstance item)
	{
		this.Initialize();
		this._item = item;
		this.type = FlippyComponent.eFlippyType.Item;
		if (item.isWeapon())
		{
			this.typeItemDetail = FlippyComponent.eFlippyTypeItemDetail.Weapon;
		}
		else if (item.isComponent())
		{
			this.typeItemDetail = FlippyComponent.eFlippyTypeItemDetail.Components;
		}
		else
		{
			this.typeItemDetail = FlippyComponent.eFlippyTypeItemDetail.Gear;
		}
		string empty = string.Empty;
		this._audioEvent = FusionAudio.eEvent.SFX_Loot_Chainmail;
		this._pickupAudioEvent = FusionAudio.eEvent.SFX_Loot_Collect;
		CharacterConstants.GetItemFlippyDetails(item, out empty, out this._audioEvent);
		this.SetTransform(empty);
		this.FlippyEffects(item.Rarity, item.Model.rarity.GetColor());
		this.PlayDropAudio();
		if (PlayerController.autoLootEnabled)
		{
			base.StartCoroutine(this.CheckForWalkOver(new WaitForSeconds(0.2f)));
			base.StartCoroutine(this.AutoPickUpCoroutine());
		}
	}

	// Token: 0x06001968 RID: 6504 RVA: 0x000AF79C File Offset: 0x000AD99C
	public void SetSpirit(SpiritInstance spirit)
	{
		this.Initialize();
		this._spirit = spirit;
		this.type = FlippyComponent.eFlippyType.Relic;
		this._pickupAudioEvent = FusionAudio.eEvent.SFX_Loot_Collect;
		switch (spirit.Model.rarity)
		{
		case 2:
			this.SetTransform("Other_2");
			this._audioEvent = FusionAudio.eEvent.SFX_Loot_RelicDrop2;
			goto IL_D3;
		case 3:
			this.SetTransform("Other_3");
			this._audioEvent = FusionAudio.eEvent.SFX_Loot_RelicDrop3;
			goto IL_D3;
		case 4:
			this.SetTransform("Other_4");
			this._audioEvent = FusionAudio.eEvent.SFX_Loot_RelicDrop4;
			goto IL_D3;
		case 5:
			this.SetTransform("Other_5");
			this._audioEvent = FusionAudio.eEvent.SFX_Loot_RelicDrop5;
			goto IL_D3;
		}
		this.SetTransform("Other_1");
		this._audioEvent = FusionAudio.eEvent.SFX_Loot_RelicDrop1;
		IL_D3:
		this.FlippyEffects((eItemRarity)spirit.Model.rarity, spirit.Model.RarityColor);
		this.PlayDropAudio();
		if (PlayerController.autoLootEnabled)
		{
			base.StartCoroutine(this.CheckForWalkOver(new WaitForSeconds(0.2f)));
			base.StartCoroutine(this.AutoPickUpCoroutine());
		}
	}

	// Token: 0x06001969 RID: 6505 RVA: 0x000AF8CC File Offset: 0x000ADACC
	public void SetGold(int gold)
	{
		this.Initialize();
		if (gold < 50)
		{
			this.SetTransform("Gold_01_Mesh");
		}
		else if (gold < 500)
		{
			this.SetTransform("Gold_02_Mesh");
		}
		else
		{
			this.SetTransform("Gold_03_Mesh");
		}
		this.type = FlippyComponent.eFlippyType.Gold;
		this._goldAmount = gold;
		this._audioEvent = FusionAudio.eEvent.SFX_Loot_Gold_Dropped;
		this._pickupAudioEvent = FusionAudio.eEvent.SFX_Loot_Gold_PickedUp;
		this.PlayDropAudio();
		if (PlayerController.autoLootEnabled)
		{
			base.StartCoroutine(this.CheckForWalkOver(new WaitForSeconds(0.2f)));
			base.StartCoroutine(this.AutoPickUpCoroutine());
		}
	}

	// Token: 0x0600196A RID: 6506 RVA: 0x000AF978 File Offset: 0x000ADB78
	public void SetMana(float manaProportion)
	{
		this.Initialize();
		this._manaProportion = manaProportion;
		this.type = FlippyComponent.eFlippyType.Mana;
		this._audioEvent = FusionAudio.eEvent.None;
		this._pickupAudioEvent = FusionAudio.eEvent.SFX_Orb_Mana_PickedUp;
		if (PlayerController.autoLootEnabled)
		{
			base.StartCoroutine(this.CheckForWalkOver(new WaitForSeconds(0.2f)));
		}
	}

	// Token: 0x0600196B RID: 6507 RVA: 0x000AF9CC File Offset: 0x000ADBCC
	public void SetHealth(float healthProportion)
	{
		this.Initialize();
		this._healthProportion = healthProportion;
		this.type = FlippyComponent.eFlippyType.Health;
		this._audioEvent = FusionAudio.eEvent.None;
		this._pickupAudioEvent = FusionAudio.eEvent.SFX_Orb_Health_PickedUp;
		if (PlayerController.autoLootEnabled)
		{
			base.StartCoroutine(this.CheckForWalkOver(new WaitForSeconds(0.2f)));
		}
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x000AFA20 File Offset: 0x000ADC20
	private IEnumerator CheckForWalkOver(WaitForSeconds wait)
	{
		GameObject localPlayer = PlayerManager.LocalPlayerGameObject();
		while (!this._isPickedUp)
		{
			yield return wait;
			if (localPlayer != null && (localPlayer.transform.position - base.transform.position).sqrMagnitude < 4f)
			{
				this.PlayPickUpAudio();
				base.StartCoroutine(this.PickUpCoroutine(localPlayer, false));
				yield break;
			}
		}
		yield break;
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x000AFA4C File Offset: 0x000ADC4C
	private IEnumerator AutoPickUpCoroutine()
	{
		FlippyComponent._waitingForAutoPickup.Add(this);
		yield return new WaitForSeconds(4.5f + UnityEngine.Random.Range(-0.5f, 0.5f));
		yield return base.StartCoroutine(this.PickUpCoroutine(PlayerManager.LocalPlayerGameObject(), true));
		yield break;
	}

	// Token: 0x0600196E RID: 6510 RVA: 0x000AFA68 File Offset: 0x000ADC68
	private IEnumerator PickUpCoroutine(GameObject player, bool wasAutoPickUp)
	{
		if (!this._isPickedUp)
		{
			this._isPickedUp = true;
			if (Camera.main != null)
			{
				this.FlyToBar(player);
				while (LeanTween.isTweening(base.gameObject))
				{
					yield return null;
				}
			}
			base.transform.localScale = new Vector3(0.001f, 0.001f, 0.001f);
			if (wasAutoPickUp)
			{
				this.PlayPickUpAudio();
			}
			this.PickUp(player);
		}
		yield break;
	}

	// Token: 0x0600196F RID: 6511 RVA: 0x000AFAA0 File Offset: 0x000ADCA0
	private void FlyToBar(GameObject player)
	{
		if (this._flyingVFX == null)
		{
			Debug.LogWarning("flyingVFX not properly hooked up in FlippyComponent.cs");
			return;
		}
		foreach (Transform transform in this._flyingVFX)
		{
			transform.gameObject.SetActive(true);
			ParticleSystem component = transform.GetComponent<ParticleSystem>();
			if (component != null)
			{
				component.Clear();
				component.Stop();
				component.Play();
			}
		}
		int layer = LayerMask.NameToLayer("NewUI");
		UICamera uicamera = UICamera.FindCameraForLayer(layer);
		Camera component2 = uicamera.GetComponent<Camera>();
		if (this.fly2d)
		{
			Vector3 position = Camera.main.WorldToScreenPoint(base.transform.position);
			Vector3 position2 = component2.ScreenToWorldPoint(position);
			position2.z = 0f;
			base.gameObject.transform.parent = UIHierarchyHelper.Instance.transform;
			UIPanel uipanel = base.gameObject.AddMissingComponent<UIPanel>();
			uipanel.depth = 13;
			uipanel.enabled = true;
			NGUITools.SetLayer(base.gameObject, layer);
			MeshRenderer componentInChildren = base.GetComponentInChildren<MeshRenderer>();
			if (componentInChildren != null)
			{
				UIInsertedRenderer uiinsertedRenderer = componentInChildren.gameObject.AddMissingComponent<UIInsertedRenderer>();
				uiinsertedRenderer.enabled = true;
			}
			foreach (Transform transform2 in this._flyingVFX)
			{
				ParticleSystem component3 = transform2.GetComponent<ParticleSystem>();
				if (component3 != null)
				{
					component3.gameObject.AddMissingComponent<UIInsertedRenderer>().enabled = true;
				}
			}
			base.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
			base.transform.position = position2;
			if (this._flippyObjectTransform != null)
			{
				this._flippyObjectTransform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
			}
		}
		Hashtable hashtable = new Hashtable();
		hashtable["ease"] = LeanTweenType.easeInQuad;
		Hashtable hashtable2 = new Hashtable();
		hashtable2["ease"] = LeanTweenType.easeInOutQuad;
		GameObject firstHUDElement = UIHierarchyHelper.Instance.GetFirstHUDElement(eHUDElement.LootCollected);
		Transform transform3 = null;
		if (firstHUDElement != null)
		{
			LootCollectedUI component4 = firstHUDElement.GetComponent<LootCollectedUI>();
			if (component4 != null)
			{
				transform3 = component4.gearCollected.transform;
				switch (this.type)
				{
				case FlippyComponent.eFlippyType.Item:
					if (this.typeItemDetail == FlippyComponent.eFlippyTypeItemDetail.Weapon)
					{
						transform3 = component4.weaponsCollected.transform;
					}
					else if (this.typeItemDetail == FlippyComponent.eFlippyTypeItemDetail.Components)
					{
						transform3 = component4.componentsCollected.transform;
					}
					else if (this.typeItemDetail == FlippyComponent.eFlippyTypeItemDetail.Gear)
					{
						transform3 = component4.gearCollected.transform;
					}
					goto IL_36B;
				case FlippyComponent.eFlippyType.Gold:
					transform3 = component4.goldCollected.transform;
					goto IL_36B;
				case FlippyComponent.eFlippyType.Mana:
					transform3 = UIHierarchyHelper.Instance.GetFirstHUDElement(eHUDElement.ProgressMana).transform.Find("Label_ManaAmount");
					goto IL_36B;
				case FlippyComponent.eFlippyType.Health:
					transform3 = UIHierarchyHelper.Instance.GetFirstHUDElement(eHUDElement.ProgressHealth).transform.Find("Label_HealthAmount");
					goto IL_36B;
				}
				Debug.LogError("Still need UI Destination for " + this.type);
				IL_36B:;
			}
			else
			{
				transform3 = firstHUDElement.transform;
			}
		}
		else
		{
			firstHUDElement = UIHierarchyHelper.Instance.GetFirstHUDElement(eHUDElement.InventoryButton);
			if (!(firstHUDElement != null))
			{
				this.PickUp(player);
				return;
			}
			transform3 = firstHUDElement.transform;
		}
		foreach (Transform transform4 in this._flyingVFX)
		{
			ParticleSystem component5 = transform4.GetComponent<ParticleSystem>();
			if (component5 != null)
			{
				if (this.type == FlippyComponent.eFlippyType.Item)
				{
					component5.startColor = this._item.Model.rarity.GetColor();
				}
				else if (this.type == FlippyComponent.eFlippyType.Relic)
				{
					component5.startColor = this._spirit.Model.RarityColor;
				}
				if (this.fly2d)
				{
				}
			}
		}
		if (this.fly2d)
		{
			LeanTween.move(base.gameObject, transform3.position, 0.5f, hashtable);
		}
		else
		{
			float z = Vector3.Distance(Camera.main.transform.position, base.transform.position);
			Vector3 vector = component2.WorldToScreenPoint(transform3.position);
			Vector3 to = Camera.main.ScreenToWorldPoint(new Vector3(vector.x, vector.y, z));
			LeanTween.move(base.gameObject, to, 0.5f, hashtable);
		}
		if (this._flippyObjectTransform != null)
		{
			LeanTween.scale(this._flippyObjectTransform.gameObject, new Vector3(0f, 0f, 0f), 0.5f);
		}
		this._disabledParticles.Clear();
		foreach (ParticleSystem particleSystem in base.gameObject.GetComponentsInChildren<ParticleSystem>())
		{
			if (particleSystem.gameObject.activeInHierarchy && !this._flyingVFX.Contains(particleSystem.transform) && !particleSystem.gameObject.name.StartsWith("LOD"))
			{
				particleSystem.gameObject.SetActive(false);
				this._disabledParticles.Add(particleSystem);
			}
		}
	}

	// Token: 0x06001970 RID: 6512 RVA: 0x000B00B4 File Offset: 0x000AE2B4
	private IEnumerator Destroy()
	{
		yield return new WaitForSeconds(1f);
		foreach (ParticleSystem particles in this._disabledParticles)
		{
			particles.gameObject.SetActive(true);
			particles.gameObject.layer = GameEngine.TransparentFXLayer;
		}
		GameUtils.ChangeChildrenLayers(base.gameObject, GameEngine.Instance.interactableLayer);
		if (this._flippyTransform != null)
		{
			this._flippyTransform.gameObject.SetActive(false);
		}
		ObjectManager.instance.DestroyManagedObject(base.gameObject, 0f, false);
		if (this._vfx != null)
		{
			ObjectManager.instance.DestroyManagedObject(this._vfx, 0f, false);
			this._vfx = null;
		}
		yield break;
	}

	// Token: 0x06001971 RID: 6513 RVA: 0x000B00D0 File Offset: 0x000AE2D0
	private void SetTransform(string flippyName)
	{
		string text = "LOD100/FlippyObject/" + flippyName;
		this._flippyTransform = base.transform.Find(text);
		if (this._flippyTransform != null)
		{
			this._flippyTransform.gameObject.SetActive(true);
		}
		else
		{
			Debug.LogError("Could not find: " + text + " for flippy");
		}
	}

	// Token: 0x06001972 RID: 6514 RVA: 0x000B0138 File Offset: 0x000AE338
	private void PlayDropAudio()
	{
		FusionAudio.PostEvent(this._audioEvent, true);
	}

	// Token: 0x06001973 RID: 6515 RVA: 0x000B0148 File Offset: 0x000AE348
	private void PlayPickUpAudio()
	{
		FusionAudio.PostEvent(this._pickupAudioEvent, true);
	}

	// Token: 0x06001974 RID: 6516 RVA: 0x000B0158 File Offset: 0x000AE358
	private void PickUp(GameObject player)
	{
		if (player == null)
		{
			return;
		}
		bool flag = true;
		DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
		if (this.type == FlippyComponent.eFlippyType.Item && this._item != null)
		{
			ItemInventoryComponent component = player.GetComponent<ItemInventoryComponent>();
			if (component != null)
			{
				component.AddLootedItem(this._item);
			}
			this._isAddedToInventory = true;
		}
		else if (this.type == FlippyComponent.eFlippyType.Relic && this._spirit != null)
		{
			SpiritInventoryComponent component2 = player.GetComponent<SpiritInventoryComponent>();
			if (component2 != null)
			{
				component2.AddSpiritToTemporaryInventory(this._spirit);
			}
			this._isAddedToInventory = true;
		}
		else if (this.type == FlippyComponent.eFlippyType.Gold)
		{
			MiscInventoryComponent component3 = player.GetComponent<MiscInventoryComponent>();
			if (component3 != null)
			{
				component3.TemporaryGold += this._goldAmount;
			}
			this._isAddedToInventory = true;
		}
		else if (this.type == FlippyComponent.eFlippyType.Health)
		{
			StatsComponent component4 = player.GetComponent<StatsComponent>();
			CappedResource resource = component4.GetResource(eResourceType.Health);
			float num = resource.MaxValue.Value * this._healthProportion;
			num *= 1f + component4.HPFromHealthOrbs.Value;
			component4.Heal(num, player);
			component4.HealthOrbPickup();
			this._vfx = (GameObject)ObjectManager.instance.GetNext(CharacterConstants.HealthFlippyVFXPrefab, player.transform.position, Quaternion.identity, string.Empty);
			this._vfx.transform.parent = player.transform;
			this._isAddedToInventory = true;
		}
		else if (this.type == FlippyComponent.eFlippyType.Mana)
		{
			StatsComponent component5 = player.GetComponent<StatsComponent>();
			CappedResource resource2 = component5.GetResource(eResourceType.Mana);
			float amount = resource2.MaxValue.Value * this._manaProportion;
			component5.ChangeManaBy(amount, player);
			component5.ManaOrbPickup();
			this._vfx = (GameObject)ObjectManager.instance.GetNext(CharacterConstants.ManaFlippyVFXPrefab, player.transform.position, Quaternion.identity, string.Empty);
			this._vfx.transform.parent = player.transform;
			this._isAddedToInventory = true;
		}
		if (dungeonTelemetryManager != null)
		{
			dungeonTelemetryManager.CountLooted(this.type);
		}
		if (flag)
		{
			base.StartCoroutine(this.Destroy());
		}
		this.ResetUIParticles();
	}

	// Token: 0x06001975 RID: 6517 RVA: 0x000B03A8 File Offset: 0x000AE5A8
	private void ResetUIParticles()
	{
		int layer = LayerMask.NameToLayer("TransparentFX");
		NGUITools.SetLayer(base.gameObject, layer);
		base.gameObject.transform.parent = ObjectManager.instance.transform;
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			component.enabled = false;
		}
		MeshRenderer componentInChildren = base.GetComponentInChildren<MeshRenderer>();
		if (componentInChildren != null)
		{
			UIInsertedRenderer component2 = componentInChildren.GetComponent<UIInsertedRenderer>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
		}
		if (this._flyingVFX != null)
		{
			foreach (Transform transform in this._flyingVFX)
			{
				ParticleSystem component3 = transform.GetComponent<ParticleSystem>();
				if (component3 != null)
				{
					UIInsertedRenderer component4 = component3.GetComponent<UIInsertedRenderer>();
					if (component4 != null)
					{
						component4.enabled = false;
					}
				}
			}
		}
	}

	// Token: 0x04001445 RID: 5189
	public const float NEAR_FLIPPY_DISTRIBUTION_DISTANCE = 3f;

	// Token: 0x04001446 RID: 5190
	public const float FAR_FLIPPY_DISTRIBUTION_DISTANCE = 6f;

	// Token: 0x04001447 RID: 5191
	private const float FlippyFullCircle = 6.2831855f;

	// Token: 0x04001448 RID: 5192
	public bool fly2d;

	// Token: 0x04001449 RID: 5193
	public FlippyComponent.eFlippyType type;

	// Token: 0x0400144A RID: 5194
	public FlippyComponent.eFlippyTypeItemDetail typeItemDetail;

	// Token: 0x0400144B RID: 5195
	private FusionAudio.eEvent _audioEvent;

	// Token: 0x0400144C RID: 5196
	private FusionAudio.eEvent _pickupAudioEvent;

	// Token: 0x0400144D RID: 5197
	private Transform _flippyTransform;

	// Token: 0x0400144E RID: 5198
	private ItemInstance _item;

	// Token: 0x0400144F RID: 5199
	private SpiritInstance _spirit;

	// Token: 0x04001450 RID: 5200
	private int _goldAmount;

	// Token: 0x04001451 RID: 5201
	private float _manaProportion;

	// Token: 0x04001452 RID: 5202
	private float _healthProportion;

	// Token: 0x04001453 RID: 5203
	private bool _isPickedUp;

	// Token: 0x04001454 RID: 5204
	private bool _isAddedToInventory;

	// Token: 0x04001455 RID: 5205
	private GameObject _vfx;

	// Token: 0x04001456 RID: 5206
	private Transform _flippyObjectTransform;

	// Token: 0x04001457 RID: 5207
	private List<Transform> _flyingVFX;

	// Token: 0x04001458 RID: 5208
	private List<ParticleSystem> _disabledParticles = new List<ParticleSystem>();

	// Token: 0x04001459 RID: 5209
	private Animation _flippyAnimation;

	// Token: 0x0400145A RID: 5210
	private static float[] _distributionAngles;

	// Token: 0x0400145B RID: 5211
	private static float MinFlippyAngle = 0f;

	// Token: 0x0400145C RID: 5212
	private static float MaxFlippyAngle = 0f;

	// Token: 0x0400145D RID: 5213
	private static float FlippyAngleRange = 0f;

	// Token: 0x0400145E RID: 5214
	private static List<FlippyComponent> _waitingForAutoPickup = new List<FlippyComponent>();

	// Token: 0x020002FA RID: 762
	public enum FlippyDistributionArc
	{
		// Token: 0x04001460 RID: 5216
		FullCircle,
		// Token: 0x04001461 RID: 5217
		QuarterCircleForward,
		// Token: 0x04001462 RID: 5218
		QuarterCircleBackward,
		// Token: 0x04001463 RID: 5219
		HalfCircleForward,
		// Token: 0x04001464 RID: 5220
		HalfCircleBackward
	}

	// Token: 0x020002FB RID: 763
	public enum eFlippyType
	{
		// Token: 0x04001466 RID: 5222
		Item,
		// Token: 0x04001467 RID: 5223
		Relic,
		// Token: 0x04001468 RID: 5224
		Gold,
		// Token: 0x04001469 RID: 5225
		Mana,
		// Token: 0x0400146A RID: 5226
		Health
	}

	// Token: 0x020002FC RID: 764
	public enum eFlippyTypeItemDetail
	{
		// Token: 0x0400146C RID: 5228
		Weapon,
		// Token: 0x0400146D RID: 5229
		Gear,
		// Token: 0x0400146E RID: 5230
		Components
	}
}
