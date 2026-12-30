using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] protected Renderer[] damageFlash;
    [SerializeField] protected GameObject deathAnimation;
    protected Rigidbody2D rb;


    public int TreasureReward = 10;
    public int FuelReward = 15;
    public bool CollisionDamage = true;

    protected bool isDead = false;
    [SerializeField] int hp = 20;
    public int Health
    {
        get { return hp; }
        set
        {
            // if the hp is decreasing, call the method for any On Damage Taken behavior and flash for damage
            if (value < hp)
            {
                if (OnEnemyDamaged != null)
                {
                    OnEnemyDamaged.Invoke(this, this);
                }

                StartCoroutine(DamageFlash(.2f));
                OnTakenDamage();
            }

            // save the new value 
            hp = value;




            if (hp <= 0 && isDead == false)
            {
                GameManager.Instance.CurrentTreasure += TreasureReward;
                if (GameManager.Instance.Platform != null)
                {
                    GameManager.Instance.Platform.CurrentFuel += FuelReward;

                }

                isDead = true;



                Die();
            }
        }
    }

    public event EventHandler<Enemy> OnEnemyDeath;
    public event EventHandler<Enemy> OnEnemyDamaged;

    public void Awake()
    {
        if (GameManager.Instance != null) GameManager.Instance.StateChanged += OnGameOver;
        else
        {
            GameObject.FindAnyObjectByType<GameManager>().StateChanged += OnGameOver;
        }
        rb = GetComponent<Rigidbody2D>();

    }

    IEnumerator DamageFlash(float durration)
    {
        if (damageFlash.Length > 0 && damageFlash != null)
        {


            foreach (Renderer rend in damageFlash)
            {
                rend.material.SetFloat("_Intensity", 1f);
            }

            yield return new WaitForSeconds(durration);

            foreach (Renderer rend in damageFlash)
            {
                rend.material.SetFloat("_Intensity", 0f);
            }
        }
    }

    public virtual void Die()
    {
        if (OnEnemyDeath != null)
        {
            OnEnemyDeath.Invoke(this, this);
        }

        if(deathAnimation != null)
        {
            Instantiate(deathAnimation, this.transform.position, Quaternion.identity);
        }
        Destroy(this.gameObject);

    }

    public virtual void OnGameOver(object sender, GameManager.GameStates e)
    {
        if (e == GameManager.GameStates.GameOver)
        {
            Destroy(this.gameObject);

        }
    }

    public virtual void OnTakenDamage()
    {

    }

    private void OnDestroy()
    {
        GameManager.Instance.StateChanged -= OnGameOver;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            GameManager.Instance.Player.TakeDamage(1);
        }
    }
}
