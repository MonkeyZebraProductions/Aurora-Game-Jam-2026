using UnityEngine;
using Map;
public class ElementPeg : MonoBehaviour
{
    [SerializeField]
    private float bounceMagnitude = 2f;

    [SerializeField]
    private Gradient AuroraGradient;
    [SerializeField]
    private Color auroraColor;

    [SerializeField]
    private ParticleSystem auroraBurst;

    [SerializeField]
    bool _emitParticle = true;

    private void Start()
    {
        Transform cameraTransform=Camera.main.transform;
        Vector2 relativePosition = Camera.main.WorldToScreenPoint(transform.position);
        auroraColor = AuroraGradient.Evaluate(MapClass.map(Screen.height, 0, 0, 1, relativePosition.y));
        ParticleSystem.MainModule burstModule = auroraBurst.main;
        burstModule.startColor = auroraColor;
        //auroraBurst.main = burstModule;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D rb2d = collision.rigidbody;
        Vector2 contactNormal = -collision.GetContact(0).normal.normalized;
        Debug.DrawLine(transform.position, transform.position + new Vector3(contactNormal.x, contactNormal.y, transform.position.z)*5f);
        rb2d.AddForce(contactNormal*bounceMagnitude,ForceMode2D.Impulse);
        if(_emitParticle)
        {
            Camera.main.backgroundColor = auroraColor;
            auroraBurst.Play();
        }
    }
}
