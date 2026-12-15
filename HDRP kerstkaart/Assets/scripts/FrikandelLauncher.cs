using UnityEngine;
using UnityEngine.InputSystem;

public class FrikandelLauncher : MonoBehaviour
{
    [Header("Referenties")]
    public GameObject frikandelPrefab;
    public Camera mainCamera;

    [Header("Instellingen")]
    public float spawnDistance = 25f;
    public float speed = 25f;
    public float randomOffset = 2f;
    public float spinSpeed = 720f;

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            LaunchFrikandel();
        }
    }

    void LaunchFrikandel()
    {
        if (frikandelPrefab == null || mainCamera == null)
        {
            Debug.LogWarning("Frikandel Prefab of Main Camera ontbreekt!");
            return;
        }

        // Willekeurige positie buiten beeld
        Vector3 randomScreenPos = new Vector3(
            Random.Range(-0.2f, 1.2f),
            Random.Range(-0.2f, 1.2f),
            spawnDistance
        );

        Vector3 spawnPos = mainCamera.ViewportToWorldPoint(randomScreenPos);

        // Maak de frikandel
        GameObject frikandel = Instantiate(
            frikandelPrefab,
            spawnPos,
            Random.rotation
        );

        // Rigidbody ophalen of toevoegen
        Rigidbody rb = frikandel.GetComponent<Rigidbody>();

        if (rb == null)
            rb = frikandel.AddComponent<Rigidbody>();

        rb.useGravity = false;

        // Richting iets voor de camera
        Vector3 target = mainCamera.transform.position +
                         mainCamera.transform.forward * 3f;

        target += Random.insideUnitSphere * randomOffset;

        Vector3 direction = (target - spawnPos).normalized;

        // Geef snelheid
        rb.linearVelocity = direction * speed;

        // Laat hem lekker draaien
        rb.angularVelocity = Random.onUnitSphere * spinSpeed * Mathf.Deg2Rad;

        // Verwijder na 5 seconden
        Destroy(frikandel, 5f);
    }
}
