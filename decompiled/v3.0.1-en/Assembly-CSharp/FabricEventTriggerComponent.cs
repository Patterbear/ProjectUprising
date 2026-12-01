using System;
using Fabric;
using UnityEngine;

// Token: 0x020002F8 RID: 760
public class FabricEventTriggerComponent : MonoBehaviour
{
	// Token: 0x06001956 RID: 6486 RVA: 0x000AEF0C File Offset: 0x000AD10C
	private void Awake()
	{
		this._fabricEventTrigger = base.gameObject.AddComponent<EventTrigger>();
		this._fabricEventTrigger._eventName = FusionAudio.EventString(this.eventTrigger);
		this._fabricEventTrigger._eventTriggerType = this.triggerType;
		this._fabricEventTrigger._eventAction = this.eventAction;
	}

	// Token: 0x04001441 RID: 5185
	public EventTriggerType triggerType;

	// Token: 0x04001442 RID: 5186
	public EventAction eventAction;

	// Token: 0x04001443 RID: 5187
	[HideInInspector]
	public FusionAudio.eEvent eventTrigger;

	// Token: 0x04001444 RID: 5188
	private EventTrigger _fabricEventTrigger;
}
