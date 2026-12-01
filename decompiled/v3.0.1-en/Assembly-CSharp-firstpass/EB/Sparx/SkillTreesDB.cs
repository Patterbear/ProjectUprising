using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005AE RID: 1454
	public class SkillTreesDB
	{
		// Token: 0x0600280D RID: 10253 RVA: 0x000A32F0 File Offset: 0x000A14F0
		public SkillTreesDB()
		{
			this.skillTrees = new List<SkillTree>();
			this.nodes = new List<SkillTreeNode>();
			this.classes = new List<SkillTreeClass>();
		}

		// Token: 0x0600280E RID: 10254 RVA: 0x000A331C File Offset: 0x000A151C
		public void AddSkillTrees(Hashtable data = null)
		{
			if (data == null)
			{
				return;
			}
			this.skillTrees.Clear();
			ArrayList arrayList = Dot.Array("nodes", data, Dot.EmptyArray);
			ArrayList arrayList2 = Dot.Array("trees", data, Dot.EmptyArray);
			ArrayList arrayList3 = Dot.Array("treeClasses", data, Dot.EmptyArray);
			Hashtable obj = Dot.Object("force_spec", data, Dot.EmptyObject);
			foreach (object obj2 in arrayList3)
			{
				Hashtable data2 = (Hashtable)obj2;
				SkillTreeClass item = new SkillTreeClass(data2);
				this.classes.Add(item);
			}
			foreach (object obj3 in arrayList)
			{
				Hashtable data3 = (Hashtable)obj3;
				SkillTreeNode item2 = new SkillTreeNode(data3);
				this.nodes.Add(item2);
			}
			foreach (object obj4 in arrayList2)
			{
				Hashtable data4 = (Hashtable)obj4;
				SkillTree skillTree = new SkillTree(data4, this);
				this.skillTrees.Add(skillTree);
				skillTree.specVersion = Dot.Integer(skillTree.id, obj, -1);
			}
			Hashtable hashtable = Dot.Object("progression", data, null);
			if (hashtable != null)
			{
				this.FullProgressionUpdate(hashtable);
			}
			Hashtable hashtable2 = Dot.Object("respecCosts", data, null);
			if (hashtable2 != null)
			{
				this.RespecCostUpdate(hashtable2);
			}
		}

		// Token: 0x0600280F RID: 10255 RVA: 0x000A3524 File Offset: 0x000A1724
		public void RespecCostUpdate(Hashtable respecCosts)
		{
			foreach (object obj in respecCosts.Keys)
			{
				string text = (string)obj;
				SkillTree skillTree = this.GetSkillTree(text);
				if (skillTree != null)
				{
					skillTree.respecCost = Dot.List<RedeemerItem>(text, respecCosts, new List<RedeemerItem>(), false);
				}
			}
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x000A35B0 File Offset: 0x000A17B0
		public void FullProgressionUpdate(Hashtable progression)
		{
			foreach (SkillTree skillTree in this.skillTrees)
			{
				skillTree.spInvestment = Dot.Integer(string.Format("treeStates.{0}.investment.res.sp", skillTree.id), progression, 0);
				foreach (SkillTreeNode skillTreeNode in skillTree.nodes)
				{
					foreach (SkillTreeNodeLevel skillTreeNodeLevel in skillTreeNode.levels)
					{
						bool active = Dot.Bool(string.Format("treeStates.{0}.nodes.{1}.{2}.a", skillTree.id, skillTreeNode.id, skillTreeNodeLevel.nodeLevel), progression, false);
						bool unlocked = Dot.Bool(string.Format("unlocked.{0}.levels.{1}", skillTreeNode.id, skillTreeNodeLevel.nodeLevel), progression, false);
						skillTreeNodeLevel.active = active;
						skillTreeNodeLevel.unlocked = unlocked;
					}
				}
			}
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x000A3730 File Offset: 0x000A1930
		public void Clear()
		{
			this.skillTrees.Clear();
		}

		// Token: 0x06002812 RID: 10258 RVA: 0x000A3740 File Offset: 0x000A1940
		public SkillTree GetSkillTree(string treeId)
		{
			foreach (SkillTree skillTree in this.skillTrees)
			{
				if (skillTree.id == treeId)
				{
					return skillTree;
				}
			}
			return null;
		}

		// Token: 0x06002813 RID: 10259 RVA: 0x000A37BC File Offset: 0x000A19BC
		public SkillTreeNode GetNodeDetails(string nodeId)
		{
			foreach (SkillTreeNode skillTreeNode in this.nodes)
			{
				if (skillTreeNode.id == nodeId)
				{
					return skillTreeNode;
				}
			}
			return null;
		}

		// Token: 0x06002814 RID: 10260 RVA: 0x000A3838 File Offset: 0x000A1A38
		public SkillTreeClass GetSkillTreeClass(string classId)
		{
			foreach (SkillTreeClass skillTreeClass in this.classes)
			{
				if (classId == skillTreeClass.id)
				{
					return skillTreeClass;
				}
			}
			return null;
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x000A38B4 File Offset: 0x000A1AB4
		public SkillTreeNodeLevel GetNodeLevelDetails(string nodeId, int level)
		{
			SkillTreeNode nodeDetails = this.GetNodeDetails(nodeId);
			if (nodeDetails == null)
			{
				return null;
			}
			return nodeDetails.GetLevel(level);
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x000A38D8 File Offset: 0x000A1AD8
		public void SetNodeLevelActive(string nodeId, int level, bool active)
		{
			SkillTreeNodeLevel nodeLevelDetails = this.GetNodeLevelDetails(nodeId, level);
			nodeLevelDetails.active = active;
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x000A38F8 File Offset: 0x000A1AF8
		public void SetNodeLevelUnlocked(string nodeId, int level, bool unlocked)
		{
			SkillTreeNodeLevel nodeLevelDetails = this.GetNodeLevelDetails(nodeId, level);
			nodeLevelDetails.unlocked = unlocked;
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x000A3918 File Offset: 0x000A1B18
		public List<SkillTree> GetTreesInClass(string classId)
		{
			List<SkillTree> list = new List<SkillTree>();
			foreach (SkillTree skillTree in this.skillTrees)
			{
				if (skillTree.classId == classId)
				{
					list.Add(skillTree);
				}
			}
			return list;
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x000A3998 File Offset: 0x000A1B98
		public int GetSPInvestmentForClass(string classId)
		{
			List<SkillTree> treesInClass = this.GetTreesInClass(classId);
			int num = 0;
			foreach (SkillTree skillTree in treesInClass)
			{
				num += skillTree.spInvestment;
			}
			return num;
		}

		// Token: 0x0600281A RID: 10266 RVA: 0x000A3A08 File Offset: 0x000A1C08
		public Dictionary<string, int> GetActiveBuffCountsForNode(string nodeId)
		{
			SkillTreeNode nodeDetails = this.GetNodeDetails(nodeId);
			SkillTreeNodeLevel highestActiveLevel = nodeDetails.GetHighestActiveLevel();
			if (highestActiveLevel == null)
			{
				return new Dictionary<string, int>();
			}
			return this.GetActiveBuffCountsAtLevel(nodeId, highestActiveLevel.nodeLevel);
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x000A3A40 File Offset: 0x000A1C40
		public Dictionary<string, int> GetActiveBuffCountsAtLevel(string nodeId, int level)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			for (int i = 1; i <= level; i++)
			{
				SkillTreeNodeLevel nodeLevelDetails = this.GetNodeLevelDetails(nodeId, i);
				if (nodeLevelDetails != null)
				{
					Debug.LogWarning(string.Format("{0} {1} grants {2}", nodeId, level, nodeLevelDetails.grants.Count), new object[0]);
					foreach (RedeemerItem redeemerItem in nodeLevelDetails.grants)
					{
						if (!(redeemerItem.Type != "buff"))
						{
							int num;
							dictionary.TryGetValue(redeemerItem.Data, out num);
							dictionary[redeemerItem.Data] = num + redeemerItem.Quantity;
						}
					}
					foreach (RedeemerItem redeemerItem2 in nodeLevelDetails.unGrants)
					{
						if (!(redeemerItem2.Type != "buff"))
						{
							int num2;
							dictionary.TryGetValue(redeemerItem2.Data, out num2);
							dictionary[redeemerItem2.Data] = num2 - redeemerItem2.Quantity;
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x040018B2 RID: 6322
		public List<SkillTree> skillTrees;

		// Token: 0x040018B3 RID: 6323
		public List<SkillTreeNode> nodes;

		// Token: 0x040018B4 RID: 6324
		public List<SkillTreeClass> classes;
	}
}
