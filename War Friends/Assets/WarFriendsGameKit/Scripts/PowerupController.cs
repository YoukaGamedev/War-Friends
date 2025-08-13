using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WarFriends
{
	public class PowerupController : MonoBehaviour
	{
		private float slowmotionSpeed = 0.5f;       //half of normal speed
		private int lifetime = 10;					//powerup will be destroyed if player doesn't take it in time.
		private float creationTime;					//time of creation
		private int effectLenght = 5;				//effective time for the activated powerup

		void Start()
		{
			creationTime = Time.timeSinceLevelLoad;
		}

		public IEnumerator enablePowerupEffect()
		{
			//refill powerup lifetime
			creationTime = Time.timeSinceLevelLoad;

			float t = 0;
			while (t < effectLenght)
			{
				t += Time.deltaTime;

				//for now we only have one slow effect. we will (and you can) add new effetc here.
				PlayerCrosshair.powerupSpeedModifier = slowmotionSpeed;

				yield return 0;
			}

			if (t >= effectLenght)
			{
				//return to norlam
				PlayerCrosshair.powerupSpeedModifier = 1.0f;
				GameController.canSpawnPowerup = true;
				Destroy(gameObject);
			}

		}


		void Update()
		{
			if (Time.timeSinceLevelLoad > creationTime + lifetime)
			{
				print("Powerup destroyed!");
				GameController.canSpawnPowerup = true;
				Destroy(gameObject);
			}

		}

	}
}