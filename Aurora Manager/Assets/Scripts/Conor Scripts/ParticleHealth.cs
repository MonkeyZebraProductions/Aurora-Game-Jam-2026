using UnityEngine;
using UnityEngine.Events;

public class ParticleHealth : MonoBehaviour
{
    float ParticleHitCount;

    [SerializeField]
    float damage = 1.0f;

    public UnityEvent OnDeathEvent;
    private AudioSource hitSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ParticleHitCount = FindAnyObjectByType<KPRotator>().KPIndex*3;
        hitSound = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ParticleHitCount -= damage;
        if(hitSound != null) hitSound.Play();
        if(ParticleHitCount <= 0)
        {
            Destroy(gameObject);
            OnDeathEvent.Invoke();
        }
    }
}
