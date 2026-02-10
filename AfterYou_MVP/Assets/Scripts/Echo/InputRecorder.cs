using System.Collections.Generic;
using UnityEngine;

public class InputRecorder : MonoBehaviour
{
    public List<InputFrame> frames = new List<InputFrame>();
    public PlayerController player;

    private float timer;

    void OnEnable()
    {
        frames.Clear();
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;

        InputFrame frame = new InputFrame
        {
            time = timer,
            position = player.transform.position
        };

        frames.Add(frame);
    }

}
