using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

//타일맵 기반 타워 설치 및 재배치
public class TowerBuilder : MonoBehaviour
{
    public Tilemap buildable;
    public List<GameObject> towerPrefabs = new List<GameObject>();
    public GameUIController gameUI;
    public int towerCost = 10;
    public int refundGold = 5;
    public Vector3 towerSpawnOffset = new Vector3(0f, 0.3f, 0f);
    public bool isMenuOpen;
    public List<Vector3Int> towerCells = new List<Vector3Int>();
    public List<GameObject> placedTowers = new List<GameObject>();
    bool hasSelectedCell;
    Vector3Int selectedCell;

    void Start()
    {
        RestoreSavedTowers();
    }

    //이어하기 시 저장된 타워 복원
    void RestoreSavedTowers()
    {
        if (MainManager.instance == null || buildable == null)
        {
            return;
        }

        if (MainManager.instance.savedTowerCells.Count == 0)
        {
            return;
        }

        for (int i = 0; i < MainManager.instance.savedTowerCells.Count; i++)
        {
            Vector3Int cellPos = MainManager.instance.savedTowerCells[i];
            int towerIdx = MainManager.instance.savedTowerIds[i];
            int towerLv = MainManager.instance.savedTowerLevels[i];

            if (towerIdx >= 0 && towerIdx < towerPrefabs.Count && towerPrefabs[towerIdx] != null)
            {
                Vector3 tileCenter = GetCellWorldCenter(cellPos);
                GameObject newTower = Instantiate(towerPrefabs[towerIdx], tileCenter + towerSpawnOffset, Quaternion.identity);
                TowerBase towerBase = newTower.GetComponent<TowerBase>();
                if (towerBase != null)
                {
                    towerBase.towerId = towerIdx;
                    towerBase.ApplySavedLevel(towerLv);
                    towerBase.SkipConstruction();
                }

                towerCells.Add(cellPos);
                placedTowers.Add(newTower);
            }
        }

        MainManager.instance.savedTowerCells.Clear();
        MainManager.instance.savedTowerIds.Clear();
        MainManager.instance.savedTowerLevels.Clear();
    }

    void Update()
    {
        if (gameUI != null && gameUI.IsTowerMenuOpen() == false)
        {
            isMenuOpen = false;
        }

        if (isMenuOpen == true)
        {
            return;
        }

        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            return;
        }

