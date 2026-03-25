using System.Collections;
using UnityEngine;

public class EnemyShip : MonoBehaviour
{
    public RuntimeAnimatorController explosion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0.0f, -0.0005f, 0.0f);

        if(transform.position.y < -4.0f)
        {
            Destroy(this.gameObject);
        }
    }

   public IEnumerator destroyActor (GameObject bullet)
    {
        if (bullet != null)
        {
            Destroy(bullet);
        }
        GetComponent<Collider>().enabled = false;
        GetComponent<Animator>().runtimeAnimatorController = explosion;
        yield return new WaitForSeconds(2.0f);
        Destroy(this.gameObject);
    }

    private void OnCollisionStay(Collision collisionInfo)
    {
         if (collisionInfo.gameObject.CompareTag("Bullet"))
        {
            StartCoroutine(destroyActor(collisionInfo.gameObject));
        }
    }


}
