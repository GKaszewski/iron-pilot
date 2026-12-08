using ModLoader.Framework.Settings;

namespace IronPilot;

// Stored at "VTOL VR/@Mod Loader/Settings/gabrielkaszewski.IronPilot/IronPilotSettings.toml".
public class IronPilotSettings : BaseSettings {
    // Screen never blacks out (positive G) or reds out (negative G).
    public bool NoBlackout = true;

    // Pilot can't be killed by extreme instantaneous G.
    public bool NoGDeath = true;

    // Pulling G can't damage or tear parts off the aircraft.
    public bool NoOverstress = false;

    // Nothing can damage the aircraft: weapons, collisions, G. Scripted kills (mission events) still apply.
    public bool Invincible = false;
}
