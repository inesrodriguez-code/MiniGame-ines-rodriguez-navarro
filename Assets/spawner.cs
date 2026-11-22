using NUnit.Framework.Internal.Commands;
using Unity.VisualScripting;
using UnityEngine;

public class spawner : MonoBehaviour
{

    public Rigidbody prefabCube;
    int numRows = 0;
    int gapControl = 0;
    int numCubes = 14;
    int gap = 0;
    int cubeNumber = 1;


    void Start()
    {
        gap = Random.Range(1, numCubes);
        Invoke("SpawnRow", 5f);
    }

    void SpawnCube(Vector3 pos)
    {
        gapControl++;

        if (gapControl == numCubes)
        {
            gapControl = 1;
            gap = Random.Range(1, numCubes);
        }

        Rigidbody prefab = Instantiate(prefabCube, pos, Quaternion.identity);

        if (cubeNumber < numCubes)
            cubeNumber++;
       
        else cubeNumber = 1;

        if (cubeNumber == gap)
            Destroy(prefab.gameObject, 0f);
    }

    void SpawnRow()
    {

        if (numRows < 5)
        {
            float posX = -10.65f;
            float posY = 14.89f;
            float posZ = 22.82f;

            Vector3[] enemyPositions = new Vector3[numCubes];

            for (int a = 0; a < numCubes; a++)
            {
                enemyPositions[a] = new Vector3(posX, posY, posZ);
                posX = posX + 1.7f;
            }

            for (int i = 0; i < numCubes; i++)
            {
                SpawnCube(enemyPositions[i]);
            }

            numRows++;
            Invoke("SpawnRow", 5f);
        }
    }
}
