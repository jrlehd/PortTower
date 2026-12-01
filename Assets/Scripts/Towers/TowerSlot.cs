using UnityEngine;

//타워 슬롯
public class TowerSlot : MonoBehaviour
{
    public GameObject installedTower;
    SpriteRenderer sr;
    Color defaultColor = Color.gray;
    Color selectedColor = Color.cyan;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        SetSelected(false);
    }

    //슬롯 선택 색상 변경
    public void SetSelected(bool isSelected)
    {
        if (sr == null)
        {
            return;
        }

        if (isSelected == true)
        {
            sr.color = selectedColor;
        }
        else
        {
            sr.color = defaultColor;
        }
    }

    //빈 슬롯 여부 확인
    public bool IsEmpty()
    {
        return installedTower == null;
    }
}
