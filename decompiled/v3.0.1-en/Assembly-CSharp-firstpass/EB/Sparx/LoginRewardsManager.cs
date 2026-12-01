using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200055E RID: 1374
	public class LoginRewardsManager : SubSystem, Updatable
	{
		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x060024CA RID: 9418 RVA: 0x000976C0 File Offset: 0x000958C0
		public LoginRewardsStatus Status
		{
			get
			{
				return this._status;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060024CB RID: 9419 RVA: 0x000976C8 File Offset: 0x000958C8
		public List<LoginRewardsTile> Tiles
		{
			get
			{
				List<LoginRewardsTile> result;
				if (this._status != null && this._status.Board != null)
				{
					result = this._status.Board.Tiles;
				}
				else
				{
					result = new List<LoginRewardsTile>();
				}
				return result;
			}
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x00097710 File Offset: 0x00095910
		public List<LoginRewardsTile> GetTilesForRow(int row)
		{
			List<LoginRewardsTile> list = new List<LoginRewardsTile>();
			if (this._status != null && this._status.Board != null)
			{
				foreach (LoginRewardsTile loginRewardsTile in this._status.Board.Tiles)
				{
					if (loginRewardsTile.X == row)
					{
						list.Add(loginRewardsTile);
					}
				}
			}
			list.Sort((LoginRewardsTile lhs, LoginRewardsTile rhs) => lhs.Y - rhs.Y);
			return list;
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x000977D4 File Offset: 0x000959D4
		public bool IsTileClaimed(int x, int y, out bool isNewlyClaimed)
		{
			bool result = false;
			isNewlyClaimed = false;
			if (this._status != null)
			{
				foreach (LoginRewardsTileClaim loginRewardsTileClaim in this._status.Claimed)
				{
					if (loginRewardsTileClaim.X == x && loginRewardsTileClaim.Y == y)
					{
						result = true;
						foreach (LoginRewardsTileClaim loginRewardsTileClaim2 in this._status.NewlyClaimed)
						{
							if (loginRewardsTileClaim2.X == x && loginRewardsTileClaim2.Y == y)
							{
								isNewlyClaimed = true;
								break;
							}
						}
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x000978E0 File Offset: 0x00095AE0
		public void ClaimPrizes()
		{
			if (this._status != null)
			{
				this._status.NewlyClaimed.Clear();
				this._status.SetChasePrizeClaimed();
			}
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x00097914 File Offset: 0x00095B14
		public void PickReward(int x, int y, Action<string, LoginRewardsTileClaim> onComplete)
		{
			this._api.ClaimReward(x, y, delegate(string error, Hashtable data)
			{
				if (data != null)
				{
					LoginRewardsTileClaim obj = new LoginRewardsTileClaim(Dot.Object("tile", data, null));
					onComplete(null, obj);
				}
				else
				{
					Debug.LogError("Server responded with error to LoginRewards ClaimReward: '{0}'", new object[]
					{
						error
					});
					onComplete(error, null);
				}
			});
		}

		// Token: 0x060024D0 RID: 9424 RVA: 0x00097948 File Offset: 0x00095B48
		public void FetchStatus(Action onFinished = null)
		{
			this._api.FetchLoginRewardsStatus(delegate(string err, Hashtable data)
			{
				this.OnFetch(err, data);
				if (onFinished != null)
				{
					onFinished();
				}
			});
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x00097980 File Offset: 0x00095B80
		private void OnFetch(string err, Hashtable data)
		{
			if (string.IsNullOrEmpty(err))
			{
				this._status = new LoginRewardsStatus(data);
			}
			else
			{
				Debug.LogError("Error Fetching Login Rewards: {0}", new object[]
				{
					err
				});
			}
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x000979C0 File Offset: 0x00095BC0
		public override void Initialize(Config config)
		{
			this._api = new LoginRewardsAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060024D3 RID: 9427 RVA: 0x000979D8 File Offset: 0x00095BD8
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x000979DC File Offset: 0x00095BDC
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("loginrewards", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetch(null, hashtable);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x00097A1C File Offset: 0x00095C1C
		public void Update()
		{
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x00097A20 File Offset: 0x00095C20
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x00097A24 File Offset: 0x00095C24
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (LoginRewardsManager.<>f__switch$map18 == null)
				{
					LoginRewardsManager.<>f__switch$map18 = new Dictionary<string, int>(2)
					{
						{
							"admin-update",
							0
						},
						{
							"sync",
							1
						}
					};
				}
				int num;
				if (LoginRewardsManager.<>f__switch$map18.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							this.FetchStatus(null);
						}
					}
					else
					{
						Hashtable hashtable = payload as Hashtable;
						if (hashtable == null)
						{
							hashtable = (JSON.Parse(payload as string) as Hashtable);
						}
						if (hashtable != null)
						{
							this.OnFetch(null, hashtable);
						}
					}
				}
			}
		}

		// Token: 0x040016F7 RID: 5879
		private LoginRewardsAPI _api;

		// Token: 0x040016F8 RID: 5880
		private LoginRewardsStatus _status = new LoginRewardsStatus(null);
	}
}
