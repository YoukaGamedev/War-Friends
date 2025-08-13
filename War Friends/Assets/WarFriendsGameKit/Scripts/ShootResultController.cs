using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WarFriends
{
	public class ShootResultController : MonoBehaviour
	{
		/// <summary>
		/// After each correct shot by player, we need to show a small summary panel containing these elements:
		/// - Score
		/// - Additional time
		/// - current streak
		/// These panels behave like a singleton and there should be only one inside the scene at any given time.
		/// The show the above information for a few seconds and then got dissappeared.
		/// </summary>

		//variables set by the class that creates this instance
		public int uiScore;
		public float uiTime;
		public int uiStreak;

		//child objects
		public GameObject labelScore;
		public GameObject labelTime;
		public GameObject labelStreak;

		/// <summary>
		/// Init
		/// </summary>
		IEnumerator Start()
		{
			labelScore.GetComponent<TextMesh>().text = uiScore.ToString();
			labelTime.GetComponent<TextMesh>().text = "+" + uiTime.ToString();
			labelStreak.GetComponent<TextMesh>().text = "x" + uiStreak.ToString();

			//show up
			StartCoroutine(SlideUp(labelScore, 0.25f));
			yield return new WaitForSeconds(0.15f);
			StartCoroutine(SlideUp(labelTime, 0.25f));
			yield return new WaitForSeconds(0.15f);
			StartCoroutine(SlideUp(labelStreak, 0.25f));

			yield return new WaitForSeconds(1.0f);

			//hide
			StartCoroutine(SlideUp(labelScore, 15));
			yield return new WaitForSeconds(0.15f);
			StartCoroutine(SlideUp(labelTime, 15));
			yield return new WaitForSeconds(0.15f);
			StartCoroutine(SlideUp(labelStreak, 15));

			Destroy(gameObject, 1);
		}


		IEnumerator SlideUp(GameObject go, float y)
		{
			float startingY = go.transform.position.y;
			float offset = y;
			float t = 0;
			while (t < 1)
			{
				t += Time.deltaTime * 2.5f;
				go.transform.position = new Vector3(go.transform.position.x, Mathf.SmoothStep(startingY, startingY + offset, t), go.transform.position.z);
				yield return 0;
			}
		}

	}
}