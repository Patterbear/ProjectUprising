using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004BE RID: 1214
	public class PrizesAPI
	{
		// Token: 0x06001E94 RID: 7828 RVA: 0x000802B4 File Offset: 0x0007E4B4
		public PrizesAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x000802CC File Offset: 0x0007E4CC
		public void ClaimPrize(Prize prize, int expiringSoon, Action<string, List<Prize>> cb)
		{
			Request request = this.EndPoint.Post("/prizes/claim");
			request.AddData("api", PrizesAPI.PrizesAPIVersion);
			request.AddData("id", prize.Id);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					this.OnPrizesClaimed(response.hashtable, expiringSoon, delegate(string err, List<Prize> claimed)
					{
						cb(err, claimed);
					});
				}
				else
				{
					cb(response.localizedError, new List<Prize>());
				}
			});
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x00080344 File Offset: 0x0007E544
		public void ClaimBox(PrizeBox box, int expiringSoon, Action<string, List<Prize>> cb)
		{
			Request request = this.EndPoint.Post("/prizes/claimbox/" + box.Id);
			request.AddData("api", PrizesAPI.PrizesAPIVersion);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					this.OnPrizesClaimed(response.hashtable, expiringSoon, delegate(string err, List<Prize> claimed)
					{
						cb(err, claimed);
					});
				}
				else
				{
					cb(response.localizedError, new List<Prize>());
				}
			});
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x000803B8 File Offset: 0x0007E5B8
		public void ClaimAll(int expiringSoon, Action<string, List<Prize>> cb)
		{
			Request request = this.EndPoint.Post("/prizes/claimall");
			request.AddData("api", PrizesAPI.PrizesAPIVersion);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					this.OnPrizesClaimed(response.hashtable, expiringSoon, delegate(string err, List<Prize> claimed)
					{
						cb(err, claimed);
					});
				}
				else
				{
					cb(response.localizedError, new List<Prize>());
				}
			});
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x00080420 File Offset: 0x0007E620
		public void ClaimSome(List<string> prizeIds, List<string> boxIds, int expiringSoon, Action<string, List<Prize>> cb)
		{
			Request request = this.EndPoint.Post("/prizes/claimsome");
			request.AddData("api", PrizesAPI.PrizesAPIVersion);
			request.AddData("prizes", prizeIds);
			request.AddData("boxes", boxIds);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					this.OnPrizesClaimed(response.hashtable, expiringSoon, delegate(string err, List<Prize> claimed)
					{
						cb(err, claimed);
					});
				}
				else
				{
					cb(response.localizedError, new List<Prize>());
				}
			});
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x000804A0 File Offset: 0x0007E6A0
		private void OnPrizesClaimed(Hashtable data, int expiringSoon, Action<string, List<Prize>> cb)
		{
			List<Prize> list = null;
			if (data != null)
			{
				list = Dot.List<Prize, int>("claimed", data, expiringSoon, null, false);
			}
			if (list == null)
			{
				list = new List<Prize>();
			}
			cb(null, list);
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x000804D8 File Offset: 0x0007E6D8
		public void OnPrizesData(Hashtable data, Action<string, int, List<Prize>, List<PrizeBox>> cb)
		{
			string obj = null;
			int num = Dot.Integer("soon", data, 86400);
			List<Prize> obj2 = Dot.List<Prize, int>("prizes", data, num, new List<Prize>(), false);
			List<PrizeBox> obj3 = Dot.List<PrizeBox, int>("boxes", data, num, new List<PrizeBox>(), false);
			cb(obj, num, obj2, obj3);
		}

		// Token: 0x04001407 RID: 5127
		public const int ExpiringSoonDefault = 86400;

		// Token: 0x04001408 RID: 5128
		public static readonly int PrizesAPIVersion = 3;

		// Token: 0x04001409 RID: 5129
		private EndPoint EndPoint;
	}
}
