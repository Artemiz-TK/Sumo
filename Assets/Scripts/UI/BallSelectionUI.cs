using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BallSelectionUI : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private SelectManager m_SelectManager;
    [SerializeField] private Button m_ButtonPrefab;
    [SerializeField] private RawImage m_BallImagePrefab;
    [SerializeField] private Transform m_P1ButtonsParent;
    [SerializeField] private Transform m_P2ButtonsParent;
    [SerializeField] private Transform m_P1BallImageParent;
    [SerializeField] private Transform m_P2BallImageParent;
    [SerializeField] private Button m_ConfirmButton;

    private List<ColorOption> m_AllColorOptions;
    private int m_P1SelectedIndex = -1;
    private int m_P2SelectedIndex = -1;
    private List<Button> m_P1Buttons = new();
    private List<Button> m_P2Buttons = new();
    private RawImage m_P1BallImageInstance;
    private RawImage m_P2BallImageInstance;

    private struct ColorOption
    {
        public Color Color;
        public BallData Ball;
        public bool UseFirstColor;
    }

    private void Start()
    {
        BuildColorOptions();
        SetupBallButtons();
        m_ConfirmButton.onClick.AddListener(OnConfirm);
        UpdateConfirmButtonState();
    }

    private void BuildColorOptions()
    {
        m_AllColorOptions = new List<ColorOption>();
        foreach (BallData ball in m_SelectManager.Balls)
        {
            m_AllColorOptions.Add(new ColorOption { Color = ball.player1Color, Ball = ball, UseFirstColor = true });
            m_AllColorOptions.Add(new ColorOption { Color = ball.player2Color, Ball = ball, UseFirstColor = false });
        }
    }

    private void SetupBallButtons()
    {
        ConfigureButtonParent(m_P1ButtonsParent);
        ConfigureButtonParent(m_P2ButtonsParent);

        for (int i = 0; i < m_AllColorOptions.Count; i++)
        {
            ColorOption option = m_AllColorOptions[i];

            Button p1Btn = Instantiate(m_ButtonPrefab, m_P1ButtonsParent);
            p1Btn.image.color = option.Color;
            int index = i;
            p1Btn.onClick.AddListener(() => OnP1BallSelected(index));
            p1Btn.GetComponent<RectTransform>().sizeDelta = new Vector2(80, 80);
            m_P1Buttons.Add(p1Btn);

            Button p2Btn = Instantiate(m_ButtonPrefab, m_P2ButtonsParent);
            p2Btn.image.color = option.Color;
            p2Btn.onClick.AddListener(() => OnP2BallSelected(index));
            p2Btn.GetComponent<RectTransform>().sizeDelta = new Vector2(80, 80);
            m_P2Buttons.Add(p2Btn);
        }
    }

    private void ConfigureButtonParent(Transform parent)
    {
        GridLayoutGroup grid = parent.GetComponent<GridLayoutGroup>();
        if (grid == null) grid = parent.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(80, 80);
        grid.spacing = new Vector2(10, 10);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 5;
        grid.childAlignment = TextAnchor.MiddleCenter;
    }

    private void OnP1BallSelected(int index)
    {
        m_P1SelectedIndex = index;
        ColorOption opt = m_AllColorOptions[index];
        m_SelectManager.SelectPlayer1(opt.Ball, opt.UseFirstColor);
        HighlightSelection(m_P1Buttons, index);
        UpdateBallPreview(ref m_P1BallImageInstance, m_P1BallImageParent, opt.Color);
        UpdateConfirmButtonState();
    }

    private void OnP2BallSelected(int index)
    {
        m_P2SelectedIndex = index;
        ColorOption opt = m_AllColorOptions[index];
        m_SelectManager.SelectPlayer2(opt.Ball, opt.UseFirstColor);
        HighlightSelection(m_P2Buttons, index);
        UpdateBallPreview(ref m_P2BallImageInstance, m_P2BallImageParent, opt.Color);
        UpdateConfirmButtonState();
    }

    private void UpdateBallPreview(ref RawImage currentImage, Transform parent, Color color)
    {
        if (currentImage == null) currentImage = Instantiate(m_BallImagePrefab, parent);
        currentImage.color = color;
    }

    private void UpdateConfirmButtonState()
    {
        m_ConfirmButton.interactable = (m_P1SelectedIndex != -1 && m_P2SelectedIndex != -1);
    }

    private void HighlightSelection(List<Button> buttons, int selectedIndex)
    {
        for (int i = 0; i < buttons.Count; i++)
            buttons[i].transform.localScale = (i == selectedIndex) ? Vector3.one * 1.2f : Vector3.one;
    }

    private void OnConfirm()
    {
        if (m_P1SelectedIndex == -1 || m_P2SelectedIndex == -1) return;
        m_SelectManager.ConfirmPlayer1();
        m_SelectManager.ConfirmPlayer2();
        SetAllButtonsInteractable(false);
        m_ConfirmButton.interactable = false;
    }

    private void SetAllButtonsInteractable(bool state)
    {
        foreach (Button btn in m_P1Buttons) btn.interactable = state;
        foreach (Button btn in m_P2Buttons) btn.interactable = state;
    }
}