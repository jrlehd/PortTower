using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//타워 설치 및 재배치
public class TowerBuilder : MonoBehaviour
{
    public GameObject testTowerPrefab;
    public List<GameObject> towerPrefabs = new List<GameObject>();
    public GameUIController gameUI;
    public int towerCost = 10;
    public int refundGold = 5;
    public bool isMenuOpen;
    int selectedTowerIndex;
    TowerSlot selectedSlot;

    void Update()
    {
        if (isMenuOpen == true)
        {
            return;
        }

        if (MainManager.instance != null && MainManager.instance.isGameActive == false)
        {
            return;
        }

        CheckTowerSelectKey();
        CheckSlotClick();
    }

    //숫자키로 타워 종류 선택
    void CheckTowerSelectKey()
    {
        if (Keyboard.current == null || towerPrefabs.Count == 0)
        {
            return;
        }

        for (int i = 0; i < towerPrefabs.Count && i < 8; i++)
        {
            Key numKey = (Key)((int)Key.Digit1 + i);
            if (Keyboard.current[numKey].wasPressedThisFrame == true)
            {
                selectedTowerIndex = i;
                Debug.Log($"타워 선택 [{i + 1}]: {towerPrefabs[i].name}");
                break;
            }
        }
    }

    //슬롯 클릭 감지
    void CheckSlotClick()
    {
        if (Mouse.current == null || Mouse.current.leftButton.wasReleasedThisFrame == false)
        {
            return;
        }

        if (Camera.main == null)
        {
            return;
        }

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(new Vector2(mouseWorldPos.x, mouseWorldPos.y));

        if (hit != null)
        {
            TowerSlot clickedSlot = hit.GetComponent<TowerSlot>();
            if (clickedSlot != null)
            {
                HandleSlotInteraction(clickedSlot);
            }
        }
    }

    //슬롯 상호작용 처리
    void HandleSlotInteraction(TowerSlot clickedSlot)
    {
        if (selectedSlot == null)
        {
            if (gameUI != null)
            {
                if (clickedSlot.IsEmpty() == true)
                {
                    gameUI.OpenBuildMenu(clickedSlot);
                }
                else
                {
                    gameUI.OpenManageMenu(clickedSlot);
                }
                return;
            }

            if (clickedSlot.IsEmpty() == true)
            {
                InstallTowerAtSlot(clickedSlot, selectedTowerIndex);
            }
            else
            {
                SelectSlot(clickedSlot);
            }
            return;
        }

        if (selectedSlot == clickedSlot)
        {
            DeselectSlot();
            return;
        }

        if (clickedSlot.IsEmpty() == true)
        {
            RelocateTower(selectedSlot, clickedSlot);
        }
        else
        {
            DeselectSlot();
            SelectSlot(clickedSlot);
        }
    }

    //지정 슬롯에 타워 설치
    public void InstallTowerAtSlot(TowerSlot slot, int towerIndex)
    {
        if (MainManager.instance == null || slot == null || slot.IsEmpty() == false)
        {
            return;
        }

        GameObject prefabToBuild = testTowerPrefab;
        if (towerPrefabs.Count > 0 && towerIndex >= 0 && towerIndex < towerPrefabs.Count)
        {
            prefabToBuild = towerPrefabs[towerIndex];
        }

        if (prefabToBuild == null)
        {
            return;
        }

        int finalCost = GetFinalTowerCost();
        if (MainManager.instance.UseGold(finalCost) == true)
        {
            GameObject newTower = Instantiate(prefabToBuild, slot.transform.position, Quaternion.identity, slot.transform);
            TowerBase towerBase = newTower.GetComponent<TowerBase>();
            if (towerBase != null)
            {
                towerBase.towerId = towerIndex;
            }
            slot.installedTower = newTower;
            Debug.Log($"타워 설치 완료! 남은 골드: {MainManager.instance.currentGold}");
        }
        else
        {
            Debug.Log($"골드가 부족합니다! 필요 골드: {finalCost}, 현재 골드: {MainManager.instance.currentGold}");
        }
    }

    //할인 적용된 타워 비용 반환
    public int GetFinalTowerCost()
    {
        int discount = 0;
        if (MainManager.instance != null)
        {
            discount = MainManager.instance.towerCostDiscount;
        }
        return Mathf.Max(2, towerCost - discount);
    }

    //재배치 모드 시작
    public void StartRelocate(TowerSlot slot)
    {
        if (slot != null && slot.IsEmpty() == false)
        {
            SelectSlot(slot);
        }
    }

    //타워 철거 및 재화 환급
    public void DemolishTower(TowerSlot slot)
    {
        if (slot == null || slot.IsEmpty() == true)
        {
            return;
        }

        Destroy(slot.installedTower);
        slot.installedTower = null;

        if (MainManager.instance != null)
        {
            MainManager.instance.AddGold(refundGold);
            Debug.Log($"타워 철거 완료! {refundGold} 골드 환급 (현재 골드: {MainManager.instance.currentGold})");
        }
    }

    //타워 재배치
    void RelocateTower(TowerSlot fromSlot, TowerSlot toSlot)
    {
        if (MainManager.instance == null)
        {
            return;
        }

        int finalCost = GetFinalTowerCost();
        if (MainManager.instance.UseGold(finalCost) == true)
        {
            toSlot.installedTower = fromSlot.installedTower;
            toSlot.installedTower.transform.SetParent(toSlot.transform);
            toSlot.installedTower.transform.position = toSlot.transform.position;
            fromSlot.installedTower = null;
            DeselectSlot();
            Debug.Log($"타워 재배치 완료! 남은 골드: {MainManager.instance.currentGold}");
        }
        else
        {
            Debug.Log($"재배치 골드가 부족합니다! 필요 골드: {finalCost}");
        }
    }

    //슬롯 선택
    void SelectSlot(TowerSlot slot)
    {
        selectedSlot = slot;
        selectedSlot.SetSelected(true);
        Debug.Log("재배치할 타워가 선택되었습니다. 이동할 빈 슬롯을 클릭하세요.");
    }

    //슬롯 선택 해제
    void DeselectSlot()
    {
        if (selectedSlot != null)
        {
            selectedSlot.SetSelected(false);
            selectedSlot = null;
        }
    }
}
