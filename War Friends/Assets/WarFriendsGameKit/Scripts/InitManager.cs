using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WarFriends
{
	public class InitManager : MonoBehaviour
	{
		/// <summary>
		/// We need to use this loader to init the AdManager singleton 
		/// </summary>

		IEnumerator Start()
		{
			yield return new WaitForSeconds(0.1f);
			SceneManager.LoadScene("Game");
		}
	}
}
