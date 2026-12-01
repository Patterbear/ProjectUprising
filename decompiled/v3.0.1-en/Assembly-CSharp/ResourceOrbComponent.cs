using System;
using EB;
using UnityEngine;

// Token: 0x0200033B RID: 827
public class ResourceOrbComponent : MonoBehaviour
{
	// Token: 0x06001C97 RID: 7319 RVA: 0x000C03DC File Offset: 0x000BE5DC
	private void Start()
	{
		this._playerController = PlayerManager.LocalPlayerController();
		if (this._playerController != null)
		{
			this._statsComponent = this._playerController.Stats;
			return;
		}
		EB.Debug.LogError("Could not obtain localPlayer GameObject", new object[0]);
	}

	// Token: 0x06001C98 RID: 7320 RVA: 0x000C042C File Offset: 0x000BE62C
	private void Update()
	{
		if (this._playerController == null)
		{
			return;
		}
		float num = Mathf.Abs((base.gameObject.transform.position - this._playerController.gameObject.transform.position).sqrMagnitude);
		if (num <= this.radius * this.radius)
		{
			this.Pickup(this._playerController);
		}
	}

	// Token: 0x06001C99 RID: 7321 RVA: 0x000C04A4 File Offset: 0x000BE6A4
	public void Pickup(PlayerController player)
	{
		ObjectManager.instance.DestroyManagedObject(base.gameObject, 0f, false);
		CappedResource resource = this._statsComponent.GetResource(this.resourceType);
		float num = resource.MaxValue.Value * this.percentage;
		eResourceType eResourceType = this.resourceType;
		if (eResourceType != eResourceType.Health)
		{
			if (eResourceType == eResourceType.Mana)
			{
				if (GameConstants.UseHealthAndManaOrbs)
				{
					this._statsComponent.ChangeManaBy(num, player.gameObject);
					ObjectManager.instance.GetNext(CharacterConstants.ManaFlippyVFXPrefab, player.gameObject.transform.position, Quaternion.identity, string.Empty);
				}
			}
		}
		else
		{
			num *= 1f + this._statsComponent.HPFromHealthOrbs.Value;
			this._statsComponent.Heal(num, player.gameObject);
			ObjectManager.instance.GetNext("Bundles/VFX/FX_HealthReceive", player.gameObject.transform.position, Quaternion.identity, string.Empty);
		}
	}

	// Token: 0x0400166C RID: 5740
	public float radius = 1.5f;

	// Token: 0x0400166D RID: 5741
	public float percentage = 0.2f;

	// Token: 0x0400166E RID: 5742
	public eResourceType resourceType;

	// Token: 0x0400166F RID: 5743
	private PlayerController _playerController;

	// Token: 0x04001670 RID: 5744
	private StatsComponent _statsComponent;
}
