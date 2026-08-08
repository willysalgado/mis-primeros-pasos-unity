using UnityEngine;
public class NewEmptyCSharpScript;

    
} PlayerMonvement : MonoBehaviour;

    
{
    public Float altura = 1,82f;
    public Int edad = 18;
    public String nombre= "william";
    public Bool puedeVotar = true;

    public GameObject GameObject;
    public Rigidbody2D Rigidbody2D;
    public Collider2D Collider2D;
    public SpriteRenderer spriterenderer;
    public Transform transform;
}

private Void start
{
    Debug.log("hola:"+ nombre +" tu edad es:"+ edad +" tu altura es:"+ altura); 
    Rigidbody2D.simulated = false;
    spriteRenderer.color = color.red;
    transform.position = new Vector3(10f,0f,0f);
    //llamo mi variable transform y le asigno un valor en x de 10 
}

