using System;
using ChartboostSDK;
using UnityEngine;

// Token: 0x0200026E RID: 622
public class ChartboostExample : MonoBehaviour
{
	// Token: 0x06000B79 RID: 2937 RVA: 0x00025DEC File Offset: 0x00023FEC
	private void OnEnable()
	{
		Chartboost.didFailToLoadInterstitial += this.didFailToLoadInterstitial;
		Chartboost.didDismissInterstitial += this.didDismissInterstitial;
		Chartboost.didCloseInterstitial += this.didCloseInterstitial;
		Chartboost.didClickInterstitial += this.didClickInterstitial;
		Chartboost.didCacheInterstitial += this.didCacheInterstitial;
		Chartboost.shouldDisplayInterstitial += this.shouldDisplayInterstitial;
		Chartboost.didDisplayInterstitial += this.didDisplayInterstitial;
		Chartboost.didFailToLoadMoreApps += this.didFailToLoadMoreApps;
		Chartboost.didDismissMoreApps += this.didDismissMoreApps;
		Chartboost.didCloseMoreApps += this.didCloseMoreApps;
		Chartboost.didClickMoreApps += this.didClickMoreApps;
		Chartboost.didCacheMoreApps += this.didCacheMoreApps;
		Chartboost.shouldDisplayMoreApps += this.shouldDisplayMoreApps;
		Chartboost.didDisplayMoreApps += this.didDisplayMoreApps;
		Chartboost.didFailToRecordClick += this.didFailToRecordClick;
		Chartboost.didFailToLoadRewardedVideo += this.didFailToLoadRewardedVideo;
		Chartboost.didDismissRewardedVideo += this.didDismissRewardedVideo;
		Chartboost.didCloseRewardedVideo += this.didCloseRewardedVideo;
		Chartboost.didClickRewardedVideo += this.didClickRewardedVideo;
		Chartboost.didCacheRewardedVideo += this.didCacheRewardedVideo;
		Chartboost.shouldDisplayRewardedVideo += this.shouldDisplayRewardedVideo;
		Chartboost.didCompleteRewardedVideo += this.didCompleteRewardedVideo;
		Chartboost.didDisplayRewardedVideo += this.didDisplayRewardedVideo;
		Chartboost.didCacheInPlay += this.didCacheInPlay;
		Chartboost.didFailToLoadInPlay += this.didFailToLoadInPlay;
		Chartboost.didPauseClickForConfirmation += this.didPauseClickForConfirmation;
		Chartboost.willDisplayVideo += this.willDisplayVideo;
	}

