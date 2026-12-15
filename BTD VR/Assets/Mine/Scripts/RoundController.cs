using System.Collections.Generic;
using UnityEngine;

public class RoundController : MonoBehaviour
{
    [SerializeField] private GameObject roundMenu;
    [SerializeField] private GameObject roundBtn;
    [SerializeField] private GameObject resetBtn;
    [SerializeField] private SpawnController sc;
    [SerializeField] private PlayerManager pm;

    [Header("Rounds")]
    [SerializeField] private List<RoundSO> rounds;
    private int roundNum = 0;
    
    public void RoundEnd()
    {
        roundMenu.SetActive(true);
        roundBtn.SetActive(!GameManager.instance.Lost);
        resetBtn.SetActive(GameManager.instance.Lost);
        roundNum++;
        GameManager.instance.Message($"Round {roundNum + 1}!");
        GameManager.instance.HPMessage($"{pm.Health}/5 HP!");
        AudioManager.instance.PlayMenu();
    }

    public void StartRound()
    {
        if (roundNum != rounds.Count)
        {
            GameManager.instance.MoveSpeed = rounds[roundNum].moveSpeed;
            sc.SpawnDelay = rounds[roundNum].spawnDelay;
            sc.StartSpawning(rounds[roundNum].spawnAmount);
            roundMenu.SetActive(false);
            AudioManager.instance.PlayBattle();
        }
        else
        {
            GameManager.instance.Message("All Rounds Done!");
        }
    }

    public void Reset()
    {
        GameManager.instance.Reset();
        roundNum = 0;
        roundBtn.SetActive(!GameManager.instance.Lost);
        resetBtn.SetActive(GameManager.instance.Lost);
    }
}
