using UnityEngine;

public class VRGun : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private float destroyDelay = 3f;
    [SerializeField] private float maxDistance = 2f;

    private Transform player;
    private Vector3 initPos;
    private Quaternion initRot;

    private AudioSource sfxSource;

    public void FireWeapon()
    {
        GameObject bullet = Instantiate(bulletPrefab, muzzlePoint.position, muzzlePoint.rotation);

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null )
            rb.linearVelocity = muzzlePoint.forward * bulletSpeed;

        sfxSource.PlayOneShot(AudioManager.instance.Shots[Random.Range(0, AudioManager.instance.Shots.Length)]);

        Destroy(bullet, destroyDelay);
    }

    private void Awake()
    {
        initPos = transform.position;
        initRot = transform.rotation;
        player = GameObject.FindWithTag("Player").transform;

        sfxSource = gameObject.AddComponent<AudioSource>();
    }

    private void Update()
    {
        if ((transform.position - player.transform.position).sqrMagnitude > maxDistance)
        {
            Debug.Log("Attempting Relocation!");
            transform.position = initPos;
            transform.rotation = initRot;
        }
    }
}
