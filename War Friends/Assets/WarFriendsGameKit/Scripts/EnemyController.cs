using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WarFriends
{
	public class EnemyController : MonoBehaviour
	{
		/// <summary>
		/// Enemy controller is used to show/hide the enemies in the battlefield. Each enemy object will be directed
		/// to a free locationID by the GameController, but all other proccess are being done here.
		/// </summary>

		public static float hideDelay = 2;      //lifetime of enemyies before anishing from the battlefield
		public int locationID;                  //location id of this instance on the scene

		public GameObject myImage;              //child image holder
		public Material[] availableMats;        //available textures for this enemy

		private Vector3 startingScale;
		private Vector3 targetScale;
		private float animSpeed = 3.0f;
		private GameObject gc;

		/// <summary>
		/// Init
		/// </summary>
		void Start()
		{
			gc = GameObject.FindGameObjectWithTag("GameController");

			//starting and target scales are set in advance
			startingScale = new Vector3(1.0f, 0.02f, 1.0f);
			targetScale = new Vector3(1.0f, 1.0f, 1.0f);
			transform.localScale = startingScale;

			//bring the enemy in
			StartCoroutine(Show());

			//randomly assign a texture to the enemy
			int rnd = Random.Range(0, availableMats.Length);
			myImage.GetComponent<Renderer>().material = availableMats[rnd];

			//debug
			//print("My location ID/flag is: " + locationID);
		}


		/// <summary>
		/// Slide enemy object into the game scene
		/// </summary>
		IEnumerator Show()
		{
			//wait a little
			yield return new WaitForSeconds(hideDelay / 10);

			float t = 0;
			while (t < 1)
			{
				t += Time.deltaTime * animSpeed;
				transform.localScale = new Vector3(targetScale.x, Mathf.SmoothStep(startingScale.y, targetScale.y, t), targetScale.z);

				//if fully shown...
				if (t >= 1)
				{
					StartCoroutine(Hide());
					yield break;
				}

				yield return 0;
			}
		}


		/// <summary>
		/// scale down enemy object and hide it from within the game
		/// </summary>
		IEnumerator Hide()
		{
			yield return new WaitForSeconds(hideDelay);

			float t = 0;
			while (t < 1)
			{
				t += Time.deltaTime * animSpeed;
				transform.localScale = new Vector3(targetScale.x, Mathf.SmoothStep(targetScale.y, startingScale.y, t), targetScale.z);

				if (t >= 1)
				{

					//mark the location flag as free, in order to be able to use it again.
					gc.GetComponent<GameController>().spawnPointsFlags[locationID] = false;

					Destroy(gameObject);
					yield break;
				}

				yield return 0;
			}
		}
	}
}