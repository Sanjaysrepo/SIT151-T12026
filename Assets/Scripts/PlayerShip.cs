using UnityEngine;

public class PlayerShip : MonoBehaviour
{
    public GameObject bullets;
    public float health = 100.0f;
    public ShipGameMode gameMode;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject bullet = Instantiate(bullets, transform.position + new Vector3 (0.0f,0.05f,0.0f), transform.rotation);
            GetComponent<AudioSource>().Play();
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.position += new Vector3(-0.001f, 0.0f, 0.0f);
                
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.position += new Vector3(+0.001f, 0.0f, 0.0f);

        }

        if (Input.GetKey(KeyCode.W))
        {
            transform.position += new Vector3(0.0f, 0.001f, 0.0f);

        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.position += new Vector3(0.0f, -0.001f, 0.0f);

        }

        
    }

    void OnCollisionStay(Collision collisionInfo)
    {
        if (collisionInfo.gameObject.CompareTag("EnemyShip"))
        {
            health = health - 10.0f;
            Debug.Log("Health" + health);
            EnemyShip enemy = collisionInfo.gameObject.GetComponent<EnemyShip>();
            StartCoroutine(enemy.destroyActor(null));

            if (health <= 0.0f)
            {
                gameMode.gameOver = true;

                GetComponent<Collider>().enabled = false;
                GetComponent<SpriteRenderer>().enabled = false;
            }
        }
    }
}
