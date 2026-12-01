using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AF7 RID: 2807
public class UILeaderboardContainerController : MonoBehaviour
{
	// Token: 0x060055E5 RID: 21989 RVA: 0x001BAB00 File Offset: 0x001B8D00
	private void Start()
	{
		this.Refresh(DungeonStatsCollector.Instance.GetPlayerIds());
	}

	// Token: 0x060055E6 RID: 21990 RVA: 0x001BAB14 File Offset: 0x001B8D14
	private void Refresh(List<Id> players)
	{
		this._leaderboardSlotsContainer.SetActive(true);
		for (int i = 0; i < this._leaderboardSlots.Count; i++)
		{
			UILeaderboardSlotController uileaderboardSlotController = this._leaderboardSlots[i];
			uileaderboardSlotController.Clear();
			bool flag = i < players.Count;
			uileaderboardSlotController.gameObject.SetActive(flag);
			if (flag)
			{
				uileaderboardSlotController.SetPartyMember(players[i]);
			}
		}
	}

	// Token: 0x04005AC3 RID: 23235
	public List<UILeaderboardSlotController> _leaderboardSlots;

	// Token: 0x04005AC4 RID: 23236
	public GameObject _leaderboardSlotsContainer;
}
