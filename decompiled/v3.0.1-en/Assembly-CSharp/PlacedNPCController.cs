using System;
using UnityEngine;

// Token: 0x0200032E RID: 814
public class PlacedNPCController : MonoBehaviour
{
	// Token: 0x06001BB6 RID: 7094 RVA: 0x000BADF4 File Offset: 0x000B8FF4
	public void Start()
	{
		CharacterModel model = CharacterCatalog.Instance.GetModel(this.npcInternalName);
		if (model == null)
		{
			DebugSystem.LogError("Can't find Character '{0}'", new object[]
			{
				this.npcInternalName
			});
			return;
		}
		CharacterComponent characterComponent = base.gameObject.AddComponent<CharacterComponent>();
		characterComponent.OnSpawn(model, base.gameObject, -1, false, null, false);
	}

	// Token: 0x040015E0 RID: 5600
	public string npcInternalName;
}
