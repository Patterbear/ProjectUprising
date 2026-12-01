using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002D2 RID: 722
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionAnimation : DialogueActionBase
{
	// Token: 0x0600182E RID: 6190 RVA: 0x000A87D8 File Offset: 0x000A69D8
	public override Color GetBackgroundColor()
	{
		return DialogueActionAnimation._actionAnimation;
	}

	// Token: 0x0600182F RID: 6191 RVA: 0x000A87E0 File Offset: 0x000A69E0
	protected override void Execute()
	{
		this.animSequence.Execute();
	}

	// Token: 0x06001830 RID: 6192 RVA: 0x000A87F0 File Offset: 0x000A69F0
	public override void CharactersUsed(HashSet<CharacterModel> charactersOut)
	{
		if (charactersOut == null || this.animSequence == null)
		{
			base.CharactersUsed(charactersOut);
		}
		else
		{
			this.animSequence.CharactersUsed(charactersOut);
		}
	}

	// Token: 0x04001377 RID: 4983
	private static readonly Color _actionAnimation = new Color(0.843f, 0.673f, 0.155f);

	// Token: 0x04001378 RID: 4984
	public AnimationSequence animSequence = new AnimationSequence();
}
