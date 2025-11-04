using UnityEngine;
using UnityEngine.UI;

public class RulebookViewer : MonoBehaviour
{
    public GameObject panel;   // 풀스크린 패널(비활성 시작)
    public Image image;        // 패널 안의 Image
    public Sprite rulebookSprite;

    void Awake()
    {
        if (panel) panel.SetActive(false);
    }

    public void Open()
    {
        if (!panel || !image || !rulebookSprite) return;
        image.sprite = rulebookSprite;
        panel.SetActive(true);
    }

    public void Close()
    {
        if (panel) panel.SetActive(false);
    }
}
