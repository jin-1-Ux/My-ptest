using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    private float h = 0;
    private float v = 0;
    public Rigidbody2D RB;
    public SpriteRenderer sr;
    void Update()
    {
        Move();
    }

    public void Move()
    {
        h = Input.GetAxisRaw("Horizontal");
        //v = Input.GetAxisRaw("Vertical");
        v = 1.5f ;
        RB.velocity = new Vector2(h * speed, RB.velocity.y);

        if (h != 0)
        {
            if (h < 0) { sr.flipX = true; }
            else
            {
                sr.flipX = false;
            }
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            RB.velocity = new Vector2(RB.velocity.x, v * speed);
        }
    
      
        
        

    }

}
