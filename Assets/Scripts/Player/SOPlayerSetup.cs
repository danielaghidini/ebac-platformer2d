using UnityEngine;

// Arquivo que guarda toda a configuracao do personagem
[CreateAssetMenu]
public class SOPlayerSetup : ScriptableObject
{
    [Header("Speed Setup")]
    public float speed = 14f;
    public float speedRun = 24f;
    public float forceJump = 34f;
    public float friction = 80f;

    [Header("Animation Setup")]
    public string boolRun = "Run";
}
