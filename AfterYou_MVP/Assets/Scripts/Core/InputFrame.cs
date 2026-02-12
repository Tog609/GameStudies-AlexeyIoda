using System;
using UnityEngine; // <- обязательно для Vector2

[Serializable]
public struct InputFrame
{
    public float time;       // время кадра
    public Vector2 position; // позиция игрока
}
