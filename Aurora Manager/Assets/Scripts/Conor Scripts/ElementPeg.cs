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

    [SerializeField]
    private GameObject singleMolecule, doubleMolecule;

    private bool _setActiveDouble;

    private Renderer[] renderers;

    [Header("Vibration Variables")]
    [SerializeField]
    float vibrationSpeed = 5.0f;
    [SerializeField]
    float vibrationIntensity = 0.1f;
    private void Start()
    {
        Transform cameraTransform=Camera.main.transform;
        Vector2 relativePosition = Camera.main.WorldToScreenPoint(transform.position);
        float gradientPosition = MapClass.map(Screen.height, 0, 0, 1, relativePosition.y);
        auroraColor = AuroraGradient.Evaluate(gradientPosition);
        ParticleSystem.MainModule burstModule = auroraBurst.main;
        burstModule.startColor = auroraColor;
        _setActiveDouble = gradientPosition > 0.75f && gradientPosition < 0.95f;
        if (doubleMolecule != null)
        {
            doubleMolecule.SetActive(_setActiveDouble);
            doubleMolecule.transform.Rotate(new Vector3(0, 0, Random.Range(0, 360)));
        }
        if (singleMolecule != null) singleMolecule.SetActive(!_setActiveDouble);

        renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            renderer.material.color = auroraColor;
        }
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

    private void Update()
    {
        Vector3 vibPosition = vibrationIntensity * new Vector3(
            Mathf.PerlinNoise(vibrationSpeed * Time.time, 1),
            Mathf.PerlinNoise(vibrationSpeed * Time.time, 2),
            Mathf.PerlinNoise(vibrationSpeed * Time.time, 3));

        if(_setActiveDouble)
        {
            if(doubleMolecule != null) doubleMolecule.transform.localPosition = vibPosition;
        }
        else
        {
            if (singleMolecule != null) singleMolecule.transform.localPosition = vibPosition;
        }
    }
}
