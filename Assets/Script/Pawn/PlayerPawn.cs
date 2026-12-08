using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerPawn : Pawn
{
    bool facingRight = true;
    private Transform tf;
    public override void Move(Vector3 direction)
    {
        float currentSpeed = moveSpeed;

        tf.position = tf.position + direction.normalized * currentSpeed * Time.deltaTime;

        if (direction.x > 0 && !facingRight) Flip();
        else if (direction.x < 0 && facingRight) Flip();
    }

    public override void Update()
    {

    }

    public override void Start()
    {
        tf = GetComponent<Transform>();
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

}
