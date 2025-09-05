using UnityEngine;

public class GuyScript : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public float flapStr = 10;
    public LogicScript logic;
    public bool guyIsAlive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true && guyIsAlive)
        {
            myRigidBody.linearVelocity = Vector2.up * flapStr;
        }

    }

    public void Die()
    {
        guyIsAlive = false;
        logic.gameOver();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Die();
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.layer == 6) // if it's on the game bound layer
        {
            Die();
        }
    }
}
