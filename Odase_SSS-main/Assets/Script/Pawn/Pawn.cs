using UnityEngine;

public abstract class Pawn : MonoBehaviour
{
    public float moveSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {
      
    }
    

    // Update is called once per frame
    public abstract void Update();

    public abstract void Move(Vector3 direction);
}
