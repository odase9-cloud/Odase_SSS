using UnityEngine;

public class PlayerPawn : Pawn
{
    private Transform tf;
    public override void Move(Vector3 direction)
    {
        float currentSpeed = moveSpeed;

        tf.position = tf.position + direction.normalized * currentSpeed * Time.deltaTime;
    }

    public override void Update()
    {
        
    }

    public override void Start()
    {
        tf = GetComponent<Transform>();
    }
}
