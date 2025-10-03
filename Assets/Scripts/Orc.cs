using UnityEngine;

public class Orc : MonoBehaviour
{

    public virtual void AttackPlayer()
    {
        print(gameObject.name + " is attacking the player");
    }
} 
