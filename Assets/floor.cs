using UnityEngine;

public class floor : MonoBehaviour
{

    private void OnCollisionEnter(Collision collision)
    {

        Material changeSquareColour = collision.rigidbody.GetComponent<Renderer>().material;
        changeSquareColour.color = Color.yellowGreen;
        Destroy(collision.gameObject, 1.5f);

    }

   
}
