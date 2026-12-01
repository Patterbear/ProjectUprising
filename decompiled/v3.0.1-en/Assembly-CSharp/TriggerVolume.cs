using System;
using UnityEngine;

// Token: 0x020005DB RID: 1499
public class TriggerVolume : MonoBehaviour
{
	// Token: 0x14000075 RID: 117
	// (add) Token: 0x06002F5D RID: 12125 RVA: 0x00111020 File Offset: 0x0010F220
	// (remove) Token: 0x06002F5E RID: 12126 RVA: 0x0011103C File Offset: 0x0010F23C
	public event TriggerVolume.OnCollisionEvent onCollisionEvent;

	// Token: 0x14000076 RID: 118
	// (add) Token: 0x06002F5F RID: 12127 RVA: 0x00111058 File Offset: 0x0010F258
	// (remove) Token: 0x06002F60 RID: 12128 RVA: 0x00111074 File Offset: 0x0010F274
	public event TriggerVolume.OnExitEvent onExitEvent;

	// Token: 0x06002F61 RID: 12129 RVA: 0x00111090 File Offset: 0x0010F290
	private void Start()
	{
		base.GetComponent<Renderer>().enabled = false;
	}

	// Token: 0x06002F62 RID: 12130 RVA: 0x001110A0 File Offset: 0x0010F2A0
	private void OnTriggerEnter(Collider collisionTrigger)
	{
		bool flag = false;
		switch (this.triggerTargetType)
		{
		case TriggerVolume.eTriggerType.Player:
			if (collisionTrigger.gameObject.tag == "Player")
			{
				flag = true;
			}
			break;
		case TriggerVolume.eTriggerType.Enemy:
			if (collisionTrigger.gameObject.tag == "Enemy")
			{
				flag = true;
			}
			break;
		case TriggerVolume.eTriggerType.Any:
			if (collisionTrigger.gameObject.tag == "Player" || collisionTrigger.gameObject.tag == "Enemy")
			{
				flag = true;
			}
			break;
		}
		if (this.onCollisionEvent != null && flag)
		{
			this.onCollisionEvent();
		}
	}

	// Token: 0x06002F63 RID: 12131 RVA: 0x00111168 File Offset: 0x0010F368
	private void OnTriggerExit(Collider collisionTrigger)
	{
		bool flag = false;
		switch (this.triggerTargetType)
		{
		case TriggerVolume.eTriggerType.Player:
			if (collisionTrigger.gameObject.tag == "Player")
			{
				flag = true;
			}
			break;
		case TriggerVolume.eTriggerType.Enemy:
			if (collisionTrigger.gameObject.tag == "Enemy")
			{
				flag = true;
			}
			break;
		case TriggerVolume.eTriggerType.Any:
			if (collisionTrigger.gameObject.tag == "Player" || collisionTrigger.gameObject.tag == "Enemy")
			{
				flag = true;
			}
			break;
		}
		if (this.onExitEvent != null && flag)
		{
			this.onExitEvent(collisionTrigger.transform);
		}
	}

	// Token: 0x0400385C RID: 14428
	public TriggerVolume.eTriggerType triggerTargetType;

	// Token: 0x020005DC RID: 1500
	public enum eTriggerType
	{
		// Token: 0x04003860 RID: 14432
		Player,
		// Token: 0x04003861 RID: 14433
		Enemy,
		// Token: 0x04003862 RID: 14434
		Any
	}

	// Token: 0x02000B88 RID: 2952
	// (Invoke) Token: 0x0600595C RID: 22876
	public delegate void OnCollisionEvent();

	// Token: 0x02000B89 RID: 2953
	// (Invoke) Token: 0x06005960 RID: 22880
	public delegate void OnExitEvent(Transform transform);
}
