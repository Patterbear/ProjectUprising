using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200055A RID: 1370
	public class LoginRewardsTileClaim
	{
		// Token: 0x0600249E RID: 9374 RVA: 0x00096FBC File Offset: 0x000951BC
		public LoginRewardsTileClaim(Hashtable data = null)
		{
			this.X = 0;
			this.Y = 0;
			this.Prizes = new List<RedeemerItem>();
			if (data != null)
			{
				this.X = Dot.Integer("x", data, 0);
				this.Y = Dot.Integer("y", data, 0);
				ArrayList arrayList = Dot.Array("prizes", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = obj as Hashtable;
						if (hashtable != null)
						{
							this.Prizes.Add(new RedeemerItem(hashtable));
						}
					}
				}
			}
		}

		// Token: 0x0600249F RID: 9375 RVA: 0x00097098 File Offset: 0x00095298
		public bool IsValid(LoginRewardsBoard board)
		{
			return this.X >= 0 && this.X < board.MaxRows && this.Y >= 0 && this.Y < board.MaxColumns;
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x000970E0 File Offset: 0x000952E0
		public override string ToString()
		{
			return string.Format("({0},{1})", this.X, this.Y);
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x060024A1 RID: 9377 RVA: 0x00097110 File Offset: 0x00095310
		// (set) Token: 0x060024A2 RID: 9378 RVA: 0x00097118 File Offset: 0x00095318
		public int X { get; private set; }

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x060024A3 RID: 9379 RVA: 0x00097124 File Offset: 0x00095324
		// (set) Token: 0x060024A4 RID: 9380 RVA: 0x0009712C File Offset: 0x0009532C
		public int Y { get; private set; }

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x060024A5 RID: 9381 RVA: 0x00097138 File Offset: 0x00095338
		// (set) Token: 0x060024A6 RID: 9382 RVA: 0x00097140 File Offset: 0x00095340
		public List<RedeemerItem> Prizes { get; private set; }
	}
}
