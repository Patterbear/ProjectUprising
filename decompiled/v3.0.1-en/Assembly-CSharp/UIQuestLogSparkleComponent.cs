using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000ADA RID: 2778
public class UIQuestLogSparkleComponent : UIButtonSparkleComponent
{
	// Token: 0x17000D86 RID: 3462
	// (get) Token: 0x060054EE RID: 21742 RVA: 0x001B64D8 File Offset: 0x001B46D8
	protected override bool DisableSparkleOnClick
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060054EF RID: 21743 RVA: 0x001B64DC File Offset: 0x001B46DC
	protected override void Awake()
	{
		EventManager.instance.AddListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent), 0);
		base.Awake();
	}

	// Token: 0x060054F0 RID: 21744 RVA: 0x001B64FC File Offset: 0x001B46FC
	public void Start()
	{
		base.ResizeVFX(base.transform.lossyScale.x / UIQuestLogSparkleComponent.DefaultScale);
	}

	// Token: 0x060054F1 RID: 21745 RVA: 0x001B6528 File Offset: 0x001B4728
	private void OnDestroy()
	{
		if (EventManager.HasBeenCreated)
		{
			EventManager.instance.RemoveListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent));
		}
	}

	// Token: 0x060054F2 RID: 21746 RVA: 0x001B6558 File Offset: 0x001B4758
	private void OnStoryQuestEvent(StoryQuestEvent evt)
	{
		StoryQuestEvent.EventType eventType = evt.GetEventType();
		if (eventType == StoryQuestEvent.EventType.startQuestLine)
		{
			if (evt.Line != null && evt.Line.Type == QuestLine.eType.Main)
			{
				this.StopSparkle();
				this.Update();
			}
		}
	}

	// Token: 0x060054F3 RID: 21747 RVA: 0x001B65AC File Offset: 0x001B47AC
	protected override bool ShouldSparkle()
	{
		return true;
	}

	// Token: 0x060054F4 RID: 21748 RVA: 0x001B65B0 File Offset: 0x001B47B0
	protected override void SetShouldNotSparkle()
	{
	}

	// Token: 0x060054F5 RID: 21749 RVA: 0x001B65B4 File Offset: 0x001B47B4
	protected override void StartSparkle()
	{
		base.StartSparkle();
		base.ResizeVFX(base.transform.lossyScale.x / UIQuestLogSparkleComponent.DefaultScale);
	}

	// Token: 0x060054F6 RID: 21750 RVA: 0x001B65E8 File Offset: 0x001B47E8
	public void ShowFlyingVFX()
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			Transform hudanchor = playerController.GetHUDAnchor();
			if (hudanchor != null)
			{
				UIUtils.FlyVFXToUIElement(this.vfxParent, hudanchor.position, GlobalPrefabData.Instance.flyingVFXBlue, delegate
				{
					this.StopSparkle();
					this.Update();
				});
			}
		}
	}

	// Token: 0x04005A0B RID: 23051
	private static readonly float DefaultScale = 0.001474926f;
}
