using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FlareProjectile : MonoBehaviour
{
    public float damage = 1f;
    public float burnTime = 8f;
    public float fadeTime = 2f;
    public Light flareLight;
    public float lightIntensity = 6f;
    public GameObject hitEffectPrefab;

    private Rigidbody rb;
    private float timer;
    private bool hasHit;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (flareLight != null)
        {
            flareLight.intensity = lightIntensity;
        }
    }

    public void Launch(Vector3 velocity)
    {
        rb.linearVelocity = velocity;
    }

    void Update()
    {
        timer += Time.deltaTime;

        float fadeStart = burnTime - fadeTime;
        if (flareLight != null && timer > fadeStart)
        {
            float t = (timer - fadeStart) / fadeTime;
            flareLight.intensity = Mathf.Lerp(lightIntensity, 0f, t);
        }

        if (timer >= burnTime)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasHit)
        {
            return;
        }
        hasHit = true;

        ShadowEntity entity = collision.collider.GetComponentInParent<ShadowEntity>();
        if (entity != null)
        {
            entity.TakeDamage(damage);
        }

        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
        }

        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
    }
}