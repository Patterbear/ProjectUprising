using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005B8 RID: 1464
public class GameInfoLogic : MonoBehaviour
{
	// Token: 0x06002EDC RID: 11996 RVA: 0x0010E2D8 File Offset: 0x0010C4D8
	private void Start()
	{
		this._uiLabel = GameObject.Find("GameInfoLabel").GetComponent<UILabel>();
		this._uiLabel.text = string.Empty;
	}

	// Token: 0x06002EDD RID: 11997 RVA: 0x0010E300 File Offset: 0x0010C500
	public void OnGameInfoChange(string text, float timeDisplayed = 1f, float fadeTime = 1f)
	{
		base.StopCoroutine("StartTimer");
		this._uiLabel.text = text;
		this._uiLabel.alpha = 1f;
		base.StartCoroutine("StartTimer", new GameInfoLogic.TimerCoroutineInfo
		{
			time = timeDisplayed,
			updateCallback = null,
			endCallback = delegate()
			{
				GameInfoLogic.TimerCoroutineInfo timerCoroutineInfo = default(GameInfoLogic.TimerCoroutineInfo);
				timerCoroutineInfo.time = fadeTime;
				timerCoroutineInfo.updateCallback = delegate(float timeRemaining)
				{
					this._uiLabel.alpha = timeRemaining / fadeTime;
				};
				timerCoroutineInfo.endCallback = delegate()
				{
					this._uiLabel.text = string.Empty;
					this._uiLabel.alpha = 0f;
				};
				this.StartCoroutine("StartTimer", timerCoroutineInfo);
			}
		});
	}

	// Token: 0x06002EDE RID: 11998 RVA: 0x0010E388 File Offset: 0x0010C588
	private IEnumerator StartTimer(GameInfoLogic.TimerCoroutineInfo info)
	{
		float currentTime = info.time;
		while (currentTime > 0f)
		{
			yield return null;
			currentTime -= Time.deltaTime;
			if (info.updateCallback != null)
			{
				info.updateCallback(currentTime);
			}
		}
		if (info.endCallback != null)
		{
			info.endCallback();
		}
		yield break;
	}

	// Token: 0x04003793 RID: 14227
	private UILabel _uiLabel;

	// Token: 0x020005B9 RID: 1465
	private struct TimerCoroutineInfo
	{
		// Token: 0x04003794 RID: 14228
		public float time;

		// Token: 0x04003795 RID: 14229
		public Action<float> updateCallback;

		// Token: 0x04003796 RID: 14230
		public Action endCallback;
	}
}
