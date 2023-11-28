using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    // logic manager script
    public LogicScript logic;

    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.Find("LogicManager").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // collision
    void OnCollisionEnter(Collision col){
        if(col.gameObject.tag == "Bullet"){
            Debug.Log("Ahhh! I am hit by a bullet!");
            logic.ReduceHP();
        }
    }
}
