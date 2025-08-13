using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace WarFriends
{
	public class PlayerCrosshair : MonoBehaviour
	{
		/// <summary>
		/// This class handles crosshair movement on the scene, and also manages player shoot events.
		/// To make the game enjoyable, we are using some random point beside the enemy positions as target for our crosshair.
		/// When the crosshair reaches to a target, it will look for a new one. 
		/// As player shoots more enemies, the movement speed of crosshair also increases to make the aiming/shooting harder. 
		/// When player hits an enemy, he also receives some bonus time.
		/// </summary>

		[Range(1, 5)]
		public float crosshairSpeed = 2.0f;                     //public and adjustable crosshair move speed
		public static float crosshairMoveSpeed = 2.5f;          //static and fixed. Please do not edit this.
		public static float crosshairSpeedModifier = 1;         //static and fixed. Please do not edit this.
		public static float powerupSpeedModifier = 1;           //powerup slow effect
		public static float targetReachThreshold = 0.1f;        //crosshair will look for a new target when distance to current one is lesser than this
		public static float additionalTime = 1.4f;              //prize time for corrct hits
		public static bool isPowerupActive;                     //true if any powerup is active at the moment

		//reference to prefab game objects
		public GameObject redFader;
		public GameObject splashEffect;
		public GameObject dustEffect;
		public GameObject resultPanel;

		//private references/flags
		private bool isMoving;
		private bool canShoot;
		private GameObject gc;                      //reference to game controller
		public GameObject tapEffect;                //reference to prefab

		//random movement settings
		private Vector3 targetPoint;
		private Vector3 previousPosition;

		//shooting and raycast settings
		private RaycastHit hitInfo;
		private Ray ray;

		//Audioclips
		public AudioClip shootSfx;
		public AudioClip hitSfx;
		public AudioClip powerupSfx;

		/// <summary>
		/// Init
		/// </summary>
		void Awake()
		{
			isMoving = false;
			isPowerupActive = false;
			canShoot = true;
			targetPoint = new Vector3(0, 0, 0);
			previousPosition = transform.position;
			crosshairSpeedModifier = 1;
			gc = GameObject.FindGameObjectWithTag("GameController");
		}

		/// <summary>
		/// FSM
		/// </summary>
		void Update()
		{
			if (!GameController.isGameStarted || GameController.isGameFinished)
			{
				return;
			}

			//move the crosshair inside the scene
			StartCoroutine(moveCrosshair());

			//shoot routine
			if (Input.GetMouseButtonDown(0) && canShoot)
			{
				canShoot = false;
				crosshairMoveSpeed = 0.5f;
				GetComponent<AudioSource>().PlayOneShot(shootSfx);
				StartCoroutine(reactiveShoot());

				//cast a ray from the current crosshair position towards the background to hit possible targets
				ray = new Ray(transform.position, new Vector3(0, 0, 1));
				Debug.DrawRay(ray.origin, ray.direction * 10, Color.yellow);

				if (Physics.Raycast(ray, out hitInfo))
				{
					GameObject objectHit = hitInfo.transform.gameObject;
					switch (objectHit.tag)
					{
						case "Enemy":

							//play sfx
							GetComponent<AudioSource>().PlayOneShot(hitSfx);
							print("We hit " + objectHit.name + ". Hit Position: " + transform.position);

							//create color splash effect
							GameObject splash = Instantiate(splashEffect, transform.position + new Vector3(0, 0, -0.1f), Quaternion.Euler(0, 180, 0)) as GameObject;
							splash.name = "Splash";
							splash.transform.parent = objectHit.transform;

							//set new stats
							GameController.availableGameTime += additionalTime;
							GameController.correctHits++;
							gc.GetComponent<GameController>().updateScore();
							GameController.streak++;

							//destroy already in-game result panels
							GameObject[] rps = GameObject.FindGameObjectsWithTag("ShootResult");
							if (rps.Length > 0)
							{
								foreach (GameObject r in rps)
									Destroy(r);
							}

							//create result panel
							Vector3 cp;
							if (objectHit.transform.position.x > 0)
								cp = objectHit.transform.position + new Vector3(-1.5f, 0, -0.25f);
							else
								cp = objectHit.transform.position + new Vector3(1.5f, 0, -0.25f);

							GameObject rp = Instantiate(resultPanel, cp, Quaternion.Euler(0, 0, 0)) as GameObject;
							rp.name = "ResultPanel";
							rp.GetComponent<ShootResultController>().uiScore = GameController.enemyHitPrize * GameController.streak;
							rp.GetComponent<ShootResultController>().uiTime = additionalTime;
							rp.GetComponent<ShootResultController>().uiStreak = GameController.streak;

							break;

						case "Background":
							print("We hit " + objectHit.name + ". Hit Position: " + transform.position);
							GameObject dust = Instantiate(dustEffect, transform.position + new Vector3(0, 0, -0.1f), Quaternion.Euler(0, 180, 0)) as GameObject;
							dust.name = "Dust";
							GameObject rf = Instantiate(redFader, new Vector3(0, 0, 2), Quaternion.Euler(0, 0, 0)) as GameObject;
							rf.name = "RedFader";
							GameController.availableGameTime -= 1;
							GameController.streak = 0;
							break;

						case "Powerup":
							GetComponent<AudioSource>().PlayOneShot(powerupSfx);
							print("We hit " + objectHit.name + ". Hit Position: " + transform.position);
							GameObject d = Instantiate(dustEffect, transform.position + new Vector3(0, 0, -0.1f), Quaternion.Euler(0, 180, 0)) as GameObject;
							d.name = "Dust";

							objectHit.GetComponent<BoxCollider>().enabled = false;
							objectHit.GetComponent<Renderer>().enabled = false;

							StartCoroutine(objectHit.GetComponent<PowerupController>().enablePowerupEffect());
							break;
					}
				}
			}

		}


		/// <summary>
		/// Moves the crosshair inside the scne towards the given target. Targets can be exact enemy positions or some random positions 
		/// inside the scene.
		/// </summary>
		IEnumerator moveCrosshair()
		{
			if (isMoving)
				yield break;
			isMoving = true;

			targetPoint = getNewTarget();
			float distance = Vector3.Distance(previousPosition, targetPoint);
			float speedCoef = 1 / distance; //move with constant speed

			//change crosshair move speed as player hits more target - To make the game harder
			crosshairSpeedModifier = 1 + (GameController.correctHits / 25.0f);

			float t = 0;
			while (t < 1)
			{

				t += Time.deltaTime * crosshairMoveSpeed * speedCoef * crosshairSpeed * crosshairSpeedModifier * powerupSpeedModifier;
				transform.position = new Vector3(Mathf.Lerp(previousPosition.x, targetPoint.x, t),
													Mathf.Lerp(previousPosition.y, targetPoint.y, t),
													0);

				//print ("Disance to target = " + Vector3.Distance (transform.position, targetPoint));
				if (Vector3.Distance(transform.position, targetPoint) <= targetReachThreshold)
				{
					//print ("Reached to the target. Changing...");
					yield return new WaitForEndOfFrame();
					previousPosition = targetPoint;
					isMoving = false;
					yield break;
				}

				yield return 0;
			}
		}


		Vector3 getNewTarget()
		{
			//new target point
			Vector3 tp = new Vector3(0, 0, 0);

			//a random target point
			float rndX, rndY;
			rndX = Random.Range(-3.5f, 3.5f);
			rndY = Random.Range(-2.0f, 6.0f);

			//check if there is any enemy inside the scene
			GameObject[] enemiesInScene;
			enemiesInScene = GameObject.FindGameObjectsWithTag("Enemy");
			GameObject targetEnemy = null;
			Vector3 targetEnemyPoint = new Vector3(0, 0, 0);
			if (enemiesInScene.Length > 0)
			{
				//we have at least 1 enemy inside the scene. So we select a random enemy and save its position to move towards.
				targetEnemy = enemiesInScene[Random.Range(0, enemiesInScene.Length)];
				targetEnemyPoint = targetEnemy.transform.position;
			}

			if (Random.value > 0.65f)
				tp = new Vector3(rndX, rndY, 0);
			else
				tp = targetEnemyPoint;

			//print ("New target: " + tp);

			return tp;
		}


		IEnumerator reactiveShoot()
		{
			yield return new WaitForSeconds(0.25f);
			crosshairMoveSpeed = 2.5f;
			canShoot = true;
		}


		/// <summary>
		/// Plays the given sfx clip.
		/// </summary>
		void playSfx(AudioClip _clip)
		{
			GetComponent<AudioSource>().clip = _clip;
			if (!GetComponent<AudioSource>().isPlaying)
			{
				GetComponent<AudioSource>().Play();
			}
		}

	}

}