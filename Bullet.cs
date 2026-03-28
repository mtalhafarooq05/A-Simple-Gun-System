using UnityEngine;

public abstract class BaseBullet : MonoBehaviour
{

    [SerializeField] protected float LifeTime = 3f;
    [SerializeField] protected Transform vfxHit;

    protected virtual void Start()
    {
        Destroy(gameObject, LifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandleHit(collision);
        if (vfxHit != null)
        {
            Instantiate(vfxHit, transform.position, Quaternion.identity);
        }
        BlastItem blastItem = collision.transform.GetComponent<BlastItem>();
        if (blastItem)
        {
            Debug.Log("Blasting");
            blastItem.Blast();
        }
        Destroy(gameObject);
    }

    protected abstract void HandleHit(Collision collision);
}