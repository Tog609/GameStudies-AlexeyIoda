using UnityEngine;
using TMPro;

public class LevelIntro : MonoBehaviour
{
    public TextMeshProUGUI levelText;
    public float showTime = 2f;

    void Start()
    {
        StartCoroutine(ShowLevelText());
    }

    System.Collections.IEnumerator ShowLevelText()
    {
        levelText.gameObject.SetActive(true);

        yield return new WaitForSeconds(showTime);

        levelText.gameObject.SetActive(false);
    }
}
