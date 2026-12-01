using System;
using UnityEngine;

// Token: 0x02000A64 RID: 2660
public class SpiritIconUI : GearIconUI
{
	// Token: 0x17000D0F RID: 3343
	// (get) Token: 0x06005177 RID: 20855 RVA: 0x001A296C File Offset: 0x001A0B6C
	// (set) Token: 0x06005178 RID: 20856 RVA: 0x001A2974 File Offset: 0x001A0B74
	public override GearInstance Gear
	{
		get
		{
			return this._model;
		}
		protected set
		{
			this._model = (value as SpiritInstance);
		}
	}

	// Token: 0x06005179 RID: 20857 RVA: 0x001A2984 File Offset: 0x001A0B84
	public void SetSpirit(SpiritInstance spirit, string placeholderIconName = "Bundles/UI/UI_Containers/Icon_Crate_Crew_0{0}.png")
	{
		this._spiritItem = this.spiritPlaceholder.GetGameObject().GetComponent<SpiritItemController>();
		base.IsRelicRevealIcon = true;
		base.IsRevealFinished = false;
		this.relicTexture.LoadMainTexture(UIConstants.GetValidVisualRarityPath(placeholderIconName, spirit.Model.rarity));
		this._spiritItem.SetGearInstance(base.DisplayMode, spirit);
		UnityEngine.Object.Destroy(this._spiritItem.GetComponent<FusionDragDropItem>());
		if (base.IsRelicRevealIcon)
		{
			this._spiritItem.gameObject.SetActive(false);
		}
		this.Gear = spirit;
	}

	// Token: 0x0600517A RID: 20858 RVA: 0x001A2A18 File Offset: 0x001A0C18
	protected override void CreateFlipFX()
	{
		if (!string.IsNullOrEmpty(this.flipFXPrefab.fileName))
		{
			GameObject gameObject = this.flipFXPrefab.Value as GameObject;
			if (gameObject != null)
			{
				this._flipFX = NGUITools.AddChild(this.fxTarget, gameObject);
				GameUtils.ChangeChildrenLayers(this._flipFX, "ParticleFX");
			}
		}
	}

	// Token: 0x0600517B RID: 20859 RVA: 0x001A2A7C File Offset: 0x001A0C7C
	protected override void OnRevealEnds()
	{
		base.OnRevealEnds();
		if (this._flipFX != null)
		{
			UnityEngine.Object.Destroy(this._flipFX);
		}
	}

	// Token: 0x0600517C RID: 20860 RVA: 0x001A2AAC File Offset: 0x001A0CAC
	public override void ForceReveal()
	{
		base.ForceReveal();
		if (base.IsRelicRevealIcon)
		{
			this._spiritItem.gameObject.SetActive(true);
		}
	}

	// Token: 0x040055FF RID: 22015
	public UIPrefabPlaceholder spiritPlaceholder;

	// Token: 0x04005600 RID: 22016
	private SpiritInstance _model;

	// Token: 0x04005601 RID: 22017
	private SpiritItemController _spiritItem;

	// Token: 0x04005602 RID: 22018
	private GameObject _flipFX;

	// Token: 0x04005603 RID: 22019
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference flipFXPrefab;
}
