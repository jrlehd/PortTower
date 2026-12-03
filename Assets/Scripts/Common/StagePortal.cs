using UnityEngine;

//스테이지 이동 포탈
public class StagePortal : MonoBehaviour
{
    public string nextSceneName;

    //주인공 진입 시 증강 선택 창 열기
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") == true || collision.GetComponent<PlayerController>() != null)
        {
            if (MainManager.instance != null)
            {
                MainManager.instance.isGamePaused = true;
                MainManager.instance.pendingNextSceneName = nextSceneName;
                MainManager.instance.isWaitingAugment = true;
            }

            gameObject.SetActive(false);
        }
    }
}
