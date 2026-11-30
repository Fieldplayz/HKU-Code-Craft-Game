using UnityEngine;

public class EnemyStatus : MonoBehaviour
{
    [SerializeField] private GameObject statusModel;
    private StatusSO activeStatus;
    private float activeStatusTimer;
    private float activeDamageTimer;

    private EnemyHealth enemyHealth;
    private EnemyMover enemyMover;
    private MaterialPropertyBlock propertyBlock;


    private void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyMover = GetComponent<EnemyMover>();
        propertyBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (activeStatus != null)
        {
            if (activeStatusTimer > 0)
            {
                activeStatusTimer -= Time.deltaTime;
                enemyMover.AlterSpeed(activeStatus.DecreaseMovementSpeed);
            }
            else
            {
                activeStatus = null;
                activeStatusTimer = 0;
                enemyMover.AlterSpeed(1);
                statusModel.SetActive(false);
                
            }

            if (activeDamageTimer > 0)
            {
                activeDamageTimer -= Time.deltaTime;
            }
            else
            {
                activeDamageTimer = activeStatus.DamageTimer;
                enemyHealth.Damage(activeStatus.Damage);
            }
        }
        
    }

    public void SetStatusEffect(StatusSO status)
    {
        activeStatus = status;
        activeStatusTimer = activeStatus.StatusTimer;
        activeDamageTimer = activeStatus.DamageTimer;
      
        propertyBlock.SetColor("_Status_Color", activeStatus.StatusColor);
        statusModel.SetActive(true);
        statusModel.GetComponent<SkinnedMeshRenderer>().SetPropertyBlock(propertyBlock);       
    }

    public bool GetActiveStatus()
    {
        return activeStatus != null;
        
    }
}
