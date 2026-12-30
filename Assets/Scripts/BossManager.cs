using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossManager : MonoBehaviour
{
    #region obj and comp

    Camera cam;
    BlockGenerator blockGenerator;

    BossBarUI healthBar;

    #endregion

    public enum Bosses
    {
        InsectQueen,
        Viburnum
    }

    [SerializeField] GameObject RewardChest;
    [SerializeField] GameObject InsectQueenPrefab;
    [SerializeField] GameObject ViburnumPrefab;

    public EventHandler<GameObject> OnBossSpawned;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        blockGenerator = GetComponent<BlockGenerator>();

        SceneManager.activeSceneChanged += OnSceneChanged;
        OnSceneChanged(SceneManager.GetActiveScene(), SceneManager.GetActiveScene());

        //StartBossFight(Bosses.InsectQueen);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartBossFight(Bosses boss)
    {
        GameManager.Instance.CurrentState = GameManager.GameStates.Boss;
        GameManager.Instance.StatTracker.TurnOnBoss();
        GameObject spawnedBoss = null;
        Enemy bossComponent = null;



        switch (boss)
        {
            case Bosses.InsectQueen:

                spawnedBoss = Instantiate(InsectQueenPrefab, Camera.main.transform.position + new Vector3(0, 2.5f, 1), Quaternion.identity, Camera.main.transform);
                bossComponent = spawnedBoss.GetComponent<Enemy>();
                bossComponent.OnEnemyDeath += OnBossFightEnd;

                break;

            case Bosses.Viburnum:

                spawnedBoss = Instantiate(ViburnumPrefab, GameManager.Instance.Platform.transform.position, Quaternion.identity, Camera.main.transform);
                bossComponent = spawnedBoss.GetComponentInChildren<Enemy>();
                bossComponent.OnEnemyDeath += OnBossFightEnd;


                break;
        }
        healthBar.OnBossStarted(this, bossComponent);


        if (OnBossSpawned  != null)
        {

            OnBossSpawned.Invoke(this,spawnedBoss);
        }

    }

    private void OnBossFightEnd(object sender, Enemy boss)
    {
        boss.OnEnemyDeath -= OnBossFightEnd;

        boss.OnEnemyDamaged-=healthBar.OnBossHealthChanged;

        GameManager.Instance.CurrentState = GameManager.GameStates.RegularGame;
        GameManager.Instance.StatTracker.TurnOffBoss(true);
        GameManager.Instance.Platform.IncreaseFuelRate(.1f);
        blockGenerator.NextLayer();
        if (RewardChest != null) { Instantiate(RewardChest, GameManager.Instance.Platform.transform.position + (Vector3.up * 15), Quaternion.identity); }

    }

    public void OnSceneChanged(Scene Current, Scene Next)
    {
        healthBar = GameObject.Find("BossHealthBar").GetComponent<BossBarUI>();
    }
}
