using System;
using EB;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006F5 RID: 1781
[ActionCategory("Fusion UI")]
public class FUSION_ShowBossNotification : FsmStateAction
{
	// Token: 0x060034F1 RID: 13553 RVA: 0x00129C28 File Offset: 0x00127E28
	public override void OnEnter()
	{
		base.OnEnter();
		FUSION_ShowBossNotification.CreateNotification(this.customText.Value);
		base.Finish();
	}

	// Token: 0x060034F2 RID: 13554 RVA: 0x00129C48 File Offset: 0x00127E48
	public static void CreateNotification(string displayText)
	{
		GameObject bossNotification = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/MainHudUI_Elements/UI_BossNotification", UIHierarchyHelper.eUIType.HUD_Dynamic, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		if (bossNotification == null)
		{
			return;
		}
		EventDelegate.Add(bossNotification.transform.GetChild(0).GetComponent<TweenAlpha>().onFinished, delegate()
		{
			UnityEngine.Object.Destroy(bossNotification);
		});
		if (!string.IsNullOrEmpty(displayText))
		{
			if (!Localizer.IsID(displayText))
			{
				DebugSystem.LogError("FUSION_ShowBossNotification.OnEnter() : customText should be an ID, not a literal string.");
			}
			bossNotification.GetComponentInChildren<UILabel>().text = displayText;
		}
	}

	// Token: 0x04003CEA RID: 15594
	[HutongGames.PlayMaker.Tooltip("The text of the notification will be default unless this field is set.")]
	public FsmString customText;
}
