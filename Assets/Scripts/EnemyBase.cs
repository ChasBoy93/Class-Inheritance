using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public virtual void AttackPlayer()
    {
        print("Enemy is attacking player");
    }

    public virtual void Jumping()
    {
        print(gameObject.name + " is jumping");
    }
}
