using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A9C RID: 2716
public class StoryQuestLineRewardsModalModel : UIModalModel
{
	// Token: 0x06005373 RID: 21363 RVA: 0x001AEAB0 File Offset: 0x001ACCB0
	public StoryQuestLineRewardsModalModel(List<RedeemerItem> redeemers, string localizedInstructions, bool useContainer = false, string title = "")
	{
		this.redeemers = redeemers;
		this.localizedInstructions = localizedInstructions;
		this.visualStyle = eModalVisualStyle.StoryQuestLineRewards;
		this.textTitle = title;
		this.useContainer = useContainer;
	}

	// Token: 0x06005375 RID: 21365 RVA: 0x001AEAF4 File Offset: 0x001ACCF4
	public static void QueueRewardModal(List<RedeemerItem> redeemers, string localizedInstructions, bool useContainer = false, string title = "")
	{
		StoryQuestLineRewardsModalModel.QueueRewardModal(new StoryQuestLineRewardsModalModel(redeemers, localizedInstructions, useContainer, title));
	}

	// Token: 0x06005376 RID: 21366 RVA: 0x001AEB04 File Offset: 0x001ACD04
	public static void QueueRewardModal(StoryQuestLineRewardsModalModel model)
	{
		StoryQuestLineRewardsModalModel.pendingRewardsModals.Enqueue(model);
	}

	// Token: 0x06005377 RID: 21367 RVA: 0x001AEB14 File Offset: 0x001ACD14
	public static void ShowRewardModals(Action onFinished = null)
	{
		int numOpened = StoryQuestLineRewardsModalModel.pendingRewardsModals.Count;
		if (numOpened > 0)
		{
			Action action = delegate()
			{
				numOpened--;
				if (numOpened <= 0 && onFinished != null)
				{
					onFinished();
				}
			};
			while (StoryQuestLineRewardsModalModel.pendingRewardsModals.Count > 0)
			{
				StoryQuestLineRewardsModalModel storyQuestLineRewardsModalModel = StoryQuestLineRewardsModalModel.pendingRewardsModals.Dequeue();
				UIModalWindow uimodalWindow = storyQuestLineRewardsModalModel.CreateAndShow();
				if (uimodalWindow != null)
				{
					uimodalWindow.onDestroyed += action;
				}
				else
				{
					action();
				}
			}
		}
		else if (onFinished != null)
		{
			onFinished();
		}
	}

	// Token: 0x06005378 RID: 21368 RVA: 0x001AEBB8 File Offset: 0x001ACDB8
	public static void WaitForPrize()
	{
		StoryQuestLineRewardsModalModel._numWaitingForPrize++;
		if (StoryQuestLineRewardsModalModel._numWaitingForPrize > 1)
		{
			return;
		}
		StoryLog.Instance.onGrantedPrize += StoryQuestLineRewardsModalModel.OnPrizeReceived;
	}

	// Token: 0x06005379 RID: 21369 RVA: 0x001AEBF4 File Offset: 0x001ACDF4
	public static void StopWaitingForPrize()
	{
		StoryQuestLineRewardsModalModel._numWaitingForPrize--;
		if (StoryQuestLineRewardsModalModel._numWaitingForPrize <= 0)
		{
			if (StoryQuestLineRewardsModalModel._numWaitingForPrize < 0)
			{
				StoryQuestLineRewardsModalModel._numWaitingForPrize = 0;
				Debug.LogWarning("NumWaitingForPrize can't drop below 0");
			}
			else
			{
				StoryLog.Instance.onGrantedPrize -= StoryQuestLineRewardsModalModel.OnPrizeReceived;
			}
		}
	}

	// Token: 0x0600537A RID: 21370 RVA: 0x001AEC50 File Offset: 0x001ACE50
	private static void OnPrizeReceived(List<RedeemerItem> prizes)
	{
		StoryQuestLineRewardsModalModel.QueueRewardModal(prizes, string.Empty, false, string.Empty);
	}

	// Token: 0x04005804 RID: 22532
	public List<RedeemerItem> redeemers;

	// Token: 0x04005805 RID: 22533
	public string localizedInstructions;

	// Token: 0x04005806 RID: 22534
	public bool useContainer;

	// Token: 0x04005807 RID: 22535
	private static Queue<StoryQuestLineRewardsModalModel> pendingRewardsModals = new Queue<StoryQuestLineRewardsModalModel>();

	// Token: 0x04005808 RID: 22536
	private static int _numWaitingForPrize = 0;
}
