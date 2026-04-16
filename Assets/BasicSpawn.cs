using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct LetterMeshPair
{
    public char key;
    public Mesh value;
}

public class BasicSpawn : MonoBehaviour
{

    public float Speed = 1.0f;
    public List<Mesh> LetterMeshList;

    private const float rightBound = 1.0f;
    private const float leftBound = -1.0f;
    private float originalX;
    private float movX = 1.0f;


    private void Start()
    {
        originalX = gameObject.transform.position.x;
    }

    private void Update()
    {
        float currX = gameObject.transform.position.x;

        if (currX + movX > originalX + rightBound || currX + movX < originalX + leftBound)
        {
            movX = -movX;
        }

        gameObject.transform.Translate(new Vector3(movX, 0, 0) * Speed * Time.deltaTime);
    }

    public GameObject SpawnWrongLetter(char letter)
    {
        GameObject toSpawn = new GameObject("Letter_" + letter);

        int letterIndex = char.ToUpper(letter) - 'A';
        if (LetterMeshList != null && letterIndex >= 0 && letterIndex < LetterMeshList.Count)
        {
            toSpawn.AddComponent<MeshFilter>();
            toSpawn.AddComponent<MeshRenderer>();
            toSpawn.AddComponent<MeshCollider>();
            toSpawn.AddComponent<Rigidbody>();
            toSpawn.AddComponent<LetterStopOnLetterContact>();
            toSpawn.GetComponent<MeshFilter>().mesh = LetterMeshList[letterIndex];
            toSpawn.GetComponent<MeshCollider>().sharedMesh = LetterMeshList[letterIndex];
            toSpawn.GetComponent<MeshCollider>().convex = true;
            toSpawn.GetComponent<MeshCollider>().isTrigger = false;
            toSpawn.GetComponent<MeshRenderer>().material = new Material(Shader.Find("Standard"));
            toSpawn.GetComponent<MeshRenderer>().material.color = Random.ColorHSV();
            toSpawn.GetComponent<Rigidbody>().useGravity = true;
            toSpawn.GetComponent<Rigidbody>().mass = 0.1f;
            toSpawn.transform.localScale = Vector3.one * 0.75f;
            toSpawn.transform.rotation = Quaternion.Euler(0, Random.Range(180, 360), 0);
        }
        else
        {
            Debug.Log("LetterMeshList is null or does not contain the letter: " + letter);
            Destroy(toSpawn);
            return null;
        }

        if (toSpawn == null)
        {
            Debug.Log("toSpawn is null");
            return null;
        }
        GameObject spawned = Instantiate(toSpawn, gameObject.transform);
        spawned.transform.SetParent(null);
        return spawned;
    }

}
