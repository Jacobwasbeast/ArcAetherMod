namespace ArcAether.Mobs.Mounts;

internal interface IWingedBird
{
    BirdWings Wings { get; }
    bool IsGrounded { get; }
}
