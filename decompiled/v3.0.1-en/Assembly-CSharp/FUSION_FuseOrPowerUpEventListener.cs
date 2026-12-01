using System;
using HutongGames.PlayMaker;

// Token: 0x020006D3 RID: 1747
[ActionCategory("Fusion Tutorial")]
public class FUSION_FuseOrPowerUpEventListener : FUSION_EventListener<FuseOrPowerUpSpiritEvent>
{
	// Token: 0x060034A1 RID: 13473 RVA: 0x001292AC File Offset: 0x001274AC
	protected override void OnEventReceived()
	{
		UIHierarchyHelper.Instance.EnableUIInteraction(false);
		EventManager.instance.AddListener<ScreenOpenedEvent>(new EventManager.EventDelegate<ScreenOpenedEvent>(this.OnScreenOpened), 0);
	}

	// Token: 0x060034A2 RID: 13474 RVA: 0x001292DC File Offset: 0x001274DC
	private void OnScreenOpened(ScreenOpenedEvent evt)
	{
		if (evt.Screen == eScreens.CrewPowerupResults)
		{
			EventManager.instance.RemoveListener<ScreenOpenedEvent>(new EventManager.EventDelegate<ScreenOpenedEvent>(this.OnScreenOpened));
			UIHierarchyHelper.Instance.EnableUIInteraction(true);
			EventManager.instance.AddListener<ScreenClosedEvent>(new EventManager.EventDelegate<ScreenClosedEvent>(this.OnScreenClosed), 0);
		}
	}

	// Token: 0x060034A3 RID: 13475 RVA: 0x00129330 File Offset: 0x00127530
	private void OnScreenClosed(ScreenClosedEvent evt)
	{
		if (evt.Screen == eScreens.CrewPowerupResults)
		{
			EventManager.instance.RemoveListener<ScreenClosedEvent>(new EventManager.EventDelegate<ScreenClosedEvent>(this.OnScreenClosed));
			UIWindowingSystem.Instance.InterruptExitStack();
			base.Fsm.Event(this.eventToCall);
		}
	}

	// Token: 0x04003CB8 RID: 15544
	public FsmEvent eventToCall;
}
