using System;
using UnityEngine;
using UnityEngine.UI;

// Rules of the haggle. Plain C#, no UI, so it is easy to tune.
namespace VampireStudios.Systems{
public class BargainSession
{
    public enum Result { Deal, Counter, WalkedAway }

    public int CustomerOffer { get; private set; }
    public int Patience { get; private set; }
    public int DealPrice { get; private set; }
    public string Line { get; private set; }

    readonly int maxBudget;   // hidden from the player
    int lastAsk = int.MaxValue;

    public BargainSession(int shopPrice)
    {
        // Each customer is different: some have more money, some more patience.
        maxBudget = Mathf.Max(1, Mathf.RoundToInt(shopPrice * UnityEngine.Random.Range(0.9f, 1.3f)));
        int opening = Mathf.RoundToInt(shopPrice * UnityEngine.Random.Range(0.65f, 0.85f));
        CustomerOffer = Mathf.Clamp(opening, 1, maxBudget);
        Patience = UnityEngine.Random.Range(3, 6);
        Line = $"Hmm, that's a bit much. Would you do ${CustomerOffer}?";
    }

    public Result Offer(int ask)
    {
        if (ask <= CustomerOffer) return Close(ask);

        bool greedy = ask > maxBudget * 1.25f;
        bool stubborn = ask >= lastAsk;   // you didn't come down at all
        lastAsk = ask;

        // Close enough, or they're tired of arguing but can still afford it.
        int comfortable = CustomerOffer + Mathf.CeilToInt((maxBudget - CustomerOffer) * 0.5f);
        if (ask <= maxBudget && (ask <= comfortable || Patience <= 1)) return Close(ask);

        Patience -= (greedy || stubborn) ? 2 : 1;
        if (Patience <= 0)
        {
            Line = "No, that's too expensive. I'll go somewhere else.";
            return Result.WalkedAway;
        }

        float give = (greedy || stubborn) ? 0.15f : 0.4f;
        int target = Mathf.Min(ask, maxBudget);
        int raised = CustomerOffer + Mathf.CeilToInt((target - CustomerOffer) * give);
        CustomerOffer = Mathf.Max(CustomerOffer, Mathf.Min(raised, ask - 1));

        if (Patience == 1) Line = $"Last offer: ${CustomerOffer}. Take it or leave it.";
        else if (greedy) Line = $"Are you serious?! I can give ${CustomerOffer}.";
        else if (stubborn) Line = $"You're not even trying! ${CustomerOffer}.";
        else Line = $"Come on, meet me halfway. ${CustomerOffer}?";
        return Result.Counter;
    }

    Result Close(int price)
    {
        DealPrice = price;
        Line = $"Deal! ${price} it is.";
        return Result.Deal;
    }
}

// Popup that lives in the scene (---UI---/BargainPanel, hidden until needed).
public class BargainPanel : MonoBehaviour
{
    [SerializeField] private Text lineText, askText, moodText;
    [SerializeField] private Button minusButton, plusButton, offerButton, takeButton, noDealButton;

    BargainSession session;
    Action<int> onDeal;
    Action onNoDeal;
    int ask, step, maxAsk;
    CursorLockMode oldLock;
    bool oldVisible;

    void Awake()
    {
        minusButton.onClick.AddListener(() => Change(-step));
        plusButton.onClick.AddListener(() => Change(step));
        offerButton.onClick.AddListener(MakeOffer);
        takeButton.onClick.AddListener(() => Finish(session.CustomerOffer));
        noDealButton.onClick.AddListener(() => Finish(null));
    }

    public void Open(int shopPrice, Action<int> deal, Action noDeal)
    {
        if (gameObject.activeSelf) return;   // ignore double clicks

        onDeal = deal;
        onNoDeal = noDeal;
        session = new BargainSession(shopPrice);
        ask = shopPrice;
        step = Mathf.Max(1, Mathf.RoundToInt(shopPrice * 0.05f));
        maxAsk = shopPrice * 3;

        oldLock = Cursor.lockState;
        oldVisible = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        gameObject.SetActive(true);
        SetButtons(true);
        Refresh();
    }

    // In Play mode: right-click this component > Test Bargaining.
    [ContextMenu("Test Bargaining")]
    void Test() => Open(30, p => Logger.Log(""), () => Logger.Log(""));

    void Change(int delta)
    {
        ask = Mathf.Clamp(ask + delta, 1, maxAsk);
        Refresh();
    }

    void MakeOffer()
    {
        var result = session.Offer(ask);
        Refresh();
        if (result == BargainSession.Result.Counter) return;

        // Let the player read the customer's reply before closing.
        SetButtons(false);
        Invoke(result == BargainSession.Result.Deal ? nameof(FinishDeal) : nameof(FinishNoDeal), 1.5f);
    }

    void FinishDeal() => Finish(session.DealPrice);
    void FinishNoDeal() => Finish(null);

    void Finish(int? price)
    {
        Cursor.lockState = oldLock;
        Cursor.visible = oldVisible;
        gameObject.SetActive(false);

        if (price.HasValue) onDeal?.Invoke(price.Value);
        else onNoDeal?.Invoke();
    }

    void SetButtons(bool on)
    {
        foreach (var b in new[] { minusButton, plusButton, offerButton, takeButton, noDealButton })
            b.interactable = on;
    }

    void Refresh()
    {
        lineText.text = session.Line;
        askText.text = $"${ask}";
        moodText.text = session.Patience >= 3 ? "Customer: calm"
                      : session.Patience == 2 ? "Customer: getting annoyed"
                      : "Customer: about to leave";
    }
}
}