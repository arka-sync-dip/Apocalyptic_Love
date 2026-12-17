using System.Collections;
using TMPro;
using UnityEngine;

public class HintUI : MonoBehaviour
{
    private static HintUI instance;

    [SerializeField] private TMP_Text hintText;
    [SerializeField] private float showTime = 2f;

    private Coroutine routine;

    private void Awake()
    {
        instance = this;
        hintText.text = "";
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void Show(string message)
    {
        if (instance == null) return;
        if (instance.routine != null) instance.StopCoroutine(instance.routine);
        instance.routine = instance.StartCoroutine(instance.ShowRoutine(message));
    }

    private IEnumerator ShowRoutine(string message)
    {
        hintText.text = message;
        yield return new WaitForSecondsRealtime(showTime);
        hintText.text = "";
    }
}
