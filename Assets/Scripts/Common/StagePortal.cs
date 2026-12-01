using UnityEngine;
using UnityEngine.SceneManagement;

//스테이지 이동 포탈
public class StagePortal : MonoBehaviour
{
    public WaveManager waveManager;
    public string nextSceneName;

    //주인공 진입 시 다음 스테이지로 이동
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") == true || collision.GetComponent<PlayerController>() != null)
        {
            if (MainManager.instance != null)
            {
                MainManager.instance.PrepareNextStage();
            }

            if (nextSceneName != null && nextSceneName != "")
            {
                SceneManager.LoadScene(nextSceneName);
                return;
            }

            if (waveManager != null)
            {
                waveManager.StartStage();
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}
