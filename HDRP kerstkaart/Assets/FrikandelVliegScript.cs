using System;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class FrikandelVliegScript : MonoBehaviour
{
    [Header("Beweging")]
    public float snelheid = 8f;
    public float draaiSnelheid = 200f;

    [Header("Geluid bij elke botsing (optioneel)")]
    public AudioClip stuiterGeluid;

    [Header("Random geluiden (precies 3)")]
    public AudioClip[] randomGeluiden = new AudioClip[3];
    [Min(1)] public int kansTeller = 1;   // 1 ...
    [Min(1)] public int kansNoemer = 6;   // ... op 6
    [Range(0f, 1f)] public float volume = 1f;

    private Rigidbody rb;
    private AudioSource audioSource;
    private Vector3 vorigeSnelheid;
    private float laatsteBotsing;

    void OnValidate()
    {
        // Altijd precies 3 slots
        if (randomGeluiden == null || randomGeluiden.Length != 3)
            Array.Resize(ref randomGeluiden, 3);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Ook zachte/schampende botsingen laten stuiteren
        Physics.bounceThreshold = 0f;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0f;

        rb.linearVelocity = UnityEngine.Random.onUnitSphere * snelheid;
        rb.angularVelocity = UnityEngine.Random.insideUnitSphere * draaiSnelheid * Mathf.Deg2Rad;
        vorigeSnelheid = rb.linearVelocity;
    }

    void FixedUpdate()
    {
        // Snelheid constant houden
        Vector3 v = rb.linearVelocity;
        if (v.sqrMagnitude > 0.01f)
            rb.linearVelocity = v.normalized * snelheid;

        // Onthoud de snelheid van vlak voor een eventuele botsing
        vorigeSnelheid = rb.linearVelocity;
    }

    void OnCollisionEnter(Collision collision)
    {
        // Stuiter zelf berekenen met de normaal van de muur
        ContactPoint contact = collision.GetContact(0);
        Vector3 n = contact.normal;

        // Zorg dat de normaal van de muur af wijst
        if (Vector3.Dot(n, rb.worldCenterOfMass - contact.point) < 0f)
            n = -n;

        Vector3 nieuw = Vector3.Reflect(vorigeSnelheid, n);

        // Altijd een minimale snelheid van de muur af, zodat hij niet blijft plakken
        float vanMuurAf = Vector3.Dot(nieuw.normalized, n);
        if (vanMuurAf < 0.2f)
            nieuw = (nieuw.normalized + n * (0.2f - vanMuurAf)).normalized;

        rb.linearVelocity = nieuw.normalized * snelheid;

        // Kleine extra tuimeling
        rb.angularVelocity += UnityEngine.Random.insideUnitSphere * 3f;

        SpeelGeluiden();
    }

    void SpeelGeluiden()
    {
        // Voorkom dat twee contactpunten in hetzelfde moment dubbel afspelen
        if (Time.time - laatsteBotsing < 0.05f) return;
        laatsteBotsing = Time.time;

        if (stuiterGeluid != null)
            audioSource.PlayOneShot(stuiterGeluid);

        // 1 op 6 kans op een van de 3 random geluiden
        if (UnityEngine.Random.Range(0, kansNoemer) < kansTeller)
        {
            AudioClip clip = randomGeluiden[UnityEngine.Random.Range(0, randomGeluiden.Length)];
            if (clip != null)
                audioSource.PlayOneShot(clip, volume);
        }
    }
}
