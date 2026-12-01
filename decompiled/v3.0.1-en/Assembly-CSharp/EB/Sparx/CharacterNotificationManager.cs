using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020008A0 RID: 2208
	public class CharacterNotificationManager : Manager
	{
		// Token: 0x06004131 RID: 16689 RVA: 0x00158304 File Offset: 0x00156504
		public override void Initialize(Config config)
		{
		}

		// Token: 0x06004132 RID: 16690 RVA: 0x00158308 File Offset: 0x00156508
		public override void Async(string message, object payload)
		{
			switch (message)
			{
			case "1":
				this.OnReceiveMessageGoldChanged(payload);
				break;
			case "2":
				this.OnReceiveMessageSpiritsChanged(payload);
				break;
			case "3":
				this.OnReceiveMessageInventoryChanged(payload);
				break;
			case "4":
				this.OnReceiveMessageTreasureSpotTokenChanged(payload);
				break;
			case "5":
				this.OnReceiveMessageShardsChanged(payload);
				break;
			case "6":
				this.OnReceiveMessageFactionRepChanged(payload);
				break;
			case "7":
				this.OnReceiveMessageAbilitiesChanged(payload);
				break;
			case "8":
				this.OnReceiveMessageArmoryChanged(payload);
				break;
			case "9":
				this.OnReceiveMessageXPChanged(payload);
				break;
			case "10":
				this.OnReceiveMessageTitleChanged(payload);
				break;
			case "11":
				this.OnReceiveMessageQuestChanged(payload);
				break;
			case "12":
				this.OnReceiveMessageStaminaChanged(payload);
				break;
			}
		}

		// Token: 0x06004133 RID: 16691 RVA: 0x001584A8 File Offset: 0x001566A8
		private void OnReceiveMessageArmoryChanged(object payload)
		{
			if (this.OnArmoryChanged == null)
			{
				return;
			}
			int characterId = Dot.Integer("c", payload, -1);
			ArrayList newSlotsDiscovered = Dot.Array("o", payload, new ArrayList());
			ArrayList newSlotsCompleted = Dot.Array("p", payload, new ArrayList());
			ArrayList newArmorySetIdsCompleted = Dot.Array("a", payload, new ArrayList());
			Hashtable newArmoryRecord = Dot.Object("r", payload, new Hashtable());
			FusionArmoryDataChanged obj = new FusionArmoryDataChanged(characterId, newSlotsDiscovered, newSlotsCompleted, newArmorySetIdsCompleted, newArmoryRecord);
			this.OnArmoryChanged(obj);
		}

		// Token: 0x06004134 RID: 16692 RVA: 0x00158530 File Offset: 0x00156730
		private void OnReceiveMessageFactionRepChanged(object payload)
		{
			if (this.OnFactionRepChanged == null)
			{
				return;
			}
			int characterId = Dot.Integer("c", payload, -1);
			Hashtable factionRepRecord = Dot.Object("r", payload, null);
			FusionFactionRepRecordData obj = new FusionFactionRepRecordData(characterId, factionRepRecord);
			this.OnFactionRepChanged(obj);
		}

		// Token: 0x06004135 RID: 16693 RVA: 0x00158578 File Offset: 0x00156778
		private void OnReceiveMessageGoldChanged(object payload)
		{
			if (this.OnGoldChanged == null)
			{
				return;
			}
			int characterId = Dot.Integer("c", payload, -1);
			int originalGold = Dot.Integer("o", payload, -1);
			int newGold = Dot.Integer("n", payload, -1);
			GoldChangedData obj = new GoldChangedData(characterId, originalGold, newGold);
			this.OnGoldChanged(obj);
		}

		// Token: 0x06004136 RID: 16694 RVA: 0x001585D0 File Offset: 0x001567D0
		private void OnReceiveMessageStaminaChanged(object payload)
		{
			if (this.OnStaminaChanged == null)
			{
				return;
			}
			int characterId = Dot.Integer("c", payload, -1);
			int originalStamina = Dot.Integer("o", payload, -1);
			int newStamina = Dot.Integer("n", payload, -1);
			StaminaChangedData obj = new StaminaChangedData(characterId, originalStamina, newStamina);
			this.OnStaminaChanged(obj);
		}

		// Token: 0x06004137 RID: 16695 RVA: 0x00158628 File Offset: 0x00156828
		private void OnReceiveMessageShardsChanged(object payload)
		{
			if (this.OnShardsChanged == null)
			{
				return;
			}
			int characterId = Dot.Integer("c", payload, -1);
			Hashtable newShards = Dot.Object("r", payload, null);
			ShardsChangedData obj = new ShardsChangedData(characterId, newShards);
			this.OnShardsChanged(obj);
		}

		// Token: 0x06004138 RID: 16696 RVA: 0x00158670 File Offset: 0x00156870
		private void OnReceiveMessageAbilitiesChanged(object payload)
		{
			if (this.OnAbilitiesChanged == null)
			{
				return;
			}
			int characterId = Dot.Integer("c", payload, -1);
			Hashtable newAbilitiesRecord = Dot.Object("r", payload, null);
			AbilitiesChangedData obj = new AbilitiesChangedData(characterId, newAbilitiesRecord);
			this.OnAbilitiesChanged(obj);
		}

		// Token: 0x06004139 RID: 16697 RVA: 0x001586B8 File Offset: 0x001568B8
		private void OnReceiveMessageSpiritsChanged(object payload)
		{
			if (this.OnSpiritsChanged == null)
			{
				return;
			}
			int characterId = Dot.Integer("c", payload, -1);
			Hashtable newSpiritsRecord = Dot.Object("r", payload, null);
			Hashtable newSpirit = Dot.Object("s", payload, null);
			SpiritsChangedData obj = new SpiritsChangedData(characterId, newSpiritsRecord, newSpirit);
			this.OnSpiritsChanged(obj);
		}

		// Token: 0x0600413A RID: 16698 RVA: 0x00158710 File Offset: 0x00156910
		private void OnReceiveMessageTreasureSpotTokenChanged(object payload)
		{
			if (this.OnTreasureSpotTokenChanged == null)
			{
				return;
			}
			TreasureSpotTokenChangedData obj = new TreasureSpotTokenChangedData((Hashtable)payload);
			this.OnTreasureSpotTokenChanged(obj);
		}

		// Token: 0x0600413B RID: 16699 RVA: 0x00158744 File Offset: 0x00156944
		private void OnReceiveMessageInventoryChanged(object payload)
		{
			if (this.OnInventoryChanged == null)
			{
				return;
			}
			int characterId = Dot.Integer("c", payload, -1);
			Hashtable newInventoryRecord = Dot.Object("r", payload, null);
			Hashtable newItem = Dot.Object("i", payload, null);
			int quantity = Dot.Integer("q", payload, 1);
			InventoryChangedData obj = new InventoryChangedData(characterId, newInventoryRecord, newItem, quantity);
			this.OnInventoryChanged(obj);
		}

		// Token: 0x0600413C RID: 16700 RVA: 0x001587AC File Offset: 0x001569AC
		private void OnReceiveMessageXPChanged(object payload)
		{
			if (this.OnXPChanged == null)
			{
				return;
			}
			int characterId = Dot.Integer("c", payload, -1);
			int xp = Dot.Integer("x", payload, -1);
			int level = Dot.Integer("l", payload, -1);
			FusionCharacterXPChangedData obj = new FusionCharacterXPChangedData(characterId, xp, level);
			this.OnXPChanged(obj);
		}

		// Token: 0x0600413D RID: 16701 RVA: 0x00158804 File Offset: 0x00156A04
		private void OnReceiveMessageTitleChanged(object payload)
		{
			if (this.OnTitleChanged == null)
			{
				return;
			}
			int characterId = Dot.Integer("c", payload, -1);
			string titleId = Dot.String("r", payload, string.Empty);
			TitlesChangedData obj = new TitlesChangedData(characterId, titleId);
			this.OnTitleChanged(obj);
		}

		// Token: 0x0600413E RID: 16702 RVA: 0x00158850 File Offset: 0x00156A50
		private void OnReceiveMessageQuestChanged(object payload)
		{
			if (this.OnQuestChanged == null)
			{
				return;
			}
			int characterId = Dot.Integer("c", payload, -1);
			string questLineId = Dot.String("l", payload, string.Empty);
			Hashtable questRecord = Dot.Object("q", payload, null);
			this.OnQuestChanged(new QuestChangedData(characterId, questRecord, questLineId));
		}

		// Token: 0x04004873 RID: 18547
		private const string kNotificationMessageGoldChanged = "1";

		// Token: 0x04004874 RID: 18548
		private const string kNotificationMessageSpiritsChanged = "2";

		// Token: 0x04004875 RID: 18549
		private const string kNotificationMessageInventoryChanged = "3";

		// Token: 0x04004876 RID: 18550
		private const string kMessageTreasureSpotTokenChanged = "4";

		// Token: 0x04004877 RID: 18551
		private const string kNotificationMessageShardsChanged = "5";

		// Token: 0x04004878 RID: 18552
		private const string kNotificationMessageFactionRepChanged = "6";

		// Token: 0x04004879 RID: 18553
		private const string kNotificationMessageAbilityChanged = "7";

		// Token: 0x0400487A RID: 18554
		private const string kNotificationMessageArmoryChanged = "8";

		// Token: 0x0400487B RID: 18555
		private const string kNotificationMessageXPChanged = "9";

		// Token: 0x0400487C RID: 18556
		private const string kNotificationMessageTitleChanged = "10";

		// Token: 0x0400487D RID: 18557
		private const string kNotificationMessageQuestChanged = "11";

		// Token: 0x0400487E RID: 18558
		private const string kNotificationMessageStaminaChanged = "12";

		// Token: 0x0400487F RID: 18559
		public Action<AbilitiesChangedData> OnAbilitiesChanged;

		// Token: 0x04004880 RID: 18560
		public Action<GoldChangedData> OnGoldChanged;

		// Token: 0x04004881 RID: 18561
		public Action<SpiritsChangedData> OnSpiritsChanged;

		// Token: 0x04004882 RID: 18562
		public Action<InventoryChangedData> OnInventoryChanged;

		// Token: 0x04004883 RID: 18563
		public Action<ShardsChangedData> OnShardsChanged;

		// Token: 0x04004884 RID: 18564
		public Action<TreasureSpotTokenChangedData> OnTreasureSpotTokenChanged;

		// Token: 0x04004885 RID: 18565
		public Action<FusionFactionRepRecordData> OnFactionRepChanged;

		// Token: 0x04004886 RID: 18566
		public Action<FusionArmoryDataChanged> OnArmoryChanged;

		// Token: 0x04004887 RID: 18567
		public Action<FusionCharacterXPChangedData> OnXPChanged;

		// Token: 0x04004888 RID: 18568
		public Action<TitlesChangedData> OnTitleChanged;

		// Token: 0x04004889 RID: 18569
		public Action<QuestChangedData> OnQuestChanged;

		// Token: 0x0400488A RID: 18570
		public Action<StaminaChangedData> OnStaminaChanged;
	}
}
