using System;
using UnityEngine;

// Token: 0x020009D3 RID: 2515
public class InventoryCharacterContainer
{
	// Token: 0x06004CAC RID: 19628 RVA: 0x0018A3B4 File Offset: 0x001885B4
	private InventoryCharacterContainer()
	{
	}

	// Token: 0x17000C8F RID: 3215
	// (get) Token: 0x06004CAD RID: 19629 RVA: 0x0018A3BC File Offset: 0x001885BC
	// (set) Token: 0x06004CAE RID: 19630 RVA: 0x0018A3C4 File Offset: 0x001885C4
	public InventoryPlayerUIController InventoryPlayerController { get; private set; }

	// Token: 0x17000C90 RID: 3216
	// (get) Token: 0x06004CAF RID: 19631 RVA: 0x0018A3D0 File Offset: 0x001885D0
	// (set) Token: 0x06004CB0 RID: 19632 RVA: 0x0018A3D8 File Offset: 0x001885D8
	public UIScene Scene { get; private set; }

	// Token: 0x17000C91 RID: 3217
	// (get) Token: 0x06004CB1 RID: 19633 RVA: 0x0018A3E4 File Offset: 0x001885E4
	public static InventoryCharacterContainer Instance
	{
		get
		{
			if (InventoryCharacterContainer._characterContainerInstance == null)
			{
				InventoryCharacterContainer._characterContainerInstance = new InventoryCharacterContainer();
			}
			if (InventoryCharacterContainer._characterContainerInstance.Scene == null)
			{
				InventoryCharacterContainer._characterContainerInstance.Initialize();
			}
			return InventoryCharacterContainer._characterContainerInstance;
		}
	}

	// Token: 0x17000C92 RID: 3218
	// (get) Token: 0x06004CB2 RID: 19634 RVA: 0x0018A42C File Offset: 0x0018862C
	public static bool HasInstance
	{
		get
		{
			return InventoryCharacterContainer._characterContainerInstance != null && InventoryCharacterContainer._characterContainerInstance.Scene != null;
		}
	}

	// Token: 0x06004CB3 RID: 19635 RVA: 0x0018A44C File Offset: 0x0018864C
	private void Initialize()
	{
		this.Scene = UIScene.LoadScene(false);
		this.Scene.InitializeLocalPlayer(InventoryPlayerUIController.eAnimatorControllerType.Inventory, true);
		this.InventoryPlayerController = this.Scene.portraitController.GetComponentInChildren<InventoryPlayerUIController>();
		GameUtils.ChangeChildrenLayers(this.Scene.gameObject, "InSceneUI");
	}

	// Token: 0x06004CB4 RID: 19636 RVA: 0x0018A4A0 File Offset: 0x001886A0
	public void SetLocator(UIWidget locator)
	{
		this.Scene.SetLocator(locator);
	}

	// Token: 0x06004CB5 RID: 19637 RVA: 0x0018A4B0 File Offset: 0x001886B0
	public void Show(bool isShowing, GameObject owner)
	{
		if (isShowing || this._owner == owner)
		{
			this._owner = owner;
			this.Scene.Show(isShowing);
			QualitySettings.blendWeights = ((!isShowing) ? BlendWeights.TwoBones : BlendWeights.FourBones);
		}
	}

	// Token: 0x0400515A RID: 20826
	private static InventoryCharacterContainer _characterContainerInstance;

	// Token: 0x0400515B RID: 20827
	private GameObject _owner;
}
