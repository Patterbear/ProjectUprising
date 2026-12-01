using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A7A RID: 2682
public class SpiritRealmTrackUIComponent : MonoBehaviour
{
	// Token: 0x140000E1 RID: 225
	// (add) Token: 0x06005274 RID: 21108 RVA: 0x001A8C34 File Offset: 0x001A6E34
	// (remove) Token: 0x06005275 RID: 21109 RVA: 0x001A8C50 File Offset: 0x001A6E50
	public event SpiritRealmTrackUIComponent.TrackClickedEventHandler OnTrackClicked;

	// Token: 0x17000D29 RID: 3369
	// (get) Token: 0x06005276 RID: 21110 RVA: 0x001A8C6C File Offset: 0x001A6E6C
	public SpiritRealmTrack TrackData
	{
		get
		{
			return this._trackData;
		}
	}

	// Token: 0x06005277 RID: 21111 RVA: 0x001A8C74 File Offset: 0x001A6E74
	public void SetTrack(SpiritRealmTrack track)
	{
		this._trackData = track;
		this.trackNameLabel.LiteralText = this._trackData.DisplayName;
		if (this.metapowerLabel != null)
		{
			this.metapowerLabel.LiteralText = this._trackData.RequiredMetapower.ToString();
			if (!this.DoesPlayerMeetMetapowerRequired())
			{
				this.metapowerLabel.color = GlobalUIData.Instance.genericRed;
				this.lockIcon.SetActive(true);
				this.selectButton.isEnabled = false;
			}
			else
			{
				this.metapowerLabel.color = Color.white;
				this.lockIcon.SetActive(false);
				this.selectButton.isEnabled = true;
			}
		}
		if (this.shardUI != null)
		{
			ShardInstance shardInstance = CharacterManager.Instance.CurrentCharacter.CurrencyRecord.GetShardInstance(track.ShardType);
			if (shardInstance != null)
			{
				this.shardUI.SetRedeemer(shardInstance.GetRedeemer(), false);
			}
		}
		if (this.itemRewardGrid != null)
		{
			List<DungeonModel> list = new List<DungeonModel>();
			foreach (SpiritRealmNode spiritRealmNode in this.TrackData.Nodes.Values)
			{
				QuestLine questLine = StoryDataInterface.FindQuestLine(spiritRealmNode.QuestLineId);
				TaskBase firstTask = questLine.GetFirstTask();
				foreach (QuestDifficulty questDifficulty in firstTask.Difficulties.Values)
				{
					DungeonModel model = DungeonCatalog.Instance.GetModel(questDifficulty.DungeonId);
					if (model != null)
					{
						list.Add(model);
					}
				}
			}
			this._possibleRewards = LootListReader.Instance.GetLootListPreview(list);
			int num = 0;
			while (num < this.maxItems && num < this._possibleRewards.Count)
			{
				RewardIcon.Create(this.itemRewardGrid.gameObject, this._possibleRewards[num]);
				num++;
			}
			this.itemRewardGrid.Reposition();
		}
	}

	// Token: 0x06005278 RID: 21112 RVA: 0x001A8EE8 File Offset: 0x001A70E8
	public void ClickTrack()
	{
		if (this.OnTrackClicked != null)
		{
			this.OnTrackClicked(this);
		}
	}

	// Token: 0x06005279 RID: 21113 RVA: 0x001A8F04 File Offset: 0x001A7104
	public void ViewMorePossibleLoot()
	{
		new UIModalPossibleLootModel
		{
			possibleRewards = this._possibleRewards
		}.CreateAndShow();
	}

	// Token: 0x0600527A RID: 21114 RVA: 0x001A8F2C File Offset: 0x001A712C
	private bool DoesPlayerMeetMetapowerRequired()
	{
		return this._trackData != null && MetaPowerCalculator.GetLocalPlayerMetaPower() >= this._trackData.RequiredMetapower;
	}

	// Token: 0x040056E2 RID: 22242
	public UILabel trackNameLabel;

	// Token: 0x040056E3 RID: 22243
	public UILabel metapowerLabel;

	// Token: 0x040056E4 RID: 22244
	public GameObject lockIcon;

	// Token: 0x040056E5 RID: 22245
	public UIButton selectButton;

	// Token: 0x040056E6 RID: 22246
	public UIGrid itemRewardGrid;

	// Token: 0x040056E7 RID: 22247
	public UICurrency shardUI;

	// Token: 0x040056E8 RID: 22248
	public int maxItems = 6;

	// Token: 0x040056E9 RID: 22249
	private List<ItemModel> _possibleRewards;

	// Token: 0x040056EA RID: 22250
	private SpiritRealmTrack _trackData;

	// Token: 0x02000BAF RID: 2991
	// (Invoke) Token: 0x060059F8 RID: 23032
	public delegate void TrackClickedEventHandler(SpiritRealmTrackUIComponent trackUI);
}
