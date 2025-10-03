using UnityEngine;

public class ElfScript : EnemyBase
{
    void Start()
    {
        print(gameObject.name);
        AttackPlayer();
        Jumping();
    }
}