	// Token: 0x06000B7A RID: 2938 RVA: 0x00025FC4 File Offset: 0x000241C4
	private void Update()
	{
		if (Input.touchCount > 0 && this.inPlayIcon.GetComponent<GUITexture>().HitTest(Input.GetTouch(0).position) && Input.GetTouch(0).phase == TouchPhase.Began)
		{
			this.inPlayAd.click();
		}
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x00026024 File Offset: 0x00024224
	private void OnGUI()
	{
		GUI.matrix = Matrix4x4.Scale(new Vector3(2f, 2f, 2f));
		if (GUILayout.Button("Cache Interstitial", new GUILayoutOption[0]))
		{
			Chartboost.cacheInterstitial(CBLocation.Default);
		}
		if (GUILayout.Button("Show Interstitial", new GUILayoutOption[0]))
		{
			Chartboost.showInterstitial(CBLocation.Default);
		}
		if (GUILayout.Button("Cache More Apps", new GUILayoutOption[0]))
		{
			Chartboost.cacheMoreApps(CBLocation.Default);
		}
		if (GUILayout.Button("Show More Apps", new GUILayoutOption[0]))
		{
			Chartboost.showMoreApps(CBLocation.Default);
		}
		if (GUILayout.Button("Cache Rewarded Video", new GUILayoutOption[0]))
		{
			Chartboost.cacheRewardedVideo(CBLocation.Default);
		}
		if (GUILayout.Button("Show Rewarded Video", new GUILayoutOption[0]))
		{
			Chartboost.showRewardedVideo(CBLocation.Default);
		}
		if (GUILayout.Button("Cache InPlay Ad", new GUILayoutOption[0]))
		{
			Chartboost.cacheInPlay(CBLocation.Default);
		}
		if (GUILayout.Button("Show InPlay Ad", new GUILayoutOption[0]))
		{
			this.inPlayAd = Chartboost.getInPlay(CBLocation.Default);
			if (this.inPlayAd != null)
			{
				this.inPlayIcon.GetComponent<GUITexture>().texture = this.inPlayAd.appIcon;
				this.inPlayText.GetComponent<GUIText>().text = this.inPlayAd.appName;
				this.inPlayAd.show();
			}
		}
	}

	// Token: 0x06000B7C RID: 2940 RVA: 0x0002619C File Offset: 0x0002439C
	private void OnDisable()
	{
		Chartboost.didFailToLoadInterstitial -= this.didFailToLoadInterstitial;
		Chartboost.didDismissInterstitial -= this.didDismissInterstitial;
		Chartboost.didCloseInterstitial -= this.didCloseInterstitial;
		Chartboost.didClickInterstitial -= this.didClickInterstitial;
		Chartboost.didCacheInterstitial -= this.didCacheInterstitial;
		Chartboost.shouldDisplayInterstitial -= this.shouldDisplayInterstitial;
		Chartboost.didDisplayInterstitial -= this.didDisplayInterstitial;
		Chartboost.didFailToLoadMoreApps -= this.didFailToLoadMoreApps;
		Chartboost.didDismissMoreApps -= this.didDismissMoreApps;
		Chartboost.didCloseMoreApps -= this.didCloseMoreApps;
		Chartboost.didClickMoreApps -= this.didClickMoreApps;
		Chartboost.didCacheMoreApps -= this.didCacheMoreApps;
		Chartboost.shouldDisplayMoreApps -= this.shouldDisplayMoreApps;
		Chartboost.didDisplayMoreApps -= this.didDisplayMoreApps;
		Chartboost.didFailToRecordClick -= this.didFailToRecordClick;
		Chartboost.didFailToLoadRewardedVideo -= this.didFailToLoadRewardedVideo;
		Chartboost.didDismissRewardedVideo -= this.didDismissRewardedVideo;
		Chartboost.didCloseRewardedVideo -= this.didCloseRewardedVideo;
		Chartboost.didClickRewardedVideo -= this.didClickRewardedVideo;
		Chartboost.didCacheRewardedVideo -= this.didCacheRewardedVideo;
		Chartboost.shouldDisplayRewardedVideo -= this.shouldDisplayRewardedVideo;
		Chartboost.didCompleteRewardedVideo -= this.didCompleteRewardedVideo;
		Chartboost.didDisplayRewardedVideo -= this.didDisplayRewardedVideo;
		Chartboost.didCacheInPlay -= this.didCacheInPlay;
		Chartboost.didFailToLoadInPlay -= this.didFailToLoadInPlay;
		Chartboost.didPauseClickForConfirmation -= this.didPauseClickForConfirmation;
		Chartboost.willDisplayVideo -= this.willDisplayVideo;
	}

	// Token: 0x06000B7D RID: 2941 RVA: 0x00026374 File Offset: 0x00024574
	private void didFailToLoadInterstitial(CBLocation location, CBImpressionError error)
	{
		Debug.Log(string.Format("didFailToLoadInterstitial: {0} at location {1}", error, location));
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x0002638C File Offset: 0x0002458C
	private void didDismissInterstitial(CBLocation location)
	{
		Debug.Log("didDismissInterstitial: " + location);
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x000263A0 File Offset: 0x000245A0
	private void didCloseInterstitial(CBLocation location)
	{
		Debug.Log("didCloseInterstitial: " + location);
	}

	// Token: 0x06000B80 RID: 2944 RVA: 0x000263B4 File Offset: 0x000245B4
	private void didClickInterstitial(CBLocation location)
	{
		Debug.Log("didClickInterstitial: " + location);
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x000263C8 File Offset: 0x000245C8
	private void didCacheInterstitial(CBLocation location)
	{
		Debug.Log("didCacheInterstitial: " + location);
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x000263DC File Offset: 0x000245DC
	private bool shouldDisplayInterstitial(CBLocation location)
	{
		Debug.Log("shouldDisplayInterstitial: " + location);
		return true;
	}

	// Token: 0x06000B83 RID: 2947 RVA: 0x000263F0 File Offset: 0x000245F0
	private void didDisplayInterstitial(CBLocation location)
	{
		Debug.Log("didDisplayInterstitial: " + location);
	}

	// Token: 0x06000B84 RID: 2948 RVA: 0x00026404 File Offset: 0x00024604
	private void didFailToLoadMoreApps(CBLocation location, CBImpressionError error)
	{
		Debug.Log(string.Format("didFailToLoadMoreApps: {0} at location: {1}", error, location));
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x0002641C File Offset: 0x0002461C
	private void didDismissMoreApps(CBLocation location)
	{
		Debug.Log(string.Format("didDismissMoreApps at location: {0}", location));
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x00026430 File Offset: 0x00024630
	private void didCloseMoreApps(CBLocation location)
	{
		Debug.Log(string.Format("didCloseMoreApps at location: {0}", location));
	}

	// Token: 0x06000B87 RID: 2951 RVA: 0x00026444 File Offset: 0x00024644
	private void didClickMoreApps(CBLocation location)
	{
		Debug.Log(string.Format("didClickMoreApps at location: {0}", location));
	}

	// Token: 0x06000B88 RID: 2952 RVA: 0x00026458 File Offset: 0x00024658
	private void didCacheMoreApps(CBLocation location)
	{
		Debug.Log(string.Format("didCacheMoreApps at location: {0}", location));
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x0002646C File Offset: 0x0002466C
	private bool shouldDisplayMoreApps(CBLocation location)
	{
		Debug.Log(string.Format("shouldDisplayMoreApps at location: {0}", location));
		return true;
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x00026480 File Offset: 0x00024680
	private void didDisplayMoreApps(CBLocation location)
	{
		Debug.Log("didDisplayMoreApps: " + location);
	}

	// Token: 0x06000B8B RID: 2955 RVA: 0x00026494 File Offset: 0x00024694
	private void didFailToRecordClick(CBLocation location, CBImpressionError error)
	{
		Debug.Log(string.Format("didFailToRecordClick: {0} at location: {1}", error, location));
	}

	// Token: 0x06000B8C RID: 2956 RVA: 0x000264AC File Offset: 0x000246AC
	private void didFailToLoadRewardedVideo(CBLocation location, CBImpressionError error)
	{
		Debug.Log(string.Format("didFailToLoadRewardedVideo: {0} at location {1}", error, location));
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x000264C4 File Offset: 0x000246C4
	private void didDismissRewardedVideo(CBLocation location)
	{
		Debug.Log("didDismissRewardedVideo: " + location);
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x000264D8 File Offset: 0x000246D8
	private void didCloseRewardedVideo(CBLocation location)
	{
		Debug.Log("didCloseRewardedVideo: " + location);
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x000264EC File Offset: 0x000246EC
	private void didClickRewardedVideo(CBLocation location)
	{
		Debug.Log("didClickRewardedVideo: " + location);
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x00026500 File Offset: 0x00024700
	private void didCacheRewardedVideo(CBLocation location)
	{
		Debug.Log("didCacheRewardedVideo: " + location);
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x00026514 File Offset: 0x00024714
	private bool shouldDisplayRewardedVideo(CBLocation location)
	{
		Debug.Log("shouldDisplayRewardedVideo: " + location);
		return true;
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x00026528 File Offset: 0x00024728
	private void didCompleteRewardedVideo(CBLocation location, int reward)
	{
		Debug.Log(string.Format("didCompleteRewardedVideo: reward {0} at location {1}", reward, location));
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x00026540 File Offset: 0x00024740
	private void didDisplayRewardedVideo(CBLocation location)
	{
		Debug.Log("didDisplayRewardedVideo: " + location);
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x00026554 File Offset: 0x00024754
	private void didCacheInPlay(CBLocation location)
	{
		Debug.Log("didCacheInPlay called: " + location);
	}

	// Token: 0x06000B95 RID: 2965 RVA: 0x00026568 File Offset: 0x00024768
	private void didFailToLoadInPlay(CBLocation location, CBImpressionError error)
	{
		Debug.Log(string.Format("didFailToLoadInPlay: {0} at location: {1}", error, location));
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x00026580 File Offset: 0x00024780
	private void didPauseClickForConfirmation()
	{
		Debug.Log("didPauseClickForConfirmation called");
	}

	// Token: 0x06000B97 RID: 2967 RVA: 0x0002658C File Offset: 0x0002478C
	private void willDisplayVideo(CBLocation location)
	{
		Debug.Log("willDisplayVideo: " + location);
	}

	// Token: 0x04000820 RID: 2080
	public GameObject inPlayIcon;

	// Token: 0x04000821 RID: 2081
	public GameObject inPlayText;

	// Token: 0x04000822 RID: 2082
	private CBInPlay inPlayAd;
}
