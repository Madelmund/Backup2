using UnityEngine;

public class PlayerSpawnPoint : MonoBehaviour
{

    private void Start()
    {
        string targetSpawn = Door.SpawnPoint;
        //only checks for the string attached to it and will count it as false if missing
        //verifies items before using them
        if (!string.IsNullOrEmpty(targetSpawn))
        {
            GameObject spawnObj = GameObject.Find(targetSpawn);
            if (spawnObj != null)
            {
                transform.position = spawnObj.transform.position;
            }
            Door.SpawnPoint = null;
        }
    }

}
