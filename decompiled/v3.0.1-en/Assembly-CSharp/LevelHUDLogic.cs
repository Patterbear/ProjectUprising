using System;
using UnityEngine;

// Token: 0x020009F6 RID: 2550
public class LevelHUDLogic : MonoBehaviour
{
	// Token: 0x06004DC0 RID: 19904 RVA: 0x0018FBF4 File Offset: 0x0018DDF4
	private void OnEnable()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
	}

	// Token: 0x06004DC1 RID: 19905 RVA: 0x0018FC10 File Offset: 0x0018DE10
	private void OnDisable()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x06004DC2 RID: 19906 RVA: 0x0018FC28 File Offset: 0x0018DE28
	private void OnLevelStart(LevelStartEvent e)
	{
		UILabel component = base.GetComponent<UILabel>();
		component.SetLiteralText("1");
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			MiscInventoryComponent component2 = gameObject.GetComponent<MiscInventoryComponent>();
			component.SetLiteralText(component2.Level.ToString());
		}
	}
}
