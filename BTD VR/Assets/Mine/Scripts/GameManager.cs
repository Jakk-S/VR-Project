using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    [SerializeField] private TMP_Text text;
    [SerializeField] private TMP_Text hpText;

    public float MoveSpeed { get; set; }

    public bool Lost { get; private set; } = false;

    public void Message(string msg)
    {
        text.text = msg;
    }

    public void HPMessage(string msg)
    {
        hpText.text = msg;
    }

    public void GameOver()
    {
        Lost = true;
        Camera.main.GetComponent<RoundController>().RoundEnd();
        text.text = "You Lose!";
    }

    public void Reset()
    {
        Lost = false;
        text.text = "Round 1!";
        hpText.text = "5/5 HP!";
        GameObject.FindWithTag("Player").GetComponent<PlayerManager>().Reset();
    }
}
