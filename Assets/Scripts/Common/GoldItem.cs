using UnityEngine;

//재화 아이템
public class GoldItem : MonoBehaviour
{
    public int goldAmount = 10;
    public float dropDelay = 0.4f;
    public float magnetSpeed = 14f;
    float delayTimer;
    bool isCollected;

    void Update()
    {
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            return;
        }
        MoveToPlayer();
    }

    //주인공에게 자석 흡수 이동
    void MoveToPlayer()
    {
        if (isCollected == true || PlayerController.playerTransform == null)
        {
            return;
        }

        delayTimer += Time.deltaTime;
        if (delayTimer < dropDelay)
        {
            return;
        }

        Vector3 targetPos = PlayerController.playerTransform.position;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, magnetSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetPos) <= 0.35f)
        {
            CollectGold();
        }
    }

    //플레이어 접촉 시 획득
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected == true)
        {
            return;
        }

        if (collision.CompareTag("Player") == true || collision.GetComponent<PlayerController>() != null)
        {
            CollectGold();
        }
    }

    //골드 획득 처리
    void CollectGold()
    {
        if (isCollected == true)
        {
            return;
        }
        isCollected = true;

        if (MainManager.instance != null)
        {
            MainManager.instance.AddGold(goldAmount);
        }
        Destroy(gameObject);
    }
}
