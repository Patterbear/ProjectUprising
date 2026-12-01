using System;
using UnityEngine;

namespace MATSDK
{
	// Token: 0x020006DA RID: 1754
	public class MATAndroid
	{
		// Token: 0x0600315D RID: 12637 RVA: 0x000D3444 File Offset: 0x000D1644
		private MATAndroid()
		{
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x0600315E RID: 12638 RVA: 0x000D344C File Offset: 0x000D164C
		public static MATAndroid Instance
		{
			get
			{
				if (MATAndroid.instance == null)
				{
					MATAndroid.instance = new MATAndroid();
				}
				return MATAndroid.instance;
			}
		}

		// Token: 0x0600315F RID: 12639 RVA: 0x000D3468 File Offset: 0x000D1668
		public void Init(string advertiserId, string conversionKey)
		{
			if (this.ajcMAT == null)
			{
				this.ajcMAT = new AndroidJavaClass("com.mobileapptracker.MobileAppTracker");
				this.ajcUnityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				this.ajcCurrentActivity = this.ajcUnityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
				this.ajcInstance = this.ajcMAT.CallStatic<AndroidJavaObject>("init", new object[]
				{
					this.ajcCurrentActivity,
					advertiserId,
					conversionKey
				});
				this.ajcInstance.Call("setPluginName", new object[]
				{
					"unity"
				});
			}
		}

		// Token: 0x06003160 RID: 12640 RVA: 0x000D3504 File Offset: 0x000D1704
		public void MeasureSession()
		{
			this.ajcInstance.Call("setReferralSources", new object[]
			{
				this.ajcCurrentActivity
			});
			this.ajcInstance.Call("measureSession", new object[0]);
		}

		// Token: 0x06003161 RID: 12641 RVA: 0x000D353C File Offset: 0x000D173C
		public void MeasureEvent(string eventName)
		{
			this.ajcInstance.Call("measureEvent", new object[]
			{
				eventName
			});
		}

		// Token: 0x06003162 RID: 12642 RVA: 0x000D3558 File Offset: 0x000D1758
		public void MeasureEvent(MATEvent matEvent)
		{
			AndroidJavaObject mateventJavaObject = this.GetMATEventJavaObject(matEvent);
			this.ajcInstance.Call("measureEvent", new object[]
			{
				mateventJavaObject
			});
		}

		// Token: 0x06003163 RID: 12643 RVA: 0x000D3588 File Offset: 0x000D1788
		public bool GetIsPayingUser()
		{
			return this.ajcInstance.Call<bool>("getIsPayingUser", new object[0]);
		}

		// Token: 0x06003164 RID: 12644 RVA: 0x000D35A0 File Offset: 0x000D17A0
		public string GetMatId()
		{
			return this.ajcInstance.Call<string>("getMatId", new object[0]);
		}

		// Token: 0x06003165 RID: 12645 RVA: 0x000D35B8 File Offset: 0x000D17B8
		public string GetOpenLogId()
		{
			return this.ajcInstance.Call<string>("getOpenLogId", new object[0]);
		}

		// Token: 0x06003166 RID: 12646 RVA: 0x000D35D0 File Offset: 0x000D17D0
		public void SetAge(int age)
		{
			this.ajcInstance.Call("setAge", new object[]
			{
				age
			});
		}

		// Token: 0x06003167 RID: 12647 RVA: 0x000D35F4 File Offset: 0x000D17F4
		public void SetAllowDuplicates(bool allow)
		{
			this.ajcInstance.Call("setAllowDuplicates", new object[]
			{
				allow
			});
		}

		// Token: 0x06003168 RID: 12648 RVA: 0x000D3618 File Offset: 0x000D1818
		public void SetAndroidId(string androidId)
		{
			this.ajcInstance.Call("setAndroidId", new object[]
			{
				androidId
			});
		}

		// Token: 0x06003169 RID: 12649 RVA: 0x000D3634 File Offset: 0x000D1834
		public void SetAndroidIdMd5(string androidIdMd5)
		{
			this.ajcInstance.Call("setAndroidIdMd5", new object[]
			{
				androidIdMd5
			});
		}

		// Token: 0x0600316A RID: 12650 RVA: 0x000D3650 File Offset: 0x000D1850
		public void SetAndroidIdSha1(string androidIdSha1)
		{
			this.ajcInstance.Call("setAndroidIdSha1", new object[]
			{
				androidIdSha1
			});
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x000D366C File Offset: 0x000D186C
		public void SetAndroidIdSha256(string androidIdSha256)
		{
			this.ajcInstance.Call("setAndroidIdSha256", new object[]
			{
				androidIdSha256
			});
		}

		// Token: 0x0600316C RID: 12652 RVA: 0x000D3688 File Offset: 0x000D1888
		public void SetAppAdTracking(bool adTrackingEnabled)
		{
			this.ajcInstance.Call("setAppAdTrackingEnabled", new object[]
			{
				adTrackingEnabled
			});
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x000D36AC File Offset: 0x000D18AC
		public void SetCurrencyCode(string currencyCode)
		{
			this.ajcInstance.Call("setCurrencyCode", new object[]
			{
				currencyCode
			});
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x000D36C8 File Offset: 0x000D18C8
		public void SetDebugMode(bool debugMode)
		{
			this.ajcInstance.Call("setDebugMode", new object[]
			{
				debugMode
			});
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x000D36EC File Offset: 0x000D18EC
		public void SetDeferredDeeplink(bool enableDeferredDeeplink, int timeoutInMillis)
		{
			this.ajcInstance.Call("setDeferredDeeplink", new object[]
			{
				enableDeferredDeeplink,
				timeoutInMillis
			});
		}

		// Token: 0x06003170 RID: 12656 RVA: 0x000D3724 File Offset: 0x000D1924
		public void SetDeviceId(string deviceId)
		{
			this.ajcInstance.Call("setDeviceId", new object[]
			{
				deviceId
			});
		}

		// Token: 0x06003171 RID: 12657 RVA: 0x000D3740 File Offset: 0x000D1940
		public void SetDelegate(bool enable)
		{
			if (enable)
			{
				AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.matunityutils.MATUnityResponse", new object[0]);
				this.ajcInstance.Call("setMATResponse", new object[]
				{
					androidJavaObject
				});
			}
		}

		// Token: 0x06003172 RID: 12658 RVA: 0x000D3780 File Offset: 0x000D1980
		public void SetEmailCollection(bool collectEmail)
		{
			this.ajcInstance.Call("setEmailCollection", new object[]
			{
				collectEmail
			});
		}

		// Token: 0x06003173 RID: 12659 RVA: 0x000D37A4 File Offset: 0x000D19A4
		public void SetExistingUser(bool isExistingUser)
		{
			this.ajcInstance.Call("setExistingUser", new object[]
			{
				isExistingUser
			});
		}

		// Token: 0x06003174 RID: 12660 RVA: 0x000D37C8 File Offset: 0x000D19C8
		public void SetFacebookEventLogging(bool fbEventLogging, bool limitEventAndDataUsage)
		{
			this.ajcInstance.Call("setFacebookEventLogging", new object[]
			{
				fbEventLogging,
				this.ajcCurrentActivity,
				limitEventAndDataUsage
			});
		}

		// Token: 0x06003175 RID: 12661 RVA: 0x000D37FC File Offset: 0x000D19FC
		public void SetFacebookUserId(string facebookUserId)
		{
			this.ajcInstance.Call("setFacebookUserId", new object[]
			{
				facebookUserId
			});
		}

		// Token: 0x06003176 RID: 12662 RVA: 0x000D3818 File Offset: 0x000D1A18
		public void SetGender(int gender)
		{
			this.ajcInstance.Call("setGender", new object[]
			{
				gender
			});
		}

		// Token: 0x06003177 RID: 12663 RVA: 0x000D383C File Offset: 0x000D1A3C
		public void SetGoogleAdvertisingId(string googleAid, bool isLATEnabled)
		{
			this.ajcInstance.Call("setGoogleAdvertisingId", new object[]
			{
				googleAid,
				isLATEnabled
			});
		}

		// Token: 0x06003178 RID: 12664 RVA: 0x000D3864 File Offset: 0x000D1A64
		public void SetGoogleUserId(string googleUserId)
		{
			this.ajcInstance.Call("setGoogleUserId", new object[]
			{
				googleUserId
			});
		}

		// Token: 0x06003179 RID: 12665 RVA: 0x000D3880 File Offset: 0x000D1A80
		public void SetLocation(double latitude, double longitude, double altitude)
		{
			this.ajcInstance.Call("setLatitude", new object[]
			{
				latitude
			});
			this.ajcInstance.Call("setLongitude", new object[]
			{
				longitude
			});
			this.ajcInstance.Call("setAltitude", new object[]
			{
				altitude
			});
		}

		// Token: 0x0600317A RID: 12666 RVA: 0x000D38EC File Offset: 0x000D1AEC
		public void SetMacAddress(string macAddress)
		{
			this.ajcInstance.Call("setMacAddress", new object[]
			{
				macAddress
			});
		}

		// Token: 0x0600317B RID: 12667 RVA: 0x000D3908 File Offset: 0x000D1B08
		public void SetPackageName(string packageName)
		{
			this.ajcInstance.Call("setPackageName", new object[]
			{
				packageName
			});
		}

		// Token: 0x0600317C RID: 12668 RVA: 0x000D3924 File Offset: 0x000D1B24
		public void SetPhoneNumber(string phoneNumber)
		{
			this.ajcInstance.Call("setPhoneNumber", new object[]
			{
				phoneNumber
			});
		}

		// Token: 0x0600317D RID: 12669 RVA: 0x000D3940 File Offset: 0x000D1B40
		public void SetPayingUser(bool isPayingUser)
		{
			this.ajcInstance.Call("setIsPayingUser", new object[]
			{
				isPayingUser
			});
		}

		// Token: 0x0600317E RID: 12670 RVA: 0x000D3964 File Offset: 0x000D1B64
		public void SetSiteId(string siteId)
		{
			this.ajcInstance.Call("setSiteId", new object[]
			{
				siteId
			});
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x000D3980 File Offset: 0x000D1B80
		public void SetTRUSTeId(string tpid)
		{
			this.ajcInstance.Call("setTRUSTeId", new object[]
			{
				tpid
			});
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x000D399C File Offset: 0x000D1B9C
		public void SetTwitterUserId(string twitterUserId)
		{
			this.ajcInstance.Call("setTwitterUserId", new object[]
			{
				twitterUserId
			});
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x000D39B8 File Offset: 0x000D1BB8
		public void SetUserEmail(string userEmail)
		{
			this.ajcInstance.Call("setUserEmail", new object[]
			{
				userEmail
			});
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x000D39D4 File Offset: 0x000D1BD4
		public void SetUserId(string userId)
		{
			this.ajcInstance.Call("setUserId", new object[]
			{
				userId
			});
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x000D39F0 File Offset: 0x000D1BF0
		public void SetUserName(string userName)
		{
			this.ajcInstance.Call("setUserName", new object[]
			{
				userName
			});
		}

		// Token: 0x06003184 RID: 12676 RVA: 0x000D3A0C File Offset: 0x000D1C0C
		public void SetPreloadedApp(MATPreloadData preloadData)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.mobileapptracker.MATPreloadData", new object[]
			{
				preloadData.publisherId
			});
			if (preloadData.offerId != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withOfferId", new object[]
				{
					preloadData.offerId
				});
			}
			if (preloadData.agencyId != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAgencyId", new object[]
				{
					preloadData.agencyId
				});
			}
			if (preloadData.publisherReferenceId != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherReferenceId", new object[]
				{
					preloadData.publisherReferenceId
				});
			}
			if (preloadData.publisherSub1 != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherSub1", new object[]
				{
					preloadData.publisherSub1
				});
			}
			if (preloadData.publisherSub2 != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherSub2", new object[]
				{
					preloadData.publisherSub2
				});
			}
			if (preloadData.publisherSub3 != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherSub3", new object[]
				{
					preloadData.publisherSub3
				});
			}
			if (preloadData.publisherSub4 != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherSub4", new object[]
				{
					preloadData.publisherSub4
				});
			}
			if (preloadData.publisherSub5 != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherSub5", new object[]
				{
					preloadData.publisherSub5
				});
			}
			if (preloadData.publisherSubAd != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherSubAd", new object[]
				{
					preloadData.publisherSubAd
				});
			}
			if (preloadData.publisherSubAdgroup != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherSubAdgroup", new object[]
				{
					preloadData.publisherSubAdgroup
				});
			}
			if (preloadData.publisherSubCampaign != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherSubCampaign", new object[]
				{
					preloadData.publisherSubCampaign
				});
			}
			if (preloadData.publisherSubKeyword != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherSubKeyword", new object[]
				{
					preloadData.publisherSubKeyword
				});
			}
			if (preloadData.publisherSubPublisher != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherSubPublisher", new object[]
				{
					preloadData.publisherSubPublisher
				});
			}
			if (preloadData.publisherSubSite != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withPublisherSubSite", new object[]
				{
					preloadData.publisherSubSite
				});
			}
			if (preloadData.advertiserSubAd != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAdvertiserSubAd", new object[]
				{
					preloadData.advertiserSubAd
				});
			}
			if (preloadData.advertiserSubAdgroup != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAdvertiserSubAdgroup", new object[]
				{
					preloadData.advertiserSubAdgroup
				});
			}
			if (preloadData.advertiserSubCampaign != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAdvertiserSubCampaign", new object[]
				{
					preloadData.advertiserSubCampaign
				});
			}
			if (preloadData.advertiserSubKeyword != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAdvertiserSubKeyword", new object[]
				{
					preloadData.advertiserSubKeyword
				});
			}
			if (preloadData.advertiserSubPublisher != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAdvertiserSubPublisher", new object[]
				{
					preloadData.advertiserSubPublisher
				});
			}
			if (preloadData.advertiserSubSite != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAdvertiserSubSite", new object[]
				{
					preloadData.advertiserSubSite
				});
			}
			this.ajcInstance.Call("setPreloadedApp", new object[]
			{
				androidJavaObject
			});
		}

		// Token: 0x06003185 RID: 12677 RVA: 0x000D3D70 File Offset: 0x000D1F70
		private AndroidJavaObject GetMATEventJavaObject(MATEvent matEvent)
		{
			AndroidJavaObject androidJavaObject;
			if (matEvent.name == null)
			{
				androidJavaObject = new AndroidJavaObject("com.mobileapptracker.MATEvent", new object[]
				{
					matEvent.id
				});
			}
			else
			{
				androidJavaObject = new AndroidJavaObject("com.mobileapptracker.MATEvent", new object[]
				{
					matEvent.name
				});
			}
			double? revenue = matEvent.revenue;
			if (revenue != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withRevenue", new object[]
				{
					matEvent.revenue
				});
			}
			if (matEvent.currencyCode != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withCurrencyCode", new object[]
				{
					matEvent.currencyCode
				});
			}
			if (matEvent.advertiserRefId != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAdvertiserRefId", new object[]
				{
					matEvent.advertiserRefId
				});
			}
			if (matEvent.eventItems != null)
			{
				AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("java.util.ArrayList", new object[0]);
				foreach (MATItem matitem in matEvent.eventItems)
				{
					AndroidJavaObject androidJavaObject3 = new AndroidJavaObject("com.mobileapptracker.MATEventItem", new object[]
					{
						matitem.name
					});
					int? quantity = matitem.quantity;
					if (quantity != null)
					{
						androidJavaObject3 = androidJavaObject3.Call<AndroidJavaObject>("withQuantity", new object[]
						{
							matitem.quantity
						});
					}
					double? unitPrice = matitem.unitPrice;
					if (unitPrice != null)
					{
						androidJavaObject3 = androidJavaObject3.Call<AndroidJavaObject>("withUnitPrice", new object[]
						{
							matitem.unitPrice
						});
					}
					double? revenue2 = matitem.revenue;
					if (revenue2 != null)
					{
						androidJavaObject3 = androidJavaObject3.Call<AndroidJavaObject>("withRevenue", new object[]
						{
							matitem.revenue
						});
					}
					if (matitem.attribute1 != null)
					{
						androidJavaObject3 = androidJavaObject3.Call<AndroidJavaObject>("withAttribute1", new object[]
						{
							matitem.attribute1
						});
					}
					if (matitem.attribute2 != null)
					{
						androidJavaObject3 = androidJavaObject3.Call<AndroidJavaObject>("withAttribute2", new object[]
						{
							matitem.attribute2
						});
					}
					if (matitem.attribute3 != null)
					{
						androidJavaObject3 = androidJavaObject3.Call<AndroidJavaObject>("withAttribute3", new object[]
						{
							matitem.attribute3
						});
					}
					if (matitem.attribute4 != null)
					{
						androidJavaObject3 = androidJavaObject3.Call<AndroidJavaObject>("withAttribute4", new object[]
						{
							matitem.attribute4
						});
					}
					if (matitem.attribute5 != null)
					{
						androidJavaObject3 = androidJavaObject3.Call<AndroidJavaObject>("withAttribute5", new object[]
						{
							matitem.attribute5
						});
					}
					androidJavaObject2.Call<bool>("add", new object[]
					{
						androidJavaObject3
					});
				}
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withEventItems", new object[]
				{
					androidJavaObject2
				});
			}
			if (matEvent.receipt != null && matEvent.receiptSignature != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withReceipt", new object[]
				{
					matEvent.receipt,
					matEvent.receiptSignature
				});
			}
			if (matEvent.contentType != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withContentType", new object[]
				{
					matEvent.contentType
				});
			}
			if (matEvent.contentId != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withContentId", new object[]
				{
					matEvent.contentId
				});
			}
			int? level = matEvent.level;
			if (level != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withLevel", new object[]
				{
					matEvent.level
				});
			}
			int? quantity2 = matEvent.quantity;
			if (quantity2 != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withQuantity", new object[]
				{
					matEvent.quantity
				});
			}
			if (matEvent.searchString != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withSearchString", new object[]
				{
					matEvent.searchString
				});
			}
			DateTime? date = matEvent.date1;
			if (date != null)
			{
				DateTime? date2 = matEvent.date1;
				TimeSpan timeSpan = new TimeSpan(date2.Value.Ticks);
				double totalMilliseconds = timeSpan.TotalMilliseconds;
				DateTime dateTime = new DateTime(1970, 1, 1);
				double num = totalMilliseconds;
				TimeSpan timeSpan2 = new TimeSpan(dateTime.Ticks);
				double num2 = num - timeSpan2.TotalMilliseconds;
				AndroidJavaObject androidJavaObject4 = new AndroidJavaObject("java.lang.Double", new object[]
				{
					num2
				});
				long num3 = androidJavaObject4.Call<long>("longValue", new object[0]);
				AndroidJavaObject androidJavaObject5 = new AndroidJavaObject("java.util.Date", new object[]
				{
					num3
				});
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withDate1", new object[]
				{
					androidJavaObject5
				});
			}
			DateTime? date3 = matEvent.date2;
			if (date3 != null)
			{
				DateTime? date4 = matEvent.date2;
				TimeSpan timeSpan3 = new TimeSpan(date4.Value.Ticks);
				double totalMilliseconds2 = timeSpan3.TotalMilliseconds;
				DateTime dateTime2 = new DateTime(1970, 1, 1);
				double num4 = totalMilliseconds2;
				TimeSpan timeSpan4 = new TimeSpan(dateTime2.Ticks);
				double num5 = num4 - timeSpan4.TotalMilliseconds;
				AndroidJavaObject androidJavaObject6 = new AndroidJavaObject("java.lang.Double", new object[]
				{
					num5
				});
				long num6 = androidJavaObject6.Call<long>("longValue", new object[0]);
				AndroidJavaObject androidJavaObject7 = new AndroidJavaObject("java.util.Date", new object[]
				{
					num6
				});
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withDate2", new object[]
				{
					androidJavaObject7
				});
			}
			if (matEvent.attribute1 != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAttribute1", new object[]
				{
					matEvent.attribute1
				});
			}
			if (matEvent.attribute2 != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAttribute2", new object[]
				{
					matEvent.attribute2
				});
			}
			if (matEvent.attribute3 != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAttribute3", new object[]
				{
					matEvent.attribute3
				});
			}
			if (matEvent.attribute4 != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAttribute4", new object[]
				{
					matEvent.attribute4
				});
			}
			if (matEvent.attribute5 != null)
			{
				androidJavaObject = androidJavaObject.Call<AndroidJavaObject>("withAttribute5", new object[]
				{
					matEvent.attribute5
				});
			}
			return androidJavaObject;
		}

		// Token: 0x04001F4F RID: 8015
		private static MATAndroid instance;

		// Token: 0x04001F50 RID: 8016
		private AndroidJavaClass ajcMAT;

		// Token: 0x04001F51 RID: 8017
		public AndroidJavaObject ajcInstance;

		// Token: 0x04001F52 RID: 8018
		private AndroidJavaClass ajcUnityPlayer;

		// Token: 0x04001F53 RID: 8019
		private AndroidJavaObject ajcCurrentActivity;
	}
}
