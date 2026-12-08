using UnityEngine;

public class PokeController : Controller
{
    public Transform target;

    public override void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            target = player.transform;
        }
        else
        {
            Debug.LogError("EnemyController: No GameObject tagged Player found!");
        }
    }

    public override void MakeDecisions()
    {
        if (target == null || pawn == null)
            return;

        Vector3 direction = target.position - pawn.transform.position;

        if (direction.sqrMagnitude > 0.01f)
        {
            pawn.Move(direction.normalized);
        }
    }

    public override void Update()
    {
        base.Update();
    }
}
