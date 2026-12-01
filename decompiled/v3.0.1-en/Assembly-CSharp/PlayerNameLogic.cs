using System;
using UnityEngine;

// Token: 0x02000A4A RID: 2634
public class PlayerNameLogic : MonoBehaviour
{
	// Token: 0x06005026 RID: 20518 RVA: 0x0019BC90 File Offset: 0x00199E90
	private void Start()
	{
		this.nameLabel = base.gameObject.GetComponent<UILabel>();
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter != null && currentCharacter.GeneralRecord != null)
		{
			this.nameLabel.text = "ID_TOKEN_CHAR_NAME";
		}
	}

	// Token: 0x040054BB RID: 21691
	private UILabel nameLabel;
}
