using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]

public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private CardSystem cardSystem;
    [SerializeField] private int handIndex;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private PlayerController controller;

    [SerializeField] private EnergySystem energy;

    private CanvasGroup canvasGroup;

    private Vector3 startPosition;
    private RectTransform handPanel;

    private Image background;

    [SerializeField] private DragPreview preview;

    private bool hiddenByDrag;

    private void Start()
    {
        cardSystem.HandChanged += Refresh;
        handPanel = (RectTransform)transform.parent;

        canvasGroup = GetComponent<CanvasGroup>();

        background = GetComponent<Image>();

        Refresh();
    }

    private void OnDestroy()
    {
        cardSystem.HandChanged -= Refresh;
    }

    private void Refresh()
    {
        CardData card = cardSystem.GetHandCard(handIndex);

        nameText.text = card.displayName;
        costText.text = card.cost.ToString();

        if (card.cardArt != null)
        {
            background.sprite = card.cardArt;
            background.color = Color.white;
            background.preserveAspect = true;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        AudioManager.Play(AudioManager.Instance?.cardPick, 0.65f);
        startPosition = transform.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;

        bool overHand = RectTransformUtility.RectangleContainsScreenPoint(handPanel, eventData.position);
        hiddenByDrag = !overHand;

        if (overHand || !TryGetGroundPoint(eventData.position, out Vector3 point))
        {
            preview.Hide();
            return;
        }

        CardData card = cardSystem.GetHandCard(handIndex);
        preview.Show(card, point, controller.CanPlace(card, point));
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        hiddenByDrag = false;
        transform.position = startPosition;
        preview.Hide();

        if (RectTransformUtility.RectangleContainsScreenPoint(handPanel, eventData.position))
            return;

        if (TryGetGroundPoint(eventData.position, out Vector3 point))
            controller.TryPlayCard(handIndex, point);
    }

    private void Update()
    {
        if (hiddenByDrag)
        {
            canvasGroup.alpha = 0f;
            return;
        }

        CardData card = cardSystem.GetHandCard(handIndex);
        canvasGroup.alpha = energy.CanSpend(card.cost) ? 1f : 0.45f;
    }

    private bool TryGetGroundPoint(Vector2 screenPosition, out Vector3 point)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        Plane ground = new Plane(Vector3.up, Vector3.zero);

        if (ground.Raycast(ray, out float distance))
        {
            point = ray.GetPoint(distance);
            return true;
        }

        point = Vector3.zero;
        return false;
    }
}
