using UnityEngine;

public class MoviPlayer : MonoBehaviour
{
    public float speed = 10f;

    void Start()
    {
        
    }

   
    void Update()
    {

        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");
        
        Vector3 movimiento = new Vector3(h, 0f,v);

        transform.Translate(movimiento*speed*Time.deltaTime);



    }
}
