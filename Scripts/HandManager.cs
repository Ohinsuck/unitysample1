// Assets/Scripts/HandManager.cs
using System.Collections.Generic;
using UnityEngine;
using CardGameTutorial;   // Card ScriptableObject

/// <summary>
/// 손패 UI를 생성/정렬/제거하는 매니저.
/// - AddCardToHand(Card): 손패에 카드 추가
/// - RemoveFromHand(GameObject): 손패에서 특정 GO 제거(+파괴)
/// - NotifyItemDestroyed(GameObject): 손패 카드가 Destroy될 때 자동 호출되어 재정렬
/// </summary>
public class HandManager : MonoBehaviour
{
    [Header("References")]
    [Tooltip("플레이어 덱(드로우/디스카드용) – 외부 버튼/시스템에서 사용")]
    public DeckManager deckManager;

    [Tooltip("손패용 카드 UI 프리팹 (RectTransform 루트)")]
    public GameObject cardPrefab;       // 예: PlayerPrefab_UI

    [Tooltip("손패가 배치될 기준 트랜스폼 (Canvas/HandPosition)")]
    public Transform handTransform;

    [Header("Layout")]
    [Tooltip("카드 기울기(도)")]
    public float fanSpread = 9f;

    [Tooltip("카드 간 X 간격(양수)")]
    public float cardSpacing = 180f;

    [Tooltip("활 모양 곡률(가운데가 가장 높음)")]
    public float verticalSpacing = 40f;

    [Tooltip("손패 카드 스케일")]
    public float handScale = 1.4f;

    // 내부 리스트: 현재 손패에 존재하는 카드 GO
    private readonly List<GameObject> cardsInHand = new();

    void Awake()
    {
        if (!handTransform) handTransform = transform;
    }

    /// <summary>카드 데이터로 손패 UI 생성</summary>
    public void AddCardToHand(Card cardData)
    {
        if (!cardData) return;

        if (!cardPrefab)
        {
            Debug.LogError("[HandManager] cardPrefab이 비었습니다. 손패용 UI 프리팹을 지정하세요.");
            return;
        }
        if (!cardPrefab.GetComponent<RectTransform>())
        {
            Debug.LogError("[HandManager] cardPrefab 루트는 RectTransform 이어야 합니다.");
            return;
        }

        // 생성
        var go = Instantiate(cardPrefab, handTransform);
        go.name = $"{cardData.cardName}_InHand";
        go.transform.localScale = Vector3.one * handScale;

        // 표시 데이터 바인딩
        var disp = go.GetComponent<CardDisplay>();
        if (disp != null)
        {
            disp.treatAsTokenOrUnit = false; // 손패 카드는 묘지로 가면 Discard
            disp.SetCard(cardData);
        }

        // 드래그 설정(손패 전용)
        var drag = go.GetComponent<SummonDragHandler>();
        if (drag != null) drag.InitForHandOnly(); // 드롭해도 손패로 복귀(본인 프로젝트 로직)

        // 파괴 알림용 컴포넌트(자동 재정렬)
        var hi = go.GetComponent<HandItem>();
        if (!hi) hi = go.AddComponent<HandItem>();
        hi.owner = this;

        cardsInHand.Add(go);
        UpdateHandVisuals();
    }

    /// <summary>
    /// 외부에서 손패 오브젝트를 제거할 때 사용(리스트에서 제거 + Destroy).
    /// </summary>
    public void RemoveFromHand(GameObject go)
    {
        if (!go) return;
        int idx = cardsInHand.IndexOf(go);
        if (idx >= 0) cardsInHand.RemoveAt(idx);
        Destroy(go);
        UpdateHandVisuals();
    }

    /// <summary>
    /// 손패 카드 GO가 Destroy될 때 HandItem.OnDestroy()가 호출해 주는 콜백.
    /// (묘지로 버리든 어디서 지워지든 항상 자동 재정렬)
    /// </summary>
    public void NotifyItemDestroyed(GameObject go)
    {
        int idx = cardsInHand.IndexOf(go);
        if (idx >= 0)
        {
            cardsInHand.RemoveAt(idx);
            UpdateHandVisuals();
        }
    }

    void LateUpdate()
    {
        // 프레임마다 부드럽게 보간 정렬(원한다면 호출 제거 가능)
        UpdateHandVisuals();
    }

    /// <summary>부채꼴 정렬</summary>
    public void UpdateHandVisuals()
    {
        int n = cardsInHand.Count;
        if (n == 0) return;

        float mid = (n - 1) * 0.5f; // 중앙 기준 인덱스

        for (int i = 0; i < n; i++)
        {
            var rt = cardsInHand[i] ? cardsInHand[i].GetComponent<RectTransform>() : null;
            if (!rt) continue;

            // -2,-1,0,1,2... 형태의 상대 위치
            float t = i - mid;

            // 위치/회전 계산 (pivot = (0.5, 0) 권장)
            float x = t * cardSpacing;
            float y = -Mathf.Abs(t) * verticalSpacing;      // 가운데가 가장 높게
            float angle = -t * fanSpread;                   // 바깥쪽으로 기울임

            // 부드러운 보간
            rt.anchoredPosition = Vector2.Lerp(rt.anchoredPosition, new Vector2(x, y), 0.25f);
            rt.localRotation = Quaternion.Lerp(rt.localRotation, Quaternion.Euler(0, 0, angle), 0.25f);
            rt.localScale = Vector3.one * handScale;
        }
    }
}
