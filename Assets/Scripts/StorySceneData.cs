using System;
using UnityEngine;

[Serializable]
public class StorySceneData
{
    [Tooltip("场景背景图")]
    public Sprite background;

    [TextArea(3, 6)]
    [Tooltip("场景文字内容")]
    public string text;

    [Tooltip("打字速度（秒/字），越小越快")]
    public float typeSpeed = 0.05f;
}