using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x020001FF RID: 511
	[AddComponentMenu("Behavior Designer/Behavior Game GUI")]
	public class BehaviorGameGUI : MonoBehaviour
	{
		// Token: 0x060008C4 RID: 2244 RVA: 0x0001A884 File Offset: 0x00018A84
		public void Start()
		{
			this.mainCamera = Camera.main;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0001A894 File Offset: 0x00018A94
		public void OnGUI()
		{
			if (this.behaviorManager == null)
			{
				this.behaviorManager = BehaviorManager.instance;
			}
			if (this.behaviorManager == null || this.mainCamera == null)
			{
				return;
			}
			List<BehaviorManager.BehaviorTree> behaviorTrees = this.behaviorManager.BehaviorTrees;
			for (int i = 0; i < behaviorTrees.Count; i++)
			{
				BehaviorManager.BehaviorTree behaviorTree = behaviorTrees[i];
				string text = string.Empty;
				for (int j = 0; j < behaviorTree.activeStack.Count; j++)
				{
					Task task = behaviorTree.taskList[behaviorTree.activeStack[j].Peek()];
					if (task is BehaviorDesigner.Runtime.Tasks.Action)
					{
						text = text + behaviorTree.taskList[behaviorTree.activeStack[j].Peek()].FriendlyName + ((j >= behaviorTree.activeStack.Count - 1) ? string.Empty : "\n");
					}
				}
				Transform transform = behaviorTree.behavior.transform;
				Vector3 v = Camera.main.WorldToScreenPoint(transform.position);
				Vector2 vector = GUIUtility.ScreenToGUIPoint(v);
				GUIContent content = new GUIContent(text);
				Vector2 vector2 = GUI.skin.label.CalcSize(content);
				vector2.x += 14f;
				vector2.y += 5f;
				GUI.Box(new Rect(vector.x - vector2.x / 2f, vector.y + vector2.y / 2f, vector2.x, vector2.y), content);
			}
		}

		// Token: 0x040006F3 RID: 1779
		private BehaviorManager behaviorManager;

		// Token: 0x040006F4 RID: 1780
		private Camera mainCamera;
	}
}
