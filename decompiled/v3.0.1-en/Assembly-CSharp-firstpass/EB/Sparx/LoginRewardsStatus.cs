using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200055D RID: 1373
	public class LoginRewardsStatus
	{
		// Token: 0x060024B1 RID: 9393 RVA: 0x000972D0 File Offset: 0x000954D0
		public LoginRewardsStatus(Hashtable data = null)
		{
			this.ChasePrizes = new List<RedeemerItem>();
			this.NewlyClaimed = new List<LoginRewardsTileClaim>();
			this.Claimed = new List<LoginRewardsTileClaim>();
			this.IsNew = false;
			this.IsEnabled = false;
			this.IsChasePrizeNewlyClaimed = false;
			this.IsChasePrizeClaimed = false;
			if (data != null)
			{
				this.IsEnabled = true;
				Hashtable data2 = Dot.Object("login", data, null);
				this.Current = new LoginRewardsState(data2);
				this.Old = new LoginRewardsState(Dot.Object("old", data, null));
				this.Offset = new LoginRewardsState(Dot.Object("offset", data, null));
				this.Board = new LoginRewardsBoard(Dot.Object("source", data, null));
				this.IsNew = Dot.Bool("isnew", data, false);
				this.IsChasePrizeNewlyClaimed = Dot.Bool("chasenewlyclaimed", data, false);
				this.IsChasePrizeClaimed = Dot.Bool("chaseclaimed", data, false);
				ArrayList arrayList = Dot.Array("newlyclaimed", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = obj as Hashtable;
						if (hashtable != null)
						{
							LoginRewardsTileClaim loginRewardsTileClaim = new LoginRewardsTileClaim(hashtable);
							if (loginRewardsTileClaim.IsValid(this.Board))
							{
								this.NewlyClaimed.Add(loginRewardsTileClaim);
							}
						}
					}
				}
				ArrayList arrayList2 = Dot.Array("claimed", data, null);
				if (arrayList2 != null)
				{
					foreach (object obj2 in arrayList2)
					{
						Hashtable hashtable2 = obj2 as Hashtable;
						if (hashtable2 != null)
						{
							LoginRewardsTileClaim loginRewardsTileClaim2 = new LoginRewardsTileClaim(hashtable2);
							if (loginRewardsTileClaim2.IsValid(this.Board))
							{
								this.Claimed.Add(loginRewardsTileClaim2);
							}
						}
					}
				}
				ArrayList arrayList3 = Dot.Array("chase", data, null);
				if (arrayList3 != null)
				{
					foreach (object obj3 in arrayList3)
					{
						Hashtable hashtable3 = obj3 as Hashtable;
						if (hashtable3 != null)
						{
							this.ChasePrizes.Add(new RedeemerItem(hashtable3));
						}
					}
				}
			}
			else
			{
				this.Current = new LoginRewardsState(null);
				this.Old = new LoginRewardsState(null);
				this.Offset = new LoginRewardsState(null);
				this.Board = new LoginRewardsBoard(null);
			}
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x000975C4 File Offset: 0x000957C4
		public void SetChasePrizeClaimed()
		{
			this.IsChasePrizeNewlyClaimed = false;
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060024B3 RID: 9395 RVA: 0x000975D0 File Offset: 0x000957D0
		// (set) Token: 0x060024B4 RID: 9396 RVA: 0x000975D8 File Offset: 0x000957D8
		public LoginRewardsState Current { get; private set; }

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060024B5 RID: 9397 RVA: 0x000975E4 File Offset: 0x000957E4
		// (set) Token: 0x060024B6 RID: 9398 RVA: 0x000975EC File Offset: 0x000957EC
		public LoginRewardsState Old { get; private set; }

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060024B7 RID: 9399 RVA: 0x000975F8 File Offset: 0x000957F8
		// (set) Token: 0x060024B8 RID: 9400 RVA: 0x00097600 File Offset: 0x00095800
		public LoginRewardsState Offset { get; private set; }

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x060024B9 RID: 9401 RVA: 0x0009760C File Offset: 0x0009580C
		// (set) Token: 0x060024BA RID: 9402 RVA: 0x00097614 File Offset: 0x00095814
		public List<RedeemerItem> ChasePrizes { get; private set; }

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060024BB RID: 9403 RVA: 0x00097620 File Offset: 0x00095820
		// (set) Token: 0x060024BC RID: 9404 RVA: 0x00097628 File Offset: 0x00095828
		public bool IsChasePrizeNewlyClaimed { get; private set; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060024BD RID: 9405 RVA: 0x00097634 File Offset: 0x00095834
		// (set) Token: 0x060024BE RID: 9406 RVA: 0x0009763C File Offset: 0x0009583C
		public bool IsChasePrizeClaimed { get; private set; }

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060024BF RID: 9407 RVA: 0x00097648 File Offset: 0x00095848
		// (set) Token: 0x060024C0 RID: 9408 RVA: 0x00097650 File Offset: 0x00095850
		public List<LoginRewardsTileClaim> NewlyClaimed { get; private set; }

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060024C1 RID: 9409 RVA: 0x0009765C File Offset: 0x0009585C
		// (set) Token: 0x060024C2 RID: 9410 RVA: 0x00097664 File Offset: 0x00095864
		public List<LoginRewardsTileClaim> Claimed { get; private set; }

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060024C3 RID: 9411 RVA: 0x00097670 File Offset: 0x00095870
		// (set) Token: 0x060024C4 RID: 9412 RVA: 0x00097678 File Offset: 0x00095878
		public LoginRewardsBoard Board { get; private set; }

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060024C5 RID: 9413 RVA: 0x00097684 File Offset: 0x00095884
		// (set) Token: 0x060024C6 RID: 9414 RVA: 0x0009768C File Offset: 0x0009588C
		public bool IsNew { get; private set; }

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060024C7 RID: 9415 RVA: 0x00097698 File Offset: 0x00095898
		// (set) Token: 0x060024C8 RID: 9416 RVA: 0x000976A0 File Offset: 0x000958A0
		public bool IsEnabled { get; private set; }
	}
}
