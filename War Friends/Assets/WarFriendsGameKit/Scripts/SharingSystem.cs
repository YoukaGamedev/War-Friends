#pragma warning disable 414

using UnityEngine;
using System.Collections;
using System;

namespace WarFriends
{
	public class SharingSystem : MonoBehaviour
	{
		/// <summary>
		/// Native share system only works on Android!
		/// You need to use "OpenURL" to be able to share on other platforms.
		/// player can take a screenshot from inside the game and share it via social apps to promote your game.
		/// </summary>

		public AudioClip cameraSfx;                                 //screenshot sfx
		private bool canTap = true;                                 //flag to prevent double share

		public void ClickOnShareButton()
        {
			StartCoroutine(ClickOnShareButtonCo());
        }

		public IEnumerator ClickOnShareButtonCo()
        {
			canTap = false;
			StartCoroutine(reactiveTap());
			playSfx(cameraSfx);

			string path = Application.persistentDataPath;
			string imageName = "gameshot.png";
			string fullPath = path + "/" + imageName;

#if UNITY_ANDROID
				ScreenCapture.CaptureScreenshot (imageName);
#endif

#if UNITY_IOS
				Application.CaptureScreenshot (imageName);
#endif

#if UNITY_EDITOR
			ScreenCapture.CaptureScreenshot(fullPath);
#endif

			yield return new WaitForSeconds(1.5f); //make sure our image has been saved.
			print("Save Completed!!");
			print(fullPath);

#if UNITY_ANDROID && !UNITY_EDITOR
				ShareImage(fullPath, GameController.gameTitle, GameController.gameTitle, "I'm enjoying " + GameController.gameTitle + " !!");
#endif
		}


		/// <summary>
		/// Shares the captured image with android Intents.
		/// </summary>
		public static void ShareImage(string imageFileName, string subject, string title, string message)
		{
			AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent");
			AndroidJavaObject intentObject = new AndroidJavaObject("android.content.Intent");

			intentObject.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
			intentObject.Call<AndroidJavaObject>("setType", "image/*");
			intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_SUBJECT"), subject);
			intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TITLE"), title);
			intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), message);

			AndroidJavaClass uriClass = new AndroidJavaClass("android.net.Uri");
			AndroidJavaObject fileObject = new AndroidJavaObject("java.io.File", imageFileName);
			AndroidJavaObject uriObject = uriClass.CallStatic<AndroidJavaObject>("fromFile", fileObject);

			bool fileExist = fileObject.Call<bool>("exists");
			Debug.Log("File exist : " + fileExist);
			// Attach image to intent
			if (fileExist)
				intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_STREAM"), uriObject);
			AndroidJavaClass unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject currentActivity = unity.GetStatic<AndroidJavaObject>("currentActivity");
			currentActivity.Call("startActivity", intentObject);

		}


		void playSfx(AudioClip _clip)
		{
			GetComponent<AudioSource>().clip = _clip;
			if (!GetComponent<AudioSource>().isPlaying)
			{
				GetComponent<AudioSource>().Play();
			}
		}


		/// <summary>
		/// Reactives the touch system.
		/// </summary>
		IEnumerator reactiveTap()
		{
			yield return new WaitForSeconds(2.0f);
			canTap = true;
		}
	}
}