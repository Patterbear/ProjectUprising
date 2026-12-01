using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002EE RID: 750
public class DifficultyRatingComponent : MonoBehaviour
{
	// Token: 0x060018B4 RID: 6324 RVA: 0x000AA580 File Offset: 0x000A8780
	public DifficultyRatingModel GetRating(string difficultyName)
	{
		DifficultyRatingModel result = null;
		this.ForEachRating(delegate(DifficultyRatingModel model)
		{
			if (model.name.Equals(difficultyName))
			{
				result = model;
			}
		});
		return result;
	}

	// Token: 0x060018B5 RID: 6325 RVA: 0x000AA5BC File Offset: 0x000A87BC
	public void AddRating()
	{
		DifficultyRatingModel difficultyRatingModel = new DifficultyRatingModel();
		difficultyRatingModel.name = "Difficulty" + this._difficultyRatings.Count;
		this._difficultyRatings.Add(difficultyRatingModel);
	}

	// Token: 0x060018B6 RID: 6326 RVA: 0x000AA5FC File Offset: 0x000A87FC
	public void RemoveRating(DifficultyRatingModel difficulty)
	{
		this._difficultyRatings.Remove(difficulty);
	}

	// Token: 0x060018B7 RID: 6327 RVA: 0x000AA60C File Offset: 0x000A880C
	public void ForEachRating(Action<DifficultyRatingModel> action)
	{
		foreach (DifficultyRatingModel obj in this._difficultyRatings)
		{
			action(obj);
		}
	}

	// Token: 0x040013F3 RID: 5107
	[SerializeField]
	private List<DifficultyRatingModel> _difficultyRatings = new List<DifficultyRatingModel>();
}
