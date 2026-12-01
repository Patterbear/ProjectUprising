using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004D4 RID: 1236
public class TouchController : MonoBehaviour
{
	// Token: 0x17000595 RID: 1429
	// (get) Token: 0x0600286C RID: 10348 RVA: 0x000EFBBC File Offset: 0x000EDDBC
	// (set) Token: 0x0600286D RID: 10349 RVA: 0x000EFBC4 File Offset: 0x000EDDC4
	public static TouchController Instance { get; private set; }

	// Token: 0x17000596 RID: 1430
	// (get) Token: 0x0600286E RID: 10350 RVA: 0x000EFBCC File Offset: 0x000EDDCC
	public List<TouchWrapper> ActiveTouches
	{
		get
		{
			return this._activeTouches;
		}
	}

	// Token: 0x0600286F RID: 10351 RVA: 0x000EFBD4 File Offset: 0x000EDDD4
	private void Awake()
	{
		if (TouchController.Instance != null)
		{
			Debug.LogError("Only one TouchController can be in a scene!  Destroying the gameObject with this component.");
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		TouchController.Instance = this;
		UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x06002870 RID: 10352 RVA: 0x000EFC14 File Offset: 0x000EDE14
	private void Update()
	{
		this._activeTouches.Clear();
		for (int i = 0; i < Input.touchCount; i++)
		{
			this._activeTouches.Add(new TouchWrapper(Input.GetTouch(i)));
		}
	}

	// Token: 0x0400326E RID: 12910
	private const float _stationaryThreshold = 0.2f;

	// Token: 0x0400326F RID: 12911
	private static TouchController _instance;

	// Token: 0x04003270 RID: 12912
	private List<TouchWrapper> _activeTouches = new List<TouchWrapper>();
}
