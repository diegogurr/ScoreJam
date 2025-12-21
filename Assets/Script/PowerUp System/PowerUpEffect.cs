using UnityEngine;

public enum PowerUpKind
{
    PlayerMoveSpeedMult,     // >1 buff
    SlideCooldownMult,       // <1 buff
    NpcSpeedMult,            // <1 debuff npc
    NpcScaleMult,            // >1 “npc size +”
    RefereeViewDistanceMult, // <1 debuff referee
    RefereeConeAngleMult,    // <1 debuff referee
    RefereeRotationSpeedMult // <1 debuff referee
}

[CreateAssetMenu(menuName = "ScoreJam/PowerUp Effect", fileName = "PU_")]
public class PowerUpEffect : ScriptableObject
{
    public string title;
    [TextArea] public string description;

    public PowerUpKind kind;

    [Tooltip("Moltiplicatore: 1 = no change. 1.2 = +20%. 0.8 = -20%.")]
    public float multiplier = 1f;
}