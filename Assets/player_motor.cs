using UnityEngine;
using UnityEngine.InputSystem;

public class player_motor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Vector2 direction;
    public float speed = 10;
    private void Start()
    {

    }

    // Update is called once per frame
    private void Update()
    {
        transform.position += new Vector3(direction.x, direction.y, 0) * Time.deltaTime * speed;

    }
    private void OnMove(InputValue Value)
    {
        //Debug.Log("Move");
        //Debug.Log(value.Get<Vector2>()):
        direction = Value.Get<Vector2>();
        


    }

}
