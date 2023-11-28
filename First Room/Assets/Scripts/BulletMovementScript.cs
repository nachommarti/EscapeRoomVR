using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletMovementScript : MonoBehaviour
{
    // speed
    public float moveSpeed = 10.0f;

    // gun
    private GameObject gun;

    // lifetime
    public float lifeTime = 3.0f;
    private float elapsedTime = 0.0f;

    // rigid body
    public Rigidbody bulletRB;

    // Start is called before the first frame update
    void Start()
    {
        // reference to gun
        gun = GameObject.Find("Gun");

        // give rigid body an initial speed
        bulletRB.velocity = gun.transform.up * moveSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        // movement (Vector3.forward is just an alias of Vector3(0, 0, 1))
        // transform.position += Vector3.forward * moveSpeed * Time.deltaTime;
        // transform.position += gun.transform.up * moveSpeed * Time.deltaTime;

        // lifetime
        elapsedTime += Time.deltaTime;
        if(elapsedTime >= lifeTime)
            Destroy(gameObject);
    }
}
