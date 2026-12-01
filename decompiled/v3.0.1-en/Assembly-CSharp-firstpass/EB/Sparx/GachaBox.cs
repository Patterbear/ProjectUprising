using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200048D RID: 1165
	public class GachaBox
	{
		// Token: 0x06001C8F RID: 7311 RVA: 0x00079AD0 File Offset: 0x00077CD0
		public GachaBox(GachaSet set, int index, Hashtable data = null)
		{
			this.Set = ((set == null) ? new GachaSet("null", 0, null) : set);
			this.Index = index;
			this.SortKey = index;
			this.CDN = string.Empty;
			this.Name = string.Empty;
			this.Group = string.Empty;
			this.PickSet = string.Empty;
			this.Version = string.Empty;
			this.Description = string.Empty;
			this.Token = string.Empty;
			this.VisibleIfCantBuy = true;
			this.EndTime = -1;
			this.FreeTime = -1;
			this.Multiplier = 0;
			this.MultiplierText = string.Empty;
			this.SoftCurrency = null;
			this.HardCurrency = null;
			this.Tokens = null;
			this._possiblePrizeCategories = null;
			this._possiblePrizes = null;
			this._boxFeaturedPrizes = null;
			this._carouselFeaturedPrizesCategories = null;
			this._carouselFeaturedPrizes = null;
			this._carouselFeaturedPrizesCombined = null;
			this.FeaturedPrizes = null;
			this.BannerText = string.Empty;
			this.BannerColor = Color.white;
			this.Tint = Color.white;
			this.DisplayName = string.Empty;
			this.FragmentName = string.Empty;
			this.BackgroundOnCDN = false;
			this.BackgroundImage = string.Empty;
			this.OpenOnCDN = false;
			this.OpenImage = string.Empty;
			this.ClosedOnCDN = false;
			this.ClosedImage = string.Empty;
			this.TokenImageOnCDN = false;
			this.TokenImage = string.Empty;
			this.WarningTime = -1;
			this.CriticalTime = -1;
			this.CarouselEnabled = true;
			this.CarouselCount = -1;
			this.CarouselFeaturedRatio = 0f;
			this.CarouselFeaturedDisplayChance = 1f;
			this.PresentationSequence = string.Empty;
			this.MinItems = -1;
			this.MaxItems = -1;
			this._data = data;
			if (data != null)
			{
				this.SortKey = Dot.Integer("sort", data, this.SortKey);
				this.CDN = Dot.String("cdn", data, string.Empty);
				this.Name = Dot.Loc("name", data, string.Empty);
				this.Group = Dot.String("group", data, string.Empty);
				this.PickSet = Dot.String("set", data, string.Empty);
				this.Version = Dot.String("version", data, string.Empty);
				this.Description = Dot.Loc("desc", data, string.Empty);
				this.Token = Dot.String("token", data, string.Empty);
				this.VisibleIfCantBuy = Dot.Bool("vinb", data, false);
				this.EndTime = Dot.Integer("end", data, -1);
				this.FreeTime = Dot.Integer("free", data, -1);
				this.Multiplier = Dot.Integer("multiplier", data, 0);
				this.MultiplierText = Dot.String("multtxt", data, string.Empty);
				this.SoftCurrency = new GachaBoxSpendInfo(Dot.Object("sc", data, null));
				this.HardCurrency = new GachaBoxSpendInfo(Dot.Object("hc", data, null));
				this.Tokens = new GachaBoxSpendInfo(Dot.Object("tokenc", data, null));
				this._possiblePrizeCategories = Dot.StringList("ppl", data, null);
				this._boxFeaturedPrizes = Dot.List<RedeemerItem>("boxfitems", data, null, false);
				this._carouselFeaturedPrizesCategories = Dot.StringList("cfpl", data, null);
				this._carouselFeaturedPrizes = Dot.List<RedeemerItem>("featured", data, null, false);
				this.FeaturedPrizes = Hub.Instance.RedeemerManager.CreateOrFind("featured", data, null);
				this.BannerText = Dot.Loc("banner", data, string.Empty);
				this.BannerColor = Dot.Colour("bannercolor", data, Color.white);
				this.Tint = Dot.Colour("tint", data, Color.white);
				this.DisplayName = Dot.Loc("displayname", data, string.Empty);
				this.FragmentName = Dot.Loc("fragmentname", data, string.Empty);
				this.BackgroundOnCDN = Dot.Bool("bgs3", data, false);
				this.BackgroundImage = Dot.Loc("bg", data, string.Empty);
				if (this.BackgroundOnCDN)
				{
					this.BackgroundImage = Uri.Combine(this.CDN, this.BackgroundImage);
				}
				this.OpenOnCDN = Dot.Bool("opens3", data, false);
				this.OpenImage = Dot.Loc("openimg", data, string.Empty);
				if (this.OpenOnCDN)
				{
					this.OpenImage = Uri.Combine(this.CDN, this.OpenImage);
				}
				this.ClosedOnCDN = Dot.Bool("closeds3", data, false);
				this.ClosedImage = Dot.Loc("closedimg", data, string.Empty);
				if (this.ClosedOnCDN)
				{
					this.ClosedImage = Uri.Combine(this.CDN, this.ClosedImage);
				}
				this.TokenImageOnCDN = Dot.Bool("tokenimgs3", data, false);
				this.TokenImage = Dot.Loc("tokenimg", data, string.Empty);
				if (this.TokenImageOnCDN)
				{
					this.TokenImage = Uri.Combine(this.CDN, this.TokenImage);
				}
				this.TokenModel = Dot.Loc("tokenmdl", data, string.Empty);
				this.TokenParticleEffect = Dot.Loc("tokenpe", data, string.Empty);
				this.FragmentImageOnCDN = Dot.Bool("fragmentimgs3", data, false);
				this.FragmentImage = Dot.Loc("fragmentimg", data, string.Empty);
				if (this.FragmentImageOnCDN)
				{
					this.FragmentImage = Uri.Combine(this.CDN, this.FragmentImage);
				}
				this.FragmentMaterial = Dot.Loc("fragmentmat", data, string.Empty);
				this.WarningTime = Dot.Integer("warningtime", data, -1);
				this.CriticalTime = Dot.Integer("criticaltime", data, -1);
				this.CarouselEnabled = Dot.Bool("caren", data, this.CarouselEnabled);
				this.CarouselCount = Dot.Integer("carcount", data, this.CarouselCount);
				this.CarouselFeaturedRatio = Dot.Single("carfratio", data, this.CarouselFeaturedRatio);
				this.CarouselFeaturedDisplayChance = Dot.Single("carfchance", data, this.CarouselFeaturedDisplayChance);
				this.PresentationSequence = Dot.String("pseq", data, this.PresentationSequence);
				this.MinItems = Dot.Integer("minitems", data, -1);
				this.MaxItems = Dot.Integer("maxitems", data, -1);
			}
			if (string.IsNullOrEmpty(this.PickSet))
			{
				this.PickSet = this.Set.Name;
			}
			if (string.IsNullOrEmpty(this.Version))
			{
				this.Version = this.Set.Version;
			}
			if (string.IsNullOrEmpty(this.Group))
			{
				this.Group = this.Set.Group;
			}
			if (this.SoftCurrency == null)
			{
				this.SoftCurrency = new GachaBoxSpendInfo(null);
			}
			if (this.HardCurrency == null)
			{
				this.HardCurrency = new GachaBoxSpendInfo(null);
			}
			if (this.Tokens == null)
			{
				this.Tokens = new GachaBoxSpendInfo(null);
			}
			if (this.FeaturedPrizes == null)
			{
				this.FeaturedPrizes = new List<RedeemerItem>();
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06001C90 RID: 7312 RVA: 0x0007A1F8 File Offset: 0x000783F8
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name) && (this.SoftCurrency.Cost != 0 || this.HardCurrency.Cost != 0 || this.Tokens.Cost != 0);
			}
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x0007A24C File Offset: 0x0007844C
		public override string ToString()
		{
			string text = string.Empty;
			text = text + "\t\t\t\tName:" + this.Name + "\n";
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tIsValid:",
				this.IsValid,
				"\n"
			});
			text = text + "\t\t\t\t\tGroup:" + this.Group + "\n";
			text = text + "\t\t\t\t\tSet:" + this.PickSet + "\n";
			text = text + "\t\t\t\t\tVersion:" + this.Version + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tIndex:",
				this.Index,
				"\n"
			});
			text = text + "\t\t\t\t\tDescription:" + this.Description + "\n";
			text = text + "\t\t\t\t\tToken:" + this.Token + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tVisibleIfCantBuy:",
				this.VisibleIfCantBuy,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tEndTime:",
				this.EndTime,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tFree:",
				this.FreeState,
				"(",
				this.FreeTime,
				")\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tMultiplier:",
				this.Multiplier,
				"\n"
			});
			text = text + "\t\t\t\t\tMultiplierText:" + this.MultiplierText + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tSoftCurrency:",
				this.SoftCurrency,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tHardCurrency:",
				this.HardCurrency,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tTokens:",
				this.Tokens,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tPossiblePrizes:",
				this.PossiblePrizes.Count,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tBoxFeaturedPrizes:",
				this.BoxFeaturedPrizes.Count,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tCarouselFeaturedPrizes:",
				this.CarouselFeaturedPrizes.Count,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tFeaturedPrizes:",
				this.FeaturedPrizes.Count,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tBanner:",
				this.Banner,
				"\n"
			});
			text = text + "\t\t\t\t\tBannerText:" + this.BannerText + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tBannerColor:",
				this.BannerColor,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tTint:",
				this.Tint,
				"\n"
			});
			text = text + "\t\t\t\t\tDisplayName:" + this.DisplayName + "\n";
			text = text + "\t\t\t\t\tFragmentName:" + this.FragmentName + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tBackgroundOnCDN:",
				this.BackgroundOnCDN,
				"\n"
			});
			text = text + "\t\t\t\t\tBackgroundImage:" + this.BackgroundImage + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tOpenOnCDN:",
				this.OpenOnCDN,
				"\n"
			});
			text = text + "\t\t\t\t\tOpenImage:" + this.OpenImage + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tClosedOnCDN:",
				this.ClosedOnCDN,
				"\n"
			});
			text = text + "\t\t\t\t\tClosedImage:" + this.ClosedImage + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tTokenImageOnCDN:",
				this.TokenImageOnCDN,
				"\n"
			});
			text = text + "\t\t\t\t\tTokenImage:" + this.TokenImage + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tWarningTime:",
				this.WarningTime,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tCriticalTime:",
				this.CriticalTime,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tCarouselEnabled:",
				this.CarouselEnabled,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tCarouselCount:",
				this.CarouselCount,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tCarouselFeaturedRatio:",
				this.CarouselFeaturedRatio,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tCarouselFeaturedDisplayChance:",
				this.CarouselFeaturedDisplayChance,
				"\n"
			});
			text = text + "\t\t\t\t\tPresentationSequence:" + this.PresentationSequence + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tMinItems: ",
				this.MinItems,
				"\n"
			});
			text2 = text;
			return string.Concat(new object[]
			{
				text2,
				"\t\t\t\t\tMaxItems: ",
				this.MaxItems,
				"\n"
			});
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06001C92 RID: 7314 RVA: 0x0007A914 File Offset: 0x00078B14
		// (set) Token: 0x06001C93 RID: 7315 RVA: 0x0007A91C File Offset: 0x00078B1C
		public GachaSet Set { get; private set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06001C94 RID: 7316 RVA: 0x0007A928 File Offset: 0x00078B28
		// (set) Token: 0x06001C95 RID: 7317 RVA: 0x0007A930 File Offset: 0x00078B30
		public int Index { get; private set; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06001C96 RID: 7318 RVA: 0x0007A93C File Offset: 0x00078B3C
		// (set) Token: 0x06001C97 RID: 7319 RVA: 0x0007A944 File Offset: 0x00078B44
		public int SortKey { get; set; }

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06001C98 RID: 7320 RVA: 0x0007A950 File Offset: 0x00078B50
		// (set) Token: 0x06001C99 RID: 7321 RVA: 0x0007A958 File Offset: 0x00078B58
		public string CDN { get; private set; }

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06001C9A RID: 7322 RVA: 0x0007A964 File Offset: 0x00078B64
		// (set) Token: 0x06001C9B RID: 7323 RVA: 0x0007A96C File Offset: 0x00078B6C
		public string Name { get; private set; }

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06001C9C RID: 7324 RVA: 0x0007A978 File Offset: 0x00078B78
		// (set) Token: 0x06001C9D RID: 7325 RVA: 0x0007A980 File Offset: 0x00078B80
		public string Group { get; private set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06001C9E RID: 7326 RVA: 0x0007A98C File Offset: 0x00078B8C
		// (set) Token: 0x06001C9F RID: 7327 RVA: 0x0007A994 File Offset: 0x00078B94
		public string PickSet { get; private set; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x0007A9A0 File Offset: 0x00078BA0
		// (set) Token: 0x06001CA1 RID: 7329 RVA: 0x0007A9A8 File Offset: 0x00078BA8
		public string Version { get; private set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x0007A9B4 File Offset: 0x00078BB4
		// (set) Token: 0x06001CA3 RID: 7331 RVA: 0x0007A9BC File Offset: 0x00078BBC
		public string Description { get; private set; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x0007A9C8 File Offset: 0x00078BC8
		// (set) Token: 0x06001CA5 RID: 7333 RVA: 0x0007A9D0 File Offset: 0x00078BD0
		public string Token { get; private set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06001CA6 RID: 7334 RVA: 0x0007A9DC File Offset: 0x00078BDC
		// (set) Token: 0x06001CA7 RID: 7335 RVA: 0x0007A9E4 File Offset: 0x00078BE4
		public bool VisibleIfCantBuy { get; private set; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06001CA8 RID: 7336 RVA: 0x0007A9F0 File Offset: 0x00078BF0
		// (set) Token: 0x06001CA9 RID: 7337 RVA: 0x0007A9F8 File Offset: 0x00078BF8
		public int EndTime { get; private set; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06001CAA RID: 7338 RVA: 0x0007AA04 File Offset: 0x00078C04
		// (set) Token: 0x06001CAB RID: 7339 RVA: 0x0007AA0C File Offset: 0x00078C0C
		public int FreeTime { get; set; }

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06001CAC RID: 7340 RVA: 0x0007AA18 File Offset: 0x00078C18
		public GachaBox.Free FreeState
		{
			get
			{
				GachaBox.Free result = GachaBox.Free.NoFree;
				if (this.FreeTime == 0 || (this.FreeTime > 0 && Time.Now > this.FreeTime))
				{
					result = GachaBox.Free.Claimable;
				}
				else if (this.FreeTime > 0)
				{
					result = GachaBox.Free.Wait;
				}
				return result;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06001CAD RID: 7341 RVA: 0x0007AA64 File Offset: 0x00078C64
		public bool IsFreeBox
		{
			get
			{
				GachaBox.Free freeState = this.FreeState;
				return freeState == GachaBox.Free.Claimable || freeState == GachaBox.Free.Wait;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001CAE RID: 7342 RVA: 0x0007AA90 File Offset: 0x00078C90
		public int FreeSecondsRemaining
		{
			get
			{
				int result = -1;
				if (this.FreeTime > 0)
				{
					result = this.FreeTime - Time.Now;
				}
				return result;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001CAF RID: 7343 RVA: 0x0007AABC File Offset: 0x00078CBC
		// (set) Token: 0x06001CB0 RID: 7344 RVA: 0x0007AAC4 File Offset: 0x00078CC4
		public int Multiplier { get; private set; }

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001CB1 RID: 7345 RVA: 0x0007AAD0 File Offset: 0x00078CD0
		// (set) Token: 0x06001CB2 RID: 7346 RVA: 0x0007AAD8 File Offset: 0x00078CD8
		public string MultiplierText { get; private set; }

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001CB3 RID: 7347 RVA: 0x0007AAE4 File Offset: 0x00078CE4
		// (set) Token: 0x06001CB4 RID: 7348 RVA: 0x0007AAEC File Offset: 0x00078CEC
		public GachaBoxSpendInfo SoftCurrency { get; private set; }

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001CB5 RID: 7349 RVA: 0x0007AAF8 File Offset: 0x00078CF8
		// (set) Token: 0x06001CB6 RID: 7350 RVA: 0x0007AB00 File Offset: 0x00078D00
		public GachaBoxSpendInfo HardCurrency { get; private set; }

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001CB7 RID: 7351 RVA: 0x0007AB0C File Offset: 0x00078D0C
		// (set) Token: 0x06001CB8 RID: 7352 RVA: 0x0007AB14 File Offset: 0x00078D14
		public GachaBoxSpendInfo Tokens { get; private set; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x0007AB20 File Offset: 0x00078D20
		public List<RedeemerItem> PossiblePrizes
		{
			get
			{
				if (this._possiblePrizes != null)
				{
					return this._possiblePrizes;
				}
				this._possiblePrizes = new List<RedeemerItem>();
				if (this._possiblePrizeCategories != null)
				{
					for (int i = 0; i < this._possiblePrizeCategories.Count; i++)
					{
						string name = this._possiblePrizeCategories[i];
						GachaCategory gachaCategory = Hub.Instance.GachaManager.GetGachaCategory(name);
						if (gachaCategory != null)
						{
							this._possiblePrizes.AddRange(gachaCategory.Items);
						}
					}
				}
				return this._possiblePrizes;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001CBA RID: 7354 RVA: 0x0007ABAC File Offset: 0x00078DAC
		public List<RedeemerItem> BoxFeaturedPrizes
		{
			get
			{
				if (this._boxFeaturedPrizes == null || this._boxFeaturedPrizes.Count == 0)
				{
					return this.CarouselFeaturedPrizes;
				}
				return this._boxFeaturedPrizes;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001CBB RID: 7355 RVA: 0x0007ABE4 File Offset: 0x00078DE4
		public List<RedeemerItem> CarouselFeaturedPrizes
		{
			get
			{
				if (this._carouselFeaturedPrizesCombined != null)
				{
					return this._carouselFeaturedPrizesCombined;
				}
				this._carouselFeaturedPrizesCombined = new List<RedeemerItem>();
				this._carouselFeaturedPrizesCombined.AddRange(this._carouselFeaturedPrizes);
				if (this._carouselFeaturedPrizesCategories != null)
				{
					for (int i = 0; i < this._carouselFeaturedPrizesCategories.Count; i++)
					{
						string name = this._carouselFeaturedPrizesCategories[i];
						GachaCategory gachaCategory = Hub.Instance.GachaManager.GetGachaCategory(name);
						if (gachaCategory != null)
						{
							bool flag = false;
							for (int j = 0; j < gachaCategory.Items.Count; j++)
							{
								for (int k = 0; k < this._carouselFeaturedPrizesCombined.Count; k++)
								{
									if (this._carouselFeaturedPrizesCombined[k].IsSameItem(gachaCategory.Items[j]))
									{
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									this._carouselFeaturedPrizesCombined.Add(gachaCategory.Items[j]);
								}
							}
						}
					}
				}
				return this._carouselFeaturedPrizesCombined;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001CBC RID: 7356 RVA: 0x0007ACFC File Offset: 0x00078EFC
		// (set) Token: 0x06001CBD RID: 7357 RVA: 0x0007AD04 File Offset: 0x00078F04
		public List<RedeemerItem> FeaturedPrizes { get; private set; }

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06001CBE RID: 7358 RVA: 0x0007AD10 File Offset: 0x00078F10
		public bool Banner
		{
			get
			{
				return !string.IsNullOrEmpty(this.BannerText);
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06001CBF RID: 7359 RVA: 0x0007AD20 File Offset: 0x00078F20
		// (set) Token: 0x06001CC0 RID: 7360 RVA: 0x0007AD28 File Offset: 0x00078F28
		public string BannerText { get; private set; }

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06001CC1 RID: 7361 RVA: 0x0007AD34 File Offset: 0x00078F34
		// (set) Token: 0x06001CC2 RID: 7362 RVA: 0x0007AD3C File Offset: 0x00078F3C
		public Color BannerColor { get; private set; }

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001CC3 RID: 7363 RVA: 0x0007AD48 File Offset: 0x00078F48
		// (set) Token: 0x06001CC4 RID: 7364 RVA: 0x0007AD50 File Offset: 0x00078F50
		public Color Tint { get; private set; }

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001CC5 RID: 7365 RVA: 0x0007AD5C File Offset: 0x00078F5C
		// (set) Token: 0x06001CC6 RID: 7366 RVA: 0x0007AD64 File Offset: 0x00078F64
		public string DisplayName { get; private set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001CC7 RID: 7367 RVA: 0x0007AD70 File Offset: 0x00078F70
		// (set) Token: 0x06001CC8 RID: 7368 RVA: 0x0007AD78 File Offset: 0x00078F78
		public string FragmentName { get; private set; }

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x0007AD84 File Offset: 0x00078F84
		// (set) Token: 0x06001CCA RID: 7370 RVA: 0x0007AD8C File Offset: 0x00078F8C
		public bool BackgroundOnCDN { get; private set; }

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06001CCB RID: 7371 RVA: 0x0007AD98 File Offset: 0x00078F98
		// (set) Token: 0x06001CCC RID: 7372 RVA: 0x0007ADA0 File Offset: 0x00078FA0
		public string BackgroundImage { get; private set; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06001CCD RID: 7373 RVA: 0x0007ADAC File Offset: 0x00078FAC
		// (set) Token: 0x06001CCE RID: 7374 RVA: 0x0007ADB4 File Offset: 0x00078FB4
		public bool OpenOnCDN { get; private set; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001CCF RID: 7375 RVA: 0x0007ADC0 File Offset: 0x00078FC0
		// (set) Token: 0x06001CD0 RID: 7376 RVA: 0x0007ADC8 File Offset: 0x00078FC8
		public string OpenImage { get; private set; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001CD1 RID: 7377 RVA: 0x0007ADD4 File Offset: 0x00078FD4
		// (set) Token: 0x06001CD2 RID: 7378 RVA: 0x0007ADDC File Offset: 0x00078FDC
		public bool ClosedOnCDN { get; private set; }

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001CD3 RID: 7379 RVA: 0x0007ADE8 File Offset: 0x00078FE8
		// (set) Token: 0x06001CD4 RID: 7380 RVA: 0x0007ADF0 File Offset: 0x00078FF0
		public string ClosedImage { get; private set; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x0007ADFC File Offset: 0x00078FFC
		// (set) Token: 0x06001CD6 RID: 7382 RVA: 0x0007AE04 File Offset: 0x00079004
		public bool TokenImageOnCDN { get; private set; }

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x0007AE10 File Offset: 0x00079010
		// (set) Token: 0x06001CD8 RID: 7384 RVA: 0x0007AE18 File Offset: 0x00079018
		public string TokenImage { get; private set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x0007AE24 File Offset: 0x00079024
		// (set) Token: 0x06001CDA RID: 7386 RVA: 0x0007AE2C File Offset: 0x0007902C
		public string TokenModel { get; private set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06001CDB RID: 7387 RVA: 0x0007AE38 File Offset: 0x00079038
		// (set) Token: 0x06001CDC RID: 7388 RVA: 0x0007AE40 File Offset: 0x00079040
		public string TokenParticleEffect { get; private set; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06001CDD RID: 7389 RVA: 0x0007AE4C File Offset: 0x0007904C
		// (set) Token: 0x06001CDE RID: 7390 RVA: 0x0007AE54 File Offset: 0x00079054
		public bool FragmentImageOnCDN { get; private set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06001CDF RID: 7391 RVA: 0x0007AE60 File Offset: 0x00079060
		// (set) Token: 0x06001CE0 RID: 7392 RVA: 0x0007AE68 File Offset: 0x00079068
		public string FragmentImage { get; private set; }

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06001CE1 RID: 7393 RVA: 0x0007AE74 File Offset: 0x00079074
		// (set) Token: 0x06001CE2 RID: 7394 RVA: 0x0007AE7C File Offset: 0x0007907C
		public string FragmentMaterial { get; private set; }

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001CE3 RID: 7395 RVA: 0x0007AE88 File Offset: 0x00079088
		// (set) Token: 0x06001CE4 RID: 7396 RVA: 0x0007AE90 File Offset: 0x00079090
		public int WarningTime { get; private set; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x0007AE9C File Offset: 0x0007909C
		// (set) Token: 0x06001CE6 RID: 7398 RVA: 0x0007AEA4 File Offset: 0x000790A4
		public int CriticalTime { get; private set; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x0007AEB0 File Offset: 0x000790B0
		// (set) Token: 0x06001CE8 RID: 7400 RVA: 0x0007AEB8 File Offset: 0x000790B8
		public bool CarouselEnabled { get; private set; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x0007AEC4 File Offset: 0x000790C4
		// (set) Token: 0x06001CEA RID: 7402 RVA: 0x0007AECC File Offset: 0x000790CC
		public int CarouselCount { get; private set; }

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x0007AED8 File Offset: 0x000790D8
		// (set) Token: 0x06001CEC RID: 7404 RVA: 0x0007AEE0 File Offset: 0x000790E0
		public float CarouselFeaturedRatio { get; private set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x0007AEEC File Offset: 0x000790EC
		// (set) Token: 0x06001CEE RID: 7406 RVA: 0x0007AEF4 File Offset: 0x000790F4
		public float CarouselFeaturedDisplayChance { get; private set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x0007AF00 File Offset: 0x00079100
		// (set) Token: 0x06001CF0 RID: 7408 RVA: 0x0007AF08 File Offset: 0x00079108
		public string PresentationSequence { get; private set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001CF1 RID: 7409 RVA: 0x0007AF14 File Offset: 0x00079114
		// (set) Token: 0x06001CF2 RID: 7410 RVA: 0x0007AF1C File Offset: 0x0007911C
		public int MinItems { get; private set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001CF3 RID: 7411 RVA: 0x0007AF28 File Offset: 0x00079128
		// (set) Token: 0x06001CF4 RID: 7412 RVA: 0x0007AF30 File Offset: 0x00079130
		public int MaxItems { get; private set; }

		// Token: 0x06001CF5 RID: 7413 RVA: 0x0007AF3C File Offset: 0x0007913C
		public T GetGameSpecificData<T>() where T : new()
		{
			return (T)((object)Activator.CreateInstance(typeof(T), new object[]
			{
				this._data
			}));
		}

		// Token: 0x04001322 RID: 4898
		private List<RedeemerItem> _possiblePrizes;

		// Token: 0x04001323 RID: 4899
		private List<string> _possiblePrizeCategories;

		// Token: 0x04001324 RID: 4900
		private List<RedeemerItem> _boxFeaturedPrizes;

		// Token: 0x04001325 RID: 4901
		private List<string> _carouselFeaturedPrizesCategories;

		// Token: 0x04001326 RID: 4902
		private List<RedeemerItem> _carouselFeaturedPrizes;

		// Token: 0x04001327 RID: 4903
		private List<RedeemerItem> _carouselFeaturedPrizesCombined;

		// Token: 0x04001328 RID: 4904
		private Hashtable _data;

		// Token: 0x0200048E RID: 1166
		public enum Free
		{
			// Token: 0x04001358 RID: 4952
			NoFree,
			// Token: 0x04001359 RID: 4953
			Claimable,
			// Token: 0x0400135A RID: 4954
			Wait
		}
	}
}
