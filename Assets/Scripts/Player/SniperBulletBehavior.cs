using UnityEngine;

public class SniperBulletBehavior : Bullet
{


    public LayerMask HitMask;
    SpriteRenderer SpriteRend;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpriteRend = GetComponent<SpriteRenderer>();
        Fire();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void Fire()
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(this.transform.position, this.transform.right, 25f, HitMask); ;

        

        RaycastHit2D[] renderedHits = new RaycastHit2D[this.Gun.AdditionalPierceCount + this.Gun.Settings.PierceCount];

        for (int i = 0; i < renderedHits.Length; i++)
        {
            for (int k = 0; k < hits.Length; k++)
            {
                if (hits[k].collider != null)
                {
                    // check to see if hits[k] is not already in rendered hits
                    bool check = false;

                    for (int j = 0; renderedHits.Length > j; j++)
                    {
                        if (renderedHits[j] == hits[k])
                        {
                            //Debug.Log($"Close collider {hits[k]} was already found in rendered array at position {j}");
                            check = true;
                            break;
                        }
                    }

                    if (check == false)
                    {
                        if (renderedHits[i].collider == null)
                        {
                            //Debug.Log($"No collider in position {i}, setting to {hits[k]}");
                            renderedHits[i] = hits[k];
                            continue;
                        }
                        else
                        {
                            if (Vector2.Distance(this.transform.position, hits[k].transform.position) < Vector2.Distance(this.transform.position, renderedHits[i].transform.position))
                            {
                                //Debug.Log($"Closer collider {hits[k]} found for position {i}");

                                renderedHits[i] = hits[k];

                            }
                        }
                    }
                }
            }
            //Debug.Log($"Final collider found for position {i} was {renderedHits[i]}");

        }

        foreach (RaycastHit2D hitCollider in renderedHits)
        {
            //Debug.Log($"Firing sniper bullet at {this.transform.position} towards {this.transform.right}");
            if (hitCollider.collider != null)
            {
                //Debug.Log($"Sniper bullet hit {hitCollider.name} {Vector2.Distance(this.transform.position, hitCollider.transform.position)} units away");




                switch (hitCollider.collider.gameObject.tag)
                {
                    case "Enemy":

                        Enemy enemy = hitCollider.collider.transform.GetComponent<Enemy>();
                        if(enemy == null) enemy = hitCollider.collider.transform.parent.GetComponent<Enemy>();
                        if (enemy != null) enemy.Health -= GameManager.Instance.CurrentGun.DamageLevels[GameManager.Instance.PowerManager.DamagePowerCount];

                        break;

                    case "Tile":
                        TileBehavior tile = hitCollider.collider.transform.GetComponent<TileBehavior>();
                        if (tile != null) tile.DamageTile(true, GameManager.Instance.CurrentGun.DamageLevels[GameManager.Instance.PowerManager.DamagePowerCount]);



                        break;
                }
            }

        }

        if (renderedHits[0].collider != null)
        {
            for (int i = renderedHits.Length - 1; i >= 0; i--)
            {
                
                    //Debug.Log($"distance calculated as {Vector2.Distance(this.transform.position, renderedHits[i].transform.position)}");
                    SpriteRend.size = new Vector2(Vector2.Distance(this.transform.position, renderedHits[i].point), .0625f);
                    Instantiate(bulletHitAnim, renderedHits[i].point,Quaternion.identity);
                
            }
        }
        else
        {
            //Debug.Log("Sniper Bullet missed");
            SpriteRend.size = new Vector2(25f, .0625f);
        }




        StartCoroutine(Lifetime());
    }


}
