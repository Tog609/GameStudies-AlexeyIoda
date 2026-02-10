using System.Collections.Generic;
using UnityEngine;

public class EchoPlayer : MonoBehaviour
{
    public List<InputFrame> frames;
    private float timer;
    private int index;

    void Update()
    {
        if (frames == null || frames.Count < 2) return;

        timer += Time.deltaTime;

        // находим два кадра, между которыми нужно интерполировать
        while (index < frames.Count - 1 && frames[index + 1].time <= timer)
            index++;

        InputFrame frameA = frames[index];
        InputFrame frameB = frames[Mathf.Min(index + 1, frames.Count - 1)];

        float t = 0f;
        if (frameB.time != frameA.time)
            t = (timer - frameA.time) / (frameB.time - frameA.time);

        transform.position = Vector2.Lerp(frameA.position, frameB.position, t);
    }

    public void StartEcho(List<InputFrame> recordedFrames)
    {
        frames = recordedFrames;
        index = 0;
        timer = 0f;
    }
}
