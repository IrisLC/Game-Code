using UnityEngine;

public class LurePlayer : MonoBehaviour
{
    PlayerMain player;
    Camera camera;
    [SerializeField] Transform LightTransform;

    private AudioSource audioSource;

    [SerializeField] AudioClip clip;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        player = ServiceLocator<PlayerMain>.GetService();
        camera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        checkIsSeen();
    }

    void checkIsSeen()
    {
        Vector3 point = camera.WorldToViewportPoint(LightTransform.position);

        // If the light is in the viewport
        if (point.x > 0 && point.x < 1 && point.y > 0 && point.y < 1 && point.z > 0)
        {
            // If there's nothing in between the player and light
            if (Physics.Raycast(LightTransform.position, player.transform.position - LightTransform.position, out RaycastHit hit)
                 && hit.transform.gameObject == player.gameObject)
            {
                player.isLured = true;
                AudioSource.PlayClipAtPoint(clip, this.gameObject.transform.position);
                player.luringPosition = transform.position;

                return;
            }
        }

        player.isLured = false;
    }
}
