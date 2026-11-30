using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class AnimatedKelpUrchin : MonoBehaviour
{
    public int numUrchins;
    public Urchin urchinPrefab;

    public int boneCount;
    public Transform[] bones;

    List<Urchin> urchins;


    public float amplitude;
    public float speed;
    public float frequency;
    public Vector3 direction;
    private Vector3 tangentDirection;
    
    public Vector3 GetKelpPosition(float t)
    {
        float boneT = t * (boneCount - 1);
        int firstBoneIndex = (int)(t * (boneCount - 1));
        int secondBoneIndex = Mathf.Min(firstBoneIndex + 1, boneCount - 1);
        
        return Vector3.Lerp(bones[firstBoneIndex].position, bones[secondBoneIndex].position, boneT - firstBoneIndex);
    }

    private void Start()
    {
        urchins = new List<Urchin>();
        for (int i = 0; i < numUrchins; i++)
        {
            AddRandomUrchin();
        }
        
        tangentDirection = Vector3.Cross(direction, Vector3.up).normalized;
    }

    void AddRandomUrchin()
    {
        Urchin urchin = Instantiate(urchinPrefab, GetKelpPosition(Random.Range(0, 1)), Quaternion.identity);
        urchins.Add(urchin);
        urchin.kelp = this;
        urchin.Init();
    }

    private void Update()
    {
        for (int i = urchins.Count; i < numUrchins; i++)
        {
            AddRandomUrchin();
        }

        for (int i = urchins.Count - 1; i >= numUrchins; i--)
        {
            Urchin urchin = urchins[i];
            urchins.Remove(urchin);
            #if UNITY_EDITOR
            DestroyImmediate(urchin.gameObject); 
#else
            Destroy(urchin.gameObject);
            #endif
        }

        UpdateKelp();
    }

    void UpdateKelp()
    {
        for (int i = 0; i < boneCount; i++)
        {
            float angle = amplitude * Mathf.Sin(Vector3.Dot(direction, bones[i].position) * frequency * Time.time * speed);
            bones[i].rotation = Quaternion.AngleAxis(angle, tangentDirection);
        }
    }
}