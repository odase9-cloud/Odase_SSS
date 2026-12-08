using UnityEngine;

public class PlayerController : Controller
{
    public KeyCode moveForwardKey;
    public KeyCode moveBackwardKey;
    public KeyCode moveLeftKey;
    public KeyCode moveRightKey;
    public override void MakeDecisions()
    {
        if (Input.GetKey(moveForwardKey))
        {
            pawn.Move(pawn.transform.up);
        }
        if (Input.GetKey(moveBackwardKey))
        {
            pawn.Move(-pawn.transform.up);
        }
        if (Input.GetKey(moveLeftKey))
        {

            pawn.Move(pawn.transform.right);
        }
        if (Input.GetKey(moveRightKey))
        {

            pawn.Move(-pawn.transform.right);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
    }
}
