using UnityEngine;
using System.Collections;

namespace WarFriends
{
	public class Fader : MonoBehaviour
	{
		/// <summary>
		/// When player misses a shoot, we need a way to let him know about it. So we use a fader class to fade 
		/// the entire game view to red in order to simulate the loss feeling.
		/// </summary>

		public static bool isFading;        //fade state
		private float fadeSpeed = 4.50f;    //fade speed
		public Color startColor;            //we are fading from [startColor] to pure red and then to complete transparent

		/// <summary>
		/// Init
		/// </summary>
		void Awake()
		{
			isFading = false;
			transform.position = new Vector3(0, 0, 2);
			startColor = GetComponent<Renderer>().material.color;   //default is red
			StartCoroutine(Fade());
		}

		/// <summary>
		/// Complete fade cycle from transparent to red and then from red to transparent
		/// </summary>
		public IEnumerator Fade()
		{
			if (isFading)
				yield break;
			isFading = true;

			//set initial state
			transform.position = new Vector3(0, 0, -2);
			GetComponent<Renderer>().material.color = new Color(startColor.r, startColor.g, startColor.b, 0);

			float t = 0;
			while (t < 1)
			{
				t += Time.deltaTime * fadeSpeed;

				//fade to red
				if (t <= 0.5f)
				{
					GetComponent<Renderer>().material.color = new Color(startColor.r,
																		startColor.g,
																		startColor.b,
																		Mathf.SmoothStep(startColor.a, 0.5f, t * 2));
				}
				else
				{   //fade from red to transparent
					GetComponent<Renderer>().material.color = new Color(startColor.r,
																		startColor.g,
																		startColor.b,
																		Mathf.SmoothStep(0.5f, startColor.a, (t - 0.5f) * 2));
				}

				if (t >= 1)
				{
					//print("Fade Completed.");
					isFading = false;
					//reset color and position
					transform.position = new Vector3(0, 0, 2);
					GetComponent<Renderer>().material.color = new Color(startColor.r, startColor.g, startColor.b, 0);
					//destroy
					Destroy(gameObject);
				}
				yield return 0;
			}
		}

	}
}