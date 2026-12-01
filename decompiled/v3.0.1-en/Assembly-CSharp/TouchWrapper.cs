using System;
using UnityEngine;

// Token: 0x020004D5 RID: 1237
public struct TouchWrapper
{
	// Token: 0x06002871 RID: 10353 RVA: 0x000EFC58 File Offset: 0x000EDE58
	public TouchWrapper(Touch touch)
	{
		this.fingerId = touch.fingerId;
		this.position = touch.position;
		this.deltaPosition = touch.deltaPosition;
		this.deltaTime = touch.deltaTime;
		this.tapCount = touch.tapCount;
		this.phase = touch.phase;
		this.isActive = true;
	}

	// Token: 0x06002872 RID: 10354 RVA: 0x000EFCBC File Offset: 0x000EDEBC
	public TouchWrapper(int fingerId, TouchPhase phase, Vector2 position)
	{
		this.fingerId = fingerId;
		this.phase = phase;
		this.position = position;
		this.deltaPosition = new Vector2(0f, 0f);
		this.deltaTime = Time.deltaTime;
		this.tapCount = 1;
		this.isActive = true;
	}

	// Token: 0x06002873 RID: 10355 RVA: 0x000EFD0C File Offset: 0x000EDF0C
	public TouchWrapper(int fingerId, TouchPhase phase, Vector2 position, Vector2 deltaPosition)
	{
		this.fingerId = fingerId;
		this.phase = phase;
		this.position = position;
		this.deltaPosition = deltaPosition;
		this.deltaTime = Time.deltaTime;
		this.tapCount = 1;
		this.isActive = true;
	}

	// Token: 0x04003272 RID: 12914
	public int fingerId;

	// Token: 0x04003273 RID: 12915
	public Vector2 position;

	// Token: 0x04003274 RID: 12916
	public Vector2 deltaPosition;

	// Token: 0x04003275 RID: 12917
	public float deltaTime;

	// Token: 0x04003276 RID: 12918
	public int tapCount;

	// Token: 0x04003277 RID: 12919
	public TouchPhase phase;

	// Token: 0x04003278 RID: 12920
	public bool isActive;
}
