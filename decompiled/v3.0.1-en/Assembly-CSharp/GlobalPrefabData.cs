using System;
using EB;
using UnityEngine;

// Token: 0x0200070E RID: 1806
[System.Serializable]
public class GlobalPrefabData : ScriptableObject
{
	// Token: 0x17000740 RID: 1856
	// (get) Token: 0x0600357A RID: 13690 RVA: 0x0012D4C0 File Offset: 0x0012B6C0
	public static GlobalPrefabData Instance
	{
		get
		{
			if (GlobalPrefabData._instance == null)
			{
				GlobalPrefabData._instance = Assets.Load<GlobalPrefabData>("Bundles/DataModels/GlobalPrefabData");
			}
			return GlobalPrefabData._instance;
		}
	}

	// Token: 0x04003D7C RID: 15740
	[Parameter("Bact Tank Glass", "Traps")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference bactaTankGlass = new ResourcesReference();

	// Token: 0x04003D7D RID: 15741
	[ResourcesReference(typeof(GameObject), true)]
	[Parameter("Quest Marker", "General")]
	public ResourcesReference questMarker = new ResourcesReference();

	// Token: 0x04003D7E RID: 15742
	[Parameter("Location VFX", "Exit Interact Object")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference exitLocationVFX = new ResourcesReference();

	// Token: 0x04003D7F RID: 15743
	[Parameter("Interactable VFX", "Exit Interact Object")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference exitInteractableVFX = new ResourcesReference();

	// Token: 0x04003D80 RID: 15744
	[Parameter("Sell Items", "UI")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference uiSellItems = new ResourcesReference();

	// Token: 0x04003D81 RID: 15745
	[ResourcesReference(typeof(GameObject), true)]
	[Parameter("Sector Map Res Pop", "UI VFX")]
	public ResourcesReference sectorMapResPop = new ResourcesReference();

	// Token: 0x04003D82 RID: 15746
	[Parameter("Sector Map Res Bar", "UI VFX")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference sectorMapResBar = new ResourcesReference();

	// Token: 0x04003D83 RID: 15747
	[Parameter("Power Up VFX", "UI VFX")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference powerUpVFX;

	// Token: 0x04003D84 RID: 15748
	[Parameter("Power Up Slot VFX", "UI VFX")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference powerUpSlotVFX;

	// Token: 0x04003D85 RID: 15749
	[Parameter("Notification VFX", "UI VFX")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference notificationVFX;

	// Token: 0x04003D86 RID: 15750
	[Parameter("Yellow Sector Map Flying VFX", "UI VFX")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference sectorMapButtonFlyingVFXYellow;

	// Token: 0x04003D87 RID: 15751
	[ResourcesReference(typeof(GameObject), true)]
	[Parameter("Red Sector Map Flying VFX", "UI VFX")]
	public ResourcesReference sectorMapButtonFlyingVFXRed;

	// Token: 0x04003D88 RID: 15752
	[ResourcesReference(typeof(GameObject), true)]
	[Parameter("Blue Flying VFX", "UI VFX")]
	public ResourcesReference flyingVFXBlue;

	// Token: 0x04003D89 RID: 15753
	[ResourcesReference(typeof(GameObject), true)]
	[Parameter("Armory Set Appearance VFX", "UI VFX")]
	public ResourcesReference armorySetAppearanceVFX;

	// Token: 0x04003D8A RID: 15754
	[ResourcesReference(typeof(GameObject), true)]
	[Parameter("Filler Spawner", "Spawning Layering System")]
	public ResourcesReference layeringSystemFillerSpawner;

	// Token: 0x04003D8B RID: 15755
	[ResourcesReference(typeof(GameObject), true)]
	[Parameter("Proxy Player Spawner", "Spawning Layering System")]
	public ResourcesReference layeringSystemProxyPlayerSpawner;

	// Token: 0x04003D8C RID: 15756
	[Parameter("NPC Spawner", "Spawning Layering System")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference layeringSystemNPCSpawner;

	// Token: 0x04003D8D RID: 15757
	[Parameter("NPC Prop Spawner", "Spawning Layering System")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference layeringSystemNPCPropSpawner;

	// Token: 0x04003D8E RID: 15758
	[Parameter("Prefab Spawner", "Spawning Layering System")]
	[ResourcesReference(typeof(GameObject), true)]
	public ResourcesReference layeringSystemPrefabSpawner;

	// Token: 0x04003D8F RID: 15759
	public static GlobalPrefabData _instance;
}
