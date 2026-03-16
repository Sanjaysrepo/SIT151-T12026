using UnityEngine;

public class Bullet : MonoBehaviour
{

    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0.0f, speed, 0.0f);

        if(transform.position.y > 6.0f)
        {
            Destroy(this.gameObject);
        }
    }
}
