using UnityEngine;

public class BulletBehavior : Bullet
{
    public AK.Wwise.Event HitSound;
    public AK.Wwise.Event EnemyHitsound;

    public bool IsEnemyBullet = false;


    [SerializeField] protected Rigidbody2D rb;
    public float Speed = 1;

    public bool DoesIgnite = false;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(Lifetime());
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnDestroy()
    {
        StopAllCoroutines();
    }

    private void FixedUpdate()
    {

        Vector2 newPos = ((Vector2)rb.transform.TransformPoint(Vector2.right) - rb.position).normalized * Speed * Time.deltaTime;
        rb.MovePosition(rb.position + newPos);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (!IsEnemyBullet)
        {
            Instantiate(bulletHitAnim, collision.ClosestPoint(this.transform.position),Quaternion.Euler(0,0,Random.Range(0,360)));

            if (collision.gameObject.layer == LayerMask.NameToLayer("PhysicsObject"))
            {
                collision.attachedRigidbody.AddForce(this.transform.right * 5f,ForceMode2D.Impulse);

                Debug.Log($"Sending {collision.gameObject.name} in {this.transform.right} with magnitude of 200");
                Destroy(gameObject);

            }
            else
            {//Debug.Log($"Detected collision : {collision.gameObject.name}");

                GameManager.Instance.SoundManager.PlaySoundOnObject("BulletHit", this.gameObject);
                Enemy enemy;
                TileBehavior tb = collision.gameObject.GetComponent<TileBehavior>();
                if (collision.transform.parent != null)  enemy = collision.transform.parent.gameObject.GetComponent<Enemy>();
                else  enemy = collision.transform.gameObject.GetComponent<Enemy>();


                if (tb != null)
                {
                    if (GameManager.Instance.PowerManager != null) tb.DamageTile(true, GameManager.Instance.CurrentGun.DamageLevels[GameManager.Instance.PowerManager.DamagePowerCount]);
                    else tb.DamageTile(true, GameManager.Instance.CurrentGun.DamageLevels[GameManager.Instance.PowerManager.DamagePowerCount]);


                }
                else if (enemy != null)
                {
                    GameManager.Instance.SoundManager.PlaySoundOnObject("EnemyHit", enemy.gameObject);

                    if (GameManager.Instance.PowerManager != null) enemy.Health -= GameManager.Instance.CurrentGun.DamageLevels[GameManager.Instance.PowerManager.DamagePowerCount];
                    else enemy.Health -= (Damage + ExtraDamage);
                }

                Destroy(gameObject);
            }
        }
        else
        {
            if (collision.tag == "Player")
            {
                GameManager.Instance.Player.TakeDamage(1);
                Destroy(gameObject);
            }
        }




    }



}
