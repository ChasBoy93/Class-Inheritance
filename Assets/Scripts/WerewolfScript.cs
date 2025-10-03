using UnityEngine;

public class WerewolfScript : EnemyBase
{
    void Start()
    {
        AttackPlayer();
        base.AttackPlayer();
        Jumping();
    }

    public override void AttackPlayer()
    {
        print("Werewolf is attacking player");
    }
}
