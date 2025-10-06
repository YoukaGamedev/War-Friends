using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace WarFriends
{
	public class GameController : MonoBehaviour
	{
		/// <summary>
		/// Main game controller class which handles enemy spawning, event management, updating UI information including
		/// player time, score and streak, checking for gameover condition and showing gameover panel when the game is finished.
		/// We also control most static flags in this class. 
		/// Hint: If you want to make the game easier/harder, you need to change the following parameters:
		/// - spawnDelay
		/// - PlayerCrosshair.crosshairSpeed
		/// - PlayerCrosshair.additionalTime
		/// </summary>

		//These two strings are used when player uses the sharing function of the game to share an screenshot with
		//an attached description text.
		public static string gameTitle = "War Friends!";
		public static string packageName = "com.yourcompany.gametitle";

		//static flags	
		public static bool isGameStarted;                   //will be true when the game starts
		public static bool isGameFinished;                  //will be true when the game is finished
		public static bool isGameOver;                      //will be true when the game is completely over
		public static bool canSpawnEnemy;
		public static float spawnDelay = 0.70f;             //hpw fast enemies should spawn
		public static int streak;                           //number of correct hits in a row
		public static int score;                            //player score for this round
		public static int correctHits;                      //total number of corect hits on enemies
		public static int enemyHitPrize = 100;              //base prize for hitting an enemy

		public static float totalGameTime = 15.0f;          //fixed
		public static float availableGameTime;

		//Game object references
		public Image timerBar;
		public Text timerText;
		public Text uiScore;
		public GameObject uiStreak;
		public GameObject uiGameoverPanel;
		public Text uiGameoverRoundScore;
		public Text uiGameoverBestScore;
		public GameObject uiGameoverNewBestScore;

		//Enemy spawn points & prefab
		public GameObject enemyPrefab;
		public GameObject[] spawnPoints;
		public bool[] spawnPointsFlags;
		private int spawnPointID;

		//powerup settings
		public bool enablePowerup = true;           //set to true of you want to use powerups inside the game
		private float powerupSpawnTime;
		public static bool canSpawnPowerup;
		public GameObject powerupPrefab;
		public GameObject[] powerupSpawnPoints;


		/// <summary>
		/// Init
		/// </summary>
		void Awake()
		{
			streak = 0;
			score = 0;
			correctHits = 0;
			//powerupSpawnTime = Random.Range (15f, 25f);
			powerupSpawnTime = Random.Range(3, 5);
			isGameStarted = false;
			isGameFinished = false;
			canSpawnEnemy = true;
			isGameOver = false;
			canSpawnPowerup = false;
			availableGameTime = totalGameTime;
			spawnPointsFlags = new bool[spawnPoints.Length];

			//enable powerup spawning
			StartCoroutine(resetPowerupSpawning(powerupSpawnTime));

			//UI
			uiGameoverPanel.SetActive(false);
			uiGameoverNewBestScore.SetActive(false);
		}


		/// <summary>
		/// We use start function to check if player is using quick-restart from a previous game 
		/// or using the save-me button to watch an ad and revive the last game.
		/// </summary>
		IEnumerator Start()
		{
			//if we are quickly starting a new game after losing the last one
			if (PlayerPrefs.GetInt("FastStart") == 1)
			{
				isGameStarted = true;
				yield return new WaitForSeconds(0.2f);
				PlayerPrefs.SetInt("FastStart", 0);
			}

			//if we've used the saveme button after previous game was finished
			if (PlayerPrefs.GetInt("UsedSaveMe") == 1)
			{
				score = PlayerPrefs.GetInt("OldScore");
				yield return new WaitForSeconds(0.2f);
				PlayerPrefs.SetInt("UsedSaveMe", 0);
			}
		}


		/// <summary>
		/// Finite state machine
		/// </summary>
		void Update()
		{
			//if game is finished, show the gameover panel
			if (isGameFinished)
			{
				StartCoroutine(showGameoverPanel());
			}

			//if game has started but is not finished yet, keep spawning new enemies.
			//aslo update game timer.
			if (!isGameFinished && isGameStarted)
			{
				spawnEnemy();
				manageGameTimer();
			}

			if (!isGameFinished && isGameStarted && enablePowerup)
			{
				StartCoroutine(spawnPowerup());
			}

			if (!isGameFinished)
				updateUI();

		}


		/// <summary>
		/// Create a new enemy and place it on a correct location inside the scene.
		/// </summary>
		void spawnEnemy()
		{
			if (!canSpawnEnemy)
				return;
			canSpawnEnemy = false;

			//get a correct (free) position for this enemy
			int locID = getNewSpawnPointID();

			//if we have found a position...
			if (locID != -1)
			{

				//create an enemy in a free position
				GameObject enemy = Instantiate(enemyPrefab, spawnPoints[locID].transform.position, Quaternion.Euler(0, 0, 0)) as GameObject;
				enemy.name = "Enemy";
				enemy.GetComponent<EnemyController>().locationID = locID;
				StartCoroutine(reactiveEnemySpawn(spawnDelay));

			}
			else
			{

				//look for a new position id
				StartCoroutine(reactiveEnemySpawn(0));
				//return;
			}
		}


		/// <summary>
		/// Create a new powerup and place it on a correct location inside the scene.
		/// </summary>
		IEnumerator spawnPowerup()
		{
			if (!canSpawnPowerup)
				yield break;
			canSpawnPowerup = false;

			yield return new WaitForSeconds(3);

			//get a random position for this powerup
			GameObject powerup = Instantiate(powerupPrefab, powerupSpawnPoints[Random.Range(0, powerupSpawnPoints.Length)].transform.position, Quaternion.Euler(0, 180, 0)) as GameObject;
			powerup.name = "PowerUp";
		}


		/// <summary>
		/// Update player score based on the current sreak bonus
		/// </summary>
		public void updateScore()
		{
			score += enemyHitPrize + (streak * enemyHitPrize);
		}


		/// <summary>
		/// Show player information on UI
		/// </summary>
		void updateUI()
		{
			uiScore.text = "" + score.ToString();
			uiStreak.GetComponent<TextMesh>().text = "x" + streak.ToString();
		}


		/// <summary>
		/// Show game timer bar on UI.
		/// if gametimer is lesser than 0, the game is finished.
		/// </summary>
		void manageGameTimer()
		{
			if (availableGameTime > totalGameTime)
				availableGameTime = totalGameTime;

			if (availableGameTime <= 0.05f)
			{
				availableGameTime = 0;
				print("Ran out of time!");
				isGameFinished = true;
				return;
			}

			availableGameTime -= Time.deltaTime;

			//timerBar.transform.localScale = new Vector3(availableGameTime / totalGameTime, 1, 1);
			timerBar.fillAmount = availableGameTime / totalGameTime;

			//timerText.GetComponent<TextMesh>().text = "0:" + ((int)availableGameTime).ToString();
			timerText.text = "0:" + ((int)availableGameTime).ToString();
		}


		/// <summary>
		/// Randomly select one of available spawnPoints and check if it is free.
		/// if true it will be returned as locationID.
		/// if false, we will search again.
		/// </summary>
		public int getNewSpawnPointID()
		{
			int id = Random.Range(0, spawnPoints.Length);

			//check if this id is free
			if (!spawnPointsFlags[id])
			{
				spawnPointsFlags[id] = true;
				return id;
			}
			else
				return -1;
		}


		/// <summary>
		/// Enable this controller to spawn a new enemy again.
		/// </summary>
		IEnumerator reactiveEnemySpawn(float d)
		{
			yield return new WaitForSeconds(d);
			canSpawnEnemy = true;
		}


		public IEnumerator resetPowerupSpawning(float d)
		{
			yield return new WaitForSeconds(d);
			canSpawnPowerup = true;
			print("canSpawnPowerup: " + canSpawnPowerup);
		}


		/// <summary>
		/// When the game is over, we show the gameover panel which itself shows the current/best player scores
		/// and also give the player a few options to start a new game, share the result, or watch an Ad and revive to continue the game.
		/// </summary>
		IEnumerator showGameoverPanel()
		{
			if (isGameOver)
				yield break;
			isGameOver = true;

			//get best score (saved in playerprefs)
			int bestScore = PlayerPrefs.GetInt("BestScore");

			//save best score
			if (bestScore < score)
			{
				PlayerPrefs.SetInt("BestScore", score);
				bestScore = score;
				uiGameoverNewBestScore.SetActive(true);
			}

			//set data on UI
			uiGameoverRoundScore.text = score.ToString();
			uiGameoverBestScore.text = bestScore.ToString();
			ScoreManagerGINVO.Instance.SubmitPlayerScore(score);

			//bring in the gameover panel
			uiGameoverPanel.SetActive(true);
			uiGameoverPanel.GetComponent<Animator>().Play("HopIn");

			
		}

		/// <summary>
		/// Plays the sfx.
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