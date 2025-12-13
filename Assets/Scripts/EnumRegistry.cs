using UnityEngine;

public class EnumRegistry
{
    public enum CameraMovementType { Slow, Immediate }
    public enum PlayerMovementType { Force, LinearVelocity }

    public enum EnemyBehavior { Random, Tracking, PathFind}

    public enum EnemyDebugLogging { On, Off}

}

// NOTE: enums can also be defined outside of classes.
//  downside: possible name clashes
//  upside: a lot less typing / fewer words in your code

// like this:
public enum MoreMovement { One, Two }
