using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartManager : MonoBehaviour
{
    public GameObject echoPrefab;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            InputRecorder recorder = FindObjectOfType<InputRecorder>();
            if (recorder != null)
            {
                EchoDataHolder.frames = new System.Collections.Generic.List<InputFrame>(recorder.frames);
            }

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void Start()
    {
        if (EchoDataHolder.frames == null || EchoDataHolder.frames.Count == 0)
            return;

        GameObject echo = Instantiate(echoPrefab);
        EchoPlayer echoPlayer = echo.GetComponent<EchoPlayer>();
        echoPlayer.frames = EchoDataHolder.frames;
    }
}
