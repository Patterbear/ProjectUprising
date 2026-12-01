using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B2B RID: 2859
public interface IWindowable
{
	// Token: 0x140000FB RID: 251
	// (add) Token: 0x0600577D RID: 22397
	// (remove) Token: 0x0600577E RID: 22398
	event Action onDestroyed;

	// Token: 0x17000DDB RID: 3547
	// (get) Token: 0x0600577F RID: 22399
	bool AlwaysOnTop { get; }

	// Token: 0x17000DDC RID: 3548
	// (get) Token: 0x06005780 RID: 22400
	bool Queued { get; }

	// Token: 0x17000DDD RID: 3549
	// (get) Token: 0x06005781 RID: 22401
	bool HasUIBlocker { get; }

	// Token: 0x17000DDE RID: 3550
	// (get) Token: 0x06005782 RID: 22402
	bool HasUIBlockerDim { get; }

	// Token: 0x17000DDF RID: 3551
	// (get) Token: 0x06005783 RID: 22403
	bool IsFullscreen { get; }

	// Token: 0x17000DE0 RID: 3552
	// (get) Token: 0x06005784 RID: 22404
	bool IsFullscreenPopOver { get; }

	// Token: 0x17000DE1 RID: 3553
	// (get) Token: 0x06005785 RID: 22405
	bool RenderWorldWhileFullscreen { get; }

	// Token: 0x17000DE2 RID: 3554
	// (get) Token: 0x06005786 RID: 22406
	bool AutoOpenWindow { get; }

	// Token: 0x17000DE3 RID: 3555
	// (get) Token: 0x06005787 RID: 22407
	bool AutoCloseWindow { get; }

	// Token: 0x17000DE4 RID: 3556
	// (get) Token: 0x06005788 RID: 22408
	float BackgroundUIFadeTime { get; }

	// Token: 0x17000DE5 RID: 3557
	// (get) Token: 0x06005789 RID: 22409
	// (set) Token: 0x0600578A RID: 22410
	Window Window { get; set; }

	// Token: 0x17000DE6 RID: 3558
	// (get) Token: 0x0600578B RID: 22411
	List<UIPanel> Panels { get; }

	// Token: 0x0600578C RID: 22412
	Coroutine PlayOnOpened();

	// Token: 0x0600578D RID: 22413
	Coroutine PlayOnClosed();

	// Token: 0x0600578E RID: 22414
	void Show(bool isShowing, float uiFadeTime);

	// Token: 0x0600578F RID: 22415
	void WillShow();

	// Token: 0x06005790 RID: 22416
	bool TakeBackButtonAction();
}
