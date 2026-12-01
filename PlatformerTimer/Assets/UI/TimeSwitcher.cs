using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class TimeSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject[] pastObjects;
    [SerializeField] private GameObject[] presentObjects;
    [SerializeField] private GameObject[] futureObjects;

    private const string ActiveClass = "time-button--active";

    private Button btnPast, btnPresent, btnFuture;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        btnPast    = root.Q<Button>("btn-past");
        btnPresent = root.Q<Button>("btn-present");
        btnFuture  = root.Q<Button>("btn-future");

        btnPast.clicked    += ShowPast;
        btnPresent.clicked += ShowPresent;
        btnFuture.clicked  += ShowFuture;

        ShowPresent();
    }

    private void OnDisable()
    {
        btnPast.clicked    -= ShowPast;
        btnPresent.clicked -= ShowPresent;
        btnFuture.clicked  -= ShowFuture;
    }

    private void ShowPast()    => Show(pastObjects,    btnPast);
    private void ShowPresent() => Show(presentObjects, btnPresent);
    private void ShowFuture()  => Show(futureObjects,  btnFuture);
    
    private void Show(GameObject[] target, Button activeButton)
    {
        SetGroup(pastObjects,    target == pastObjects);
        SetGroup(presentObjects, target == presentObjects);
        SetGroup(futureObjects,  target == futureObjects);

        btnPast.RemoveFromClassList(ActiveClass);
        btnPresent.RemoveFromClassList(ActiveClass);
        btnFuture.RemoveFromClassList(ActiveClass);
        activeButton.AddToClassList(ActiveClass);
    }

    private void SetGroup(GameObject[] group, bool active)
    {
        foreach (var obj in group)
        {
            if (obj != null) obj.SetActive(active);
        }
    }
}
