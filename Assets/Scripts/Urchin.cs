using UnityEngine;

public class Urchin : MonoBehaviour
{
    public AnimatedKelpUrchin kelp;

    public float speed;
    public float t;
    public float maxHeight;

    private float randomSeed;
    private bool climbing;

    public void Init()
    {
        randomSeed = Random.Range(0, 100);
        maxHeight = Random.Range(0, 1f);
        climbing = true;
    }

    private void Update()
    {
        t += speed * Time.deltaTime;
        if (t > maxHeight || !climbing)
        {
            climbing = false;
            Fall();
        }
        else if (t < 0 || climbing)
        {
            climbing = true;
            Climb();
        }
    }

    void Climb()
    {
        t += speed * Time.deltaTime;

        float randomAngle = Mathf.PerlinNoise1D(t + randomSeed);
        Vector3 dir = Quaternion.AngleAxis(randomAngle, Vector3.up) * Vector3.right; 
        transform.position = kelp.GetKelpPosition(t) + dir * Mathf.PerlinNoise1D(t + randomSeed) * 0.1f;
    }

    void Fall()
    {
        transform.position -= Vector3.up * speed * 2 * Time.deltaTime;
        t = transform.position.y / maxHeight;
        
        float randomAngle = Mathf.PerlinNoise1D(t + randomSeed);
        Vector3 dir = Quaternion.AngleAxis(randomAngle, Vector3.up) * Vector3.right;
        transform.position += dir * 0.3f * Mathf.Sin(Time.time * 0.3f);
    }
}