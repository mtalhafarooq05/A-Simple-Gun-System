using UnityEngine;

public class SmallBullet : BaseBullet
{
    [SerializeField] private int damage = 10;

     protected override void HandleHit(Collision collision)
    {
        //IDamageable target = collision.gameObject.GetComponent<IDamageable>();
      //  if (target != null)
       // {
       //     target.TakeDamage(damage);
       // }
    }

}
