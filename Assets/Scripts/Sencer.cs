using UnityEngine;

public class Sencer : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    bool isGrounded = false;


    private void OnTriggerExit2D(Collider2D collision)
    {
        if(((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            isGrounded = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            isGrounded = true;
        }
    }

    public bool ChackGround()
    {
        return isGrounded;
    }
}

