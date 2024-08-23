using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Player : MonoBehaviour
{
    public GameStart game;
    float t;
    public bool IsCount=false;
    public GameObject gameScreen;
    Vector3 pos;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (IsCount)
        {
            t += Time.deltaTime;
            transform.position = pos;
        }    
        if(t>0.6f)
        {
            IsCount = false;
            t = 0;
            if (game != null)
            {
                game.IsEnd = true;
                
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.tag=="Enemy")
        {
            IsCount=true;
            pos=transform.position;
                //var gameAnim = gameScreen.GetComponent<Animator>();
                //gameAnim.SetBool("IsShock", true);
            var gameAnim = GetComponent<Animator>();
                gameAnim.SetBool("IsShock", true);
            
        }
    }
}
