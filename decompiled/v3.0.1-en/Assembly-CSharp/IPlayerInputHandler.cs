using System;

// Token: 0x02000453 RID: 1107
public interface IPlayerInputHandler
{
	// Token: 0x17000503 RID: 1283
	// (get) Token: 0x0600239A RID: 9114
	bool ShouldBeRemoved { get; }

	// Token: 0x0600239B RID: 9115
	void Start(PlayerController playerController);

	// Token: 0x0600239C RID: 9116
	bool HandleInputEvent(GameEvent e);

	// Token: 0x0600239D RID: 9117
	void Update();

	// Token: 0x0600239E RID: 9118
	void End();

	// Token: 0x0600239F RID: 9119
	void OnAbilityEvent(eEffectEvent eventType);
}
