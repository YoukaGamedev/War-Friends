using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

namespace WarFriends
{
	public class GlobalInputManager : MonoBehaviour
	{
		/// <summary>
		/// This is the main player input controller for UI buttons inside the scene. We will process game start,
		/// restart, and going back to menu scene in here. Please notice that when the game is finished and we tap
		/// the Play-Again button, we also set a flag that starts the next round instantly without any need to touch on
		/// start button.
		/// </summary>

		public AudioClip tapSfx;
		public GameObject masterUIHolder;

		void Start()
		{
			//if this is a quick restart from a previous game, dont wait for player input on start button.
			if (PlayerPrefs.GetInt("FastStart") == 1)
			{
				//start the game immediately
				StartCoroutine(startTheGame());
			}
		}

		void Update()
		{
			//debug restart
			if (Input.GetKeyDown(KeyCode.R))
			{
				SceneManager.LoadScene(SceneManager.GetActiveScene().name);
			}
		}

		public void ClickOnPlayButton()
        {
			playSfx(tapSfx);
			StartCoroutine(startTheGame());
		}

		public void ClickOnPlayAgainButton()
		{
			PlayerPrefs.SetInt("FastStart", 1);
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}

		public void ClickOnMenuButton()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}


		/// <summary>
		/// Alternative start, by animating ui elements
		/// </summary>
		public IEnumerator startTheGame()
		{
			//Move UI elements
			masterUIHolder.GetComponent<Animator>().Play("MasterUIHolder");

			yield return new WaitForSeconds(1.5f);
			GameController.isGameStarted = true;

		}


		public void ClickOnMoreGamesButton()
        {
			Application.OpenURL("https://www.finalbossgame.com");
        }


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