using System.Collections.Generic;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private List<GameObject> creatures;

    private GameObject player, creature;

    private void Awake()
    {
        player = GameObject.FindWithTag("Player");

        int randCreature = Random.Range(0, creatures.Count);

        creature = Instantiate(creatures[randCreature], transform);

        creature.transform.localPosition = Vector3.zero;
    }

    private void Update()
    {
        if (player == null) player = GameObject.FindWithTag("Player");

        Vector3 moveTo = Vector3.MoveTowards(transform.position, player.transform.position, moveSpeed * Time.deltaTime);

        Vector3 targetPosition = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        transform.LookAt(targetPosition);

        //transform.LookAt(player.transform);

        transform.position = new Vector3(moveTo.x, 0, moveTo.z);
    }
}
