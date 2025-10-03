using UnityEngine;

public class GoblinScrpit : EnemyBase
{
    void Start()
    {
        AttackPlayer();
        Jumping();
    }
    public override void AttackPlayer()
    {
        print("Goblin is attacking player");
    }
}
