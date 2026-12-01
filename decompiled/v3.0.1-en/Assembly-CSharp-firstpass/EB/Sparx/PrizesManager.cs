using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200058C RID: 1420
	public class PrizesManager : AutoRefreshingManager
	{
		// Token: 0x060026C5 RID: 9925 RVA: 0x0009E7B4 File Offset: 0x0009C9B4
		public PrizesManager() : base("prizes", PrizesAPI.PrizesAPIVersion)
		{
			this.Error = string.Empty;
			this.ExpiringSoon = 86400;
			this.Prizes = new List<Prize>();
			this.Boxes = new List<PrizeBox>();
		}

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x060026C6 RID: 9926 RVA: 0x0009E800 File Offset: 0x0009CA00
		// (remove) Token: 0x060026C7 RID: 9927 RVA: 0x0009E81C File Offset: 0x0009CA1C
		public event Action<List<PrizeClaimUpdate>> BoxesClaimed;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060026C8 RID: 9928 RVA: 0x0009E838 File Offset: 0x0009CA38
		// (remove) Token: 0x060026C9 RID: 9929 RVA: 0x0009E854 File Offset: 0x0009CA54
		public event Action<List<PrizeClaimUpdate>> PrizesClaimed;

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x060026CA RID: 9930 RVA: 0x0009E870 File Offset: 0x0009CA70
		// (set) Token: 0x060026CB RID: 9931 RVA: 0x0009E878 File Offset: 0x0009CA78
		public string Error { get; private set; }

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x060026CC RID: 9932 RVA: 0x0009E884 File Offset: 0x0009CA84
		// (set) Token: 0x060026CD RID: 9933 RVA: 0x0009E88C File Offset: 0x0009CA8C
		public int ExpiringSoon { get; private set; }

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060026CE RID: 9934 RVA: 0x0009E898 File Offset: 0x0009CA98
		// (set) Token: 0x060026CF RID: 9935 RVA: 0x0009E8A0 File Offset: 0x0009CAA0
		public List<Prize> Prizes { get; private set; }

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060026D0 RID: 9936 RVA: 0x0009E8AC File Offset: 0x0009CAAC
		// (set) Token: 0x060026D1 RID: 9937 RVA: 0x0009E8B4 File Offset: 0x0009CAB4
		public List<PrizeBox> Boxes { get; private set; }

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x060026D2 RID: 9938 RVA: 0x0009E8C0 File Offset: 0x0009CAC0
		// (set) Token: 0x060026D3 RID: 9939 RVA: 0x0009E8C8 File Offset: 0x0009CAC8
		public int ClaimAllMax { get; private set; }

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x060026D4 RID: 9940 RVA: 0x0009E8D4 File Offset: 0x0009CAD4
		public int NumPrizesExpiryingSoon
		{
			get
			{
				int num = 0;
				foreach (Prize prize in this.Prizes)
				{
					if (prize.IsExpiringSoon)
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x060026D5 RID: 9941 RVA: 0x0009E948 File Offset: 0x0009CB48
		public int NumBoxesExpiryingSoon
		{
			get
			{
				int num = 0;
				foreach (PrizeBox prizeBox in this.Boxes)
				{
					if (prizeBox.IsExpiringSoon)
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060026D6 RID: 9942 RVA: 0x0009E9BC File Offset: 0x0009CBBC
		public List<PrizeBox> UnclaimedBoxes
		{
			get
			{
				List<PrizeBox> list = new List<PrizeBox>();
				foreach (PrizeBox prizeBox in this.Boxes)
				{
					if (!prizeBox.Claimed)
					{
						list.Add(prizeBox);
					}
				}
				return list;
			}
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x0009EA34 File Offset: 0x0009CC34
		public List<PrizeBox> GetBoxesFromSource(string source, bool unclaimed = true)
		{
			List<PrizeBox> list = new List<PrizeBox>();
			foreach (PrizeBox prizeBox in this.Boxes)
			{
				if (!unclaimed || !prizeBox.Claimed)
				{
					if (prizeBox.Source == source)
					{
						list.Add(prizeBox);
					}
				}
			}
			return list;
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x0009EAC8 File Offset: 0x0009CCC8
		public PrizeBox GetBox(string BoxId)
		{
			foreach (PrizeBox prizeBox in this.Boxes)
			{
				if (prizeBox.Id.Equals(BoxId))
				{
					return prizeBox;
				}
			}
			return null;
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x0009EB44 File Offset: 0x0009CD44
		public void ClaimPrize(string pid, Action<bool> cb)
		{
			Prize prize = this.Prizes.Find((Prize candidate) => candidate.Id == pid);
			if (prize != null)
			{
				this.ClaimPrize(prize, cb);
			}
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x0009EB84 File Offset: 0x0009CD84
		public void ClaimPrize(Prize prize, Action<bool> cb)
		{
			this._api.ClaimPrize(prize, this.ExpiringSoon, delegate(string err, List<Prize> claimed)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(false);
				}
				else
				{
					cb(claimed.Count == 1);
				}
			});
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x0009EBBC File Offset: 0x0009CDBC
		public void ClaimBox(string bid, Action<List<Prize>> cb)
		{
			PrizeBox prizeBox = this.Boxes.Find((PrizeBox candidate) => candidate.Id == bid);
			if (prizeBox != null)
			{
				this.ClaimBox(prizeBox, cb);
			}
			else
			{
				cb(new List<Prize>());
			}
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x0009EC0C File Offset: 0x0009CE0C
		public void ClaimBox(PrizeBox box, Action<List<Prize>> cb)
		{
			this._api.ClaimBox(box, this.ExpiringSoon, delegate(string err, List<Prize> claimed)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(claimed);
				}
				else
				{
					cb(claimed);
				}
			});
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x0009EC44 File Offset: 0x0009CE44
		public void ClaimAll(Action<int> cb)
		{
			this._api.ClaimAll(this.ExpiringSoon, delegate(string err, List<Prize> claimed)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(-1);
				}
				else
				{
					cb(claimed.Count);
				}
			});
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x0009EC7C File Offset: 0x0009CE7C
		public void ClaimSome(List<string> ids, PrizesManager.PrizeClaimType type, Action<int> cb)
		{
			if (ids.Count > this.ClaimAllMax)
			{
				cb(-1);
				return;
			}
			List<string> prizeIds = null;
			List<string> boxIds = null;
			if (type != PrizesManager.PrizeClaimType.PRIZE)
			{
				if (type != PrizesManager.PrizeClaimType.BOX)
				{
					Debug.Log("Unhandled Claim Type", new object[0]);
				}
				else
				{
					boxIds = ids;
				}
			}
			else
			{
				prizeIds = ids;
			}
			this._api.ClaimSome(prizeIds, boxIds, this.ExpiringSoon, delegate(string err, List<Prize> claimed)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(-1);
				}
				else
				{
					cb(claimed.Count);
				}
			});
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x0009ED10 File Offset: 0x0009CF10
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._api = new PrizesAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x0009ED3C File Offset: 0x0009CF3C
		public override void Connect()
		{
			this.ClaimAllMax = Dot.Integer("prize_claimall_max", base.Hub.LoginManager.LoginData, 50);
			base.Connect();
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x0009ED74 File Offset: 0x0009CF74
		public override void Async(string message, object payload)
		{
			base.Async(message, payload);
			string text = message.ToLower();
			if (text != null)
			{
				if (PrizesManager.<>f__switch$map22 == null)
				{
					PrizesManager.<>f__switch$map22 = new Dictionary<string, int>(2)
					{
						{
							"update",
							0
						},
						{
							"add",
							1
						}
					};
				}
				int num;
				if (PrizesManager.<>f__switch$map22.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							Hashtable hashtable = payload as Hashtable;
							if (hashtable != null)
							{
								List<PrizeBox> adds = Dot.List<PrizeBox, int>("badds", hashtable, this.ExpiringSoon, null, false);
								this.OnBoxAdds(adds);
								List<Prize> adds2 = Dot.List<Prize, int>("padds", hashtable, this.ExpiringSoon, null, false);
								this.OnPrizeAdds(adds2);
							}
						}
					}
					else
					{
						Hashtable hashtable2 = payload as Hashtable;
						if (hashtable2 != null)
						{
							List<PrizeClaimUpdate> claims = Dot.List<PrizeClaimUpdate>("bclaims", hashtable2, null, false);
							this.OnBoxClaims(claims);
							List<PrizeClaimUpdate> claims2 = Dot.List<PrizeClaimUpdate>("pclaims", hashtable2, null, false);
							this.OnPrizeClaims(claims2);
						}
					}
				}
			}
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x0009EE80 File Offset: 0x0009D080
		private void OnBoxAdds(List<PrizeBox> adds)
		{
			if (adds != null)
			{
				this.Boxes.AddRange(adds);
			}
		}

		// Token: 0x060026E3 RID: 9955 RVA: 0x0009EE94 File Offset: 0x0009D094
		private void OnPrizeAdds(List<Prize> adds)
		{
			if (adds != null)
			{
				this.Prizes.AddRange(adds);
			}
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x0009EEA8 File Offset: 0x0009D0A8
		private void OnBoxClaims(List<PrizeClaimUpdate> claims)
		{
			if (claims != null)
			{
				List<PrizeClaimUpdate> list = new List<PrizeClaimUpdate>();
				PrizeClaimUpdate claim;
				foreach (PrizeClaimUpdate claim2 in claims)
				{
					claim = claim2;
					PrizeBox prizeBox = this.Boxes.Find((PrizeBox candidate) => candidate.Id == claim.Id);
					if (prizeBox != null)
					{
						prizeBox.ClaimTime = claim.ClaimTime;
						list.Add(claim);
					}
				}
				if (list.Count > 0 && this.BoxesClaimed != null)
				{
					this.BoxesClaimed(list);
				}
			}
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x0009EF78 File Offset: 0x0009D178
		private void OnPrizeClaims(List<PrizeClaimUpdate> claims)
		{
			if (claims != null)
			{
				List<PrizeClaimUpdate> list = new List<PrizeClaimUpdate>();
				PrizeClaimUpdate claim;
				foreach (PrizeClaimUpdate claim2 in claims)
				{
					claim = claim2;
					Prize prize = this.Prizes.Find((Prize candidate) => candidate.Id == claim.Id);
					if (prize != null)
					{
						prize.ClaimTime = claim.ClaimTime;
						list.Add(claim);
					}
				}
				if (list.Count > 0 && this.PrizesClaimed != null)
				{
					this.PrizesClaimed(list);
				}
			}
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x0009F048 File Offset: 0x0009D248
		public override void OnData(Hashtable data, Action<bool> cb)
		{
			this._api.OnPrizesData(data, delegate(string err, int expiryingSoon, List<Prize> prizes, List<PrizeBox> boxes)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this.Error = err;
				}
				else
				{
					this.ExpiringSoon = expiryingSoon;
					this.Prizes = prizes;
					this.Boxes = boxes;
				}
				cb(true);
			});
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x0009F084 File Offset: 0x0009D284
		public override string ToString()
		{
			string text = string.Empty;
			if (this.Prizes.Count > 0)
			{
				text = text + "\n\tPrizes: " + this.Prizes.Count;
				foreach (Prize prize in this.Prizes)
				{
					text = text + "\n\t\t" + prize.ToString();
				}
			}
			text = text + "\n\tBoxes: " + this.Boxes.Count;
			foreach (PrizeBox prizeBox in this.Boxes)
			{
				text = text + "\n\t\t" + prizeBox.ToString();
			}
			return text;
		}

		// Token: 0x040017F8 RID: 6136
		private PrizesAPI _api;

		// Token: 0x0200058D RID: 1421
		public enum PrizeClaimType
		{
			// Token: 0x04001802 RID: 6146
			PRIZE,
			// Token: 0x04001803 RID: 6147
			BOX
		}
	}
}