        CheckTileClick();
    }

    //마우스가 타워 설치 가능 타일 위에 있는지 확인
    public bool IsPointerOnBuildableTile()
    {
        if (buildable == null || Camera.main == null || Mouse.current == null)
        {
            return false;
        }

        if (gameUI != null && gameUI.IsPointerOverUI() == true)
        {
            return false;
        }

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouseWorldPos.z = 0f;
        Vector3Int cellPos = buildable.WorldToCell(mouseWorldPos);
        return buildable.HasTile(cellPos);
    }

    //타일맵 클릭 감지
    void CheckTileClick()
    {
        if (buildable == null || Camera.main == null)
        {
            return;
        }

        if (Mouse.current == null || Mouse.current.leftButton.wasReleasedThisFrame == false)
        {
            return;
        }

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouseWorldPos.z = 0f;
        Vector3Int cellPos = buildable.WorldToCell(mouseWorldPos);

        if (buildable.HasTile(cellPos) == false)
        {
            return;
        }

        if (gameUI != null && gameUI.IsPointerOverUI() == true)
        {
            return;
        }

        HandleCellInteraction(cellPos);
    }

    //클릭된 타일 칸 처리
    void HandleCellInteraction(Vector3Int cellPos)
    {
        int existingIndex = FindTowerIndexAtCell(cellPos);

        if (hasSelectedCell == false)
        {
            if (gameUI != null)
            {
                if (existingIndex == -1)
                {
                    gameUI.OpenBuildMenu(cellPos);
                }
                else
                {
                    gameUI.OpenManageMenu(cellPos, placedTowers[existingIndex]);
                }
            }
            return;
        }

        if (cellPos == selectedCell)
        {
            hasSelectedCell = false;
            Debug.Log("재배치가 취소되었습니다.");
            return;
        }

        if (existingIndex == -1)
        {
            RelocateTower(selectedCell, cellPos);
        }
        else
        {
            selectedCell = cellPos;
            Debug.Log("다른 타워로 재배치 대상이 변경되었습니다.");
        }
    }

    //타일 좌표의 월드 중심 반환
    public Vector3 GetCellWorldCenter(Vector3Int cellPos)
    {
        if (buildable == null)
        {
            return Vector3.zero;
        }
        return buildable.GetCellCenterWorld(cellPos);
    }

    //해당 타일 좌표에 설치된 타워 번호 찾기 (-1이면 빈 칸)
    public int FindTowerIndexAtCell(Vector3Int cellPos)
    {
        for (int i = 0; i < towerCells.Count; i++)
        {
            if (towerCells[i] == cellPos)
            {
                return i;
            }
        }
        return -1;
    }

    //지정 타일 칸에 타워 설치
    public bool InstallTowerAtCell(Vector3Int cellPos, int towerIndex)
    {
        if (MainManager.instance == null || buildable == null)
        {
            return false;
        }

        if (FindTowerIndexAtCell(cellPos) != -1)
        {
            return false;
        }

        if (towerIndex < 0 || towerIndex >= towerPrefabs.Count || towerPrefabs[towerIndex] == null)
        {
            return false;
        }

        int finalCost = GetFinalTowerCost(towerIndex);
        if (MainManager.instance.UseGold(finalCost) == true)
        {
            Vector3 tileCenter = GetCellWorldCenter(cellPos);
            GameObject newTower = Instantiate(towerPrefabs[towerIndex], tileCenter + towerSpawnOffset, Quaternion.identity);
            TowerBase towerBase = newTower.GetComponent<TowerBase>();
            if (towerBase != null)
            {
                towerBase.towerId = towerIndex;
                towerBase.SetBuildBarWorldPos(tileCenter + new Vector3(0f, towerBase.buildBarOffsetY, 0f));
            }

            towerCells.Add(cellPos);
            placedTowers.Add(newTower);
            Debug.Log($"타워 설치 완료! 남은 골드: {MainManager.instance.currentGold}");
            return true;
        }

        Debug.Log($"골드가 부족합니다! 필요 골드: {finalCost}, 현재 골드: {MainManager.instance.currentGold}");
        return false;
    }

    //할인 적용된 타워 비용 반환
    public int GetFinalTowerCost(int towerIndex = -1)
    {
        int baseCost = towerIndex >= 0 ? BalanceXmlManager.GetTowerCost(towerIndex, towerCost) : towerCost;
        int discount = 0;
        if (MainManager.instance != null)
        {
            discount = MainManager.instance.towerCostDiscount;
        }
        return Mathf.Max(2, baseCost - discount);
    }

    //재배치 모드 시작
    public void StartRelocate(Vector3Int cellPos)
    {
        if (FindTowerIndexAtCell(cellPos) != -1)
        {
            selectedCell = cellPos;
            hasSelectedCell = true;
            Debug.Log("재배치할 타워가 선택되었습니다. 이동할 빈 타워 거점을 클릭하세요.");
        }
    }

    //타워 판매 및 재화 환급
    public void DemolishTower(Vector3Int cellPos)
    {
        int idx = FindTowerIndexAtCell(cellPos);
        if (idx == -1)
        {
            return;
        }

        Destroy(placedTowers[idx]);
        towerCells.RemoveAt(idx);
        placedTowers.RemoveAt(idx);

        if (MainManager.instance != null)
        {
            MainManager.instance.AddGold(refundGold);
            Debug.Log($"타워 판매 완료! {refundGold} 골드 환급 (현재 골드: {MainManager.instance.currentGold})");
        }
    }

    //타워 재배치
    void RelocateTower(Vector3Int fromCell, Vector3Int toCell)
    {
        if (MainManager.instance == null || buildable == null)
        {
            return;
        }

        int idx = FindTowerIndexAtCell(fromCell);
        if (idx == -1)
        {
            return;
        }

        int finalCost = GetFinalTowerCost(towerIndex);
        if (MainManager.instance.UseGold(finalCost) == true)
        {
            Vector3 tileCenter = GetCellWorldCenter(toCell);
            placedTowers[idx].transform.position = tileCenter + towerSpawnOffset;
            towerCells[idx] = toCell;
            hasSelectedCell = false;
            Debug.Log($"타워 재배치 완료! 남은 골드: {MainManager.instance.currentGold}");
        }
        else
        {
            Debug.Log($"재배치 골드가 부족합니다! 필요 골드: {finalCost}");
        }
    }

    //가장 가까운 타워 찾기 (오버클럭 스킬용)
    public TowerBase FindNearestTower(Vector2 originPos, float range)
    {
        TowerBase nearest = null;
        float minDistance = range;

        for (int i = 0; i < placedTowers.Count; i++)
        {
            if (placedTowers[i] != null)
            {
                float dist = Vector2.Distance(originPos, placedTowers[i].transform.position);
                if (dist <= minDistance)
                {
                    minDistance = dist;
                    nearest = placedTowers[i].GetComponent<TowerBase>();
                }
            }
        }

        return nearest;
    }

    //스테이지 전환 시 설치된 모든 타워 초기화
    public void ClearAllTowers()
    {
        for (int i = 0; i < placedTowers.Count; i++)
        {
            if (placedTowers[i] != null)
            {
                Destroy(placedTowers[i]);
            }
        }

        towerCells.Clear();
        placedTowers.Clear();
        hasSelectedCell = false;
    }
}
