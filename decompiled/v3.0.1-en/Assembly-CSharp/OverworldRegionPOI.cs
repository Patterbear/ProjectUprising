using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005D0 RID: 1488
public class OverworldRegionPOI : InteractableComponent
{
	// Token: 0x06002F37 RID: 12087 RVA: 0x00110A98 File Offset: 0x0010EC98
	private void OnEnable()
	{
		if (base.transform.Find("HUDAnchor") == null)
		{
			GameObject gameObject = new GameObject("HUDAnchor");
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = Vector3.zero;
		}
		if (this._text == null)
		{
			this._text = (GameObject)ObjectManager.instance.GetNext("UIPrefabs/GlobalUI_Elements/UI_ObjectText", Vector3.zero, Quaternion.identity, string.Empty);
			this._text.transform.parent = base.transform;
			this._text.GetComponent<UIObjectText>().Init(this.displayName, new Color32(byte.MaxValue, 195, 0, byte.MaxValue), 0f, false);
		}
		InteractableStatsComponent interactableStatsComponent = base.gameObject.GetComponent<InteractableStatsComponent>();
		if (null == interactableStatsComponent)
		{
			interactableStatsComponent = base.gameObject.AddComponent<InteractableStatsComponent>();
		}
		interactableStatsComponent.ShouldOutline = false;
	}

	// Token: 0x06002F38 RID: 12088 RVA: 0x00110BA0 File Offset: 0x0010EDA0
	public override void Interact(GameObject player)
	{
		base.Interact(player);
		if (this.questPrereq.IsQuestObjectiveConditionSatisfied() && this.targetRegion.Count > 0)
		{
			GameStateManager.ToOverworld(false, OverworldRegionCatalog.Instance.GetModel(this.targetRegion[0]), -1, null, null);
		}
	}

	// Token: 0x04003845 RID: 14405
	public List<int> targetRegion = new List<int>();

	// Token: 0x04003846 RID: 14406
	public QuestPrerequisite questPrereq = new QuestPrerequisite();

	// Token: 0x04003847 RID: 14407
	private string displayName = string.Empty;

	// Token: 0x04003848 RID: 14408
	private GameObject _text;
}
