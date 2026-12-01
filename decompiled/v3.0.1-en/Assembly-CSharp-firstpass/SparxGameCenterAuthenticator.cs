using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004D7 RID: 1239
public class SparxGameCenterAuthenticator : MonoBehaviour
{
	// Token: 0x06001F38 RID: 7992 RVA: 0x000820A4 File Offset: 0x000802A4
	private void Awake()
	{
		UnityEngine.Debug.Log("Creating Game Center Authenticator");
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06001F39 RID: 7993 RVA: 0x000820BC File Offset: 0x000802BC
	public void OnAuthenticateError(string error)
	{
		GameCenterAuthenticator.Instance.OnAuthenticateError(error);
	}

	// Token: 0x06001F3A RID: 7994 RVA: 0x000820CC File Offset: 0x000802CC
	public void OnAuthenticate(string json)
	{
		object data = JSON.Parse(json);
		GameCenterAuthenticator.Instance.OnAuthenticate(data);
	}
}
