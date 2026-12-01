using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020003E2 RID: 994
[VisibleAtDesignLevel]
public class OnAbilityEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x06002136 RID: 8502 RVA: 0x000D06C0 File Offset: 0x000CE8C0
	public OnAbilityEvent(Ability ability)
	{
		this.ability = ability;
		this.abilityName = ability.Model.abilityName;
	}

	// Token: 0x06002137 RID: 8503 RVA: 0x000D06E0 File Offset: 0x000CE8E0
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.ability.Owner
		};
	}

	// Token: 0x06002138 RID: 8504 RVA: 0x000D06F8 File Offset: 0x000CE8F8
	public void UpdateFsmEventData()
	{
		Fsm.EventData.StringData = this.abilityName;
	}

	// Token: 0x04001936 RID: 6454
	public Ability ability;

	// Token: 0x04001937 RID: 6455
	[SerializeField]
	public string abilityName;
}
