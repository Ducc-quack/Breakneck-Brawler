using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpears : MonoBehaviour
{
    public Animator animator;   
    public EnemyRayBlast enemyRayBlast;
    public Transform player;
    public Vector3 aimOffset = new Vector3(0, 1f, 0);
    private List<GameObject> activeSpears = new List<GameObject>();
    public Transform[] spearOrigin;
    public GameObject spearPrefab;
    public float spearForce = 20f;
    public float timeBetweenSpears = 0.25f;
    public float spearCooldown = 8f;
    public float currentCooldown = 0f;
    public float chargeTime;
    public float currentChargeTime;
    public bool isCharging = false;
    public bool isFiring = false;

    // Update is called once per frame
    void Update()
    {
        if (!isCharging && !isFiring)
        {    
            if (enemyRayBlast.isAttacking) return;
            currentCooldown -= Time.deltaTime;
            if (currentCooldown <= 0f)
            {
                StartCharge();
            }
        }
        else if (isCharging)
        {
            currentChargeTime -= Time.deltaTime;
            foreach (GameObject spear in activeSpears)
            {
                spear.transform.LookAt(player.position + aimOffset);
            }

            if (currentChargeTime <= 0f)
            {
                isCharging = false;
                StartCoroutine(FireSpearsRoutine());
            }
        }
    }

    void StartCharge()
    {
        isCharging = true;
        animator.SetBool("isCharging", true);
        currentChargeTime = chargeTime;
        activeSpears.Clear();

        for (int i = 0; i < spearOrigin.Length; i++)
        {
            GameObject spear = Instantiate(spearPrefab, spearOrigin[i].position, spearOrigin[i].rotation, spearOrigin[i]);
            Rigidbody rb = spear.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            Collider spearCol = spear.GetComponent<Collider>();
            if (spearCol != null)
            {
                spearCol.enabled = false;
                foreach (Collider enemyCol in GetComponentsInChildren<Collider>())
                {
                    Physics.IgnoreCollision(spearCol, enemyCol);
                }
            }
            activeSpears.Add(spear);
        }
    }

    IEnumerator FireSpearsRoutine()
    {
        isFiring = true;

        for (int i = 0; i < spearOrigin.Length; i++)
        {
            for (int j = i; j < activeSpears.Count; j++)
            {
                if (activeSpears[j] != null) activeSpears[j].transform.LookAt(player.position + aimOffset);
            }
            if (activeSpears[i] != null)
            {
                LaunchSpear(activeSpears[i]);
            }
            yield return new WaitForSeconds(timeBetweenSpears);
        }
        activeSpears.Clear();
        currentCooldown = spearCooldown;
        isFiring = false;
        animator.SetBool("isCharging", false);
    }
    void LaunchSpear(GameObject spear)
    {
        spear.transform.SetParent(null);
        Collider spearCol = spear.GetComponent<Collider>();
        if (spearCol != null) spearCol.enabled = true;
        Rigidbody rb = spear.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            spear.GetComponent<Spear>().isLaunched = true;
            rb.AddForce(spear.transform.forward * spearForce, ForceMode.Impulse);
        }
    }
}
