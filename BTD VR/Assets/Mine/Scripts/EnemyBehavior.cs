using System.Collections.Generic;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private List<GameObject> creatures;

    private Rigidbody rb;

    public float MoveSpeed { set { moveSpeed = value; } }

    private GameObject player, creature;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        
        player = GameObject.FindWithTag("Player");

        int randCreature = Random.Range(0, creatures.Count);

        creature = Instantiate(creatures[randCreature], transform);

        creature.transform.localPosition = Vector3.zero;

        moveSpeed = GameManager.instance.MoveSpeed;
    }

    private void Update()
    {
        if (GameManager.instance.Lost)
        {
            Destroy(gameObject);
            return;
        }
        
        if (player == null) player = GameObject.FindWithTag("Player");

        Vector3 moveTo = Vector3.MoveTowards(transform.position, player.transform.position, moveSpeed * Time.deltaTime);

        Vector3 targetPosition = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        transform.LookAt(targetPosition);

        //transform.LookAt(player.transform);

        transform.position = new Vector3(moveTo.x, 0, moveTo.z);
    }

    private void FixedUpdate()
    {
        if (player == null) player = GameObject.FindWithTag("Player");

        Vector3 targetPos = new Vector3(player.transform.position.x, 0f, player.transform.position.z);
        Vector3 moveTo = Vector3.MoveTowards(rb.position, targetPos, moveSpeed * Time.fixedDeltaTime);

        rb.MovePosition(moveTo);

        Vector3 lookDir = targetPos - rb.position;
        if (lookDir != Vector3.zero)
            rb.MoveRotation(Quaternion.LookRotation(lookDir));
    }

    private void OnDestroy()
    {
        int enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
        SpawnController sc = GameObject.FindWithTag("Spawner").GetComponent<SpawnController>();
        if (enemyCount == 0 && !sc.Spawning)
        {
            Camera.main.GetComponent<RoundController>().RoundEnd();
        }
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    Debug.Log("COLLIDING: ENEMY!");
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        collision.gameObject.GetComponent<PlayerManager>().TakeDamage();
    //        Destroy(collision.gameObject);
    //    }
    //}
}
