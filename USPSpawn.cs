using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Entities;
using CounterStrikeSharp.API.Modules.Utils;

namespace USPSpawn;

public class USPSpawn : BasePlugin
{
    public override string ModuleName => "USP Spawn";
    public override string ModuleVersion => "1.0.0";
    public override string ModuleAuthor => "picrate";

    public override void Load(bool hotReload)
    {
        RegisterEventHandler<EventPlayerSpawn>(OnPlayerSpawn);
    }

    private HookResult OnPlayerSpawn(EventPlayerSpawn @event, GameEventInfo info)
    {
        var player = @event.Userid;

        if (player == null || !player.IsValid)
            return HookResult.Continue;

        // Только КТ
        if (player.Team != CsTeam.CounterTerrorist)
            return HookResult.Continue;

        Server.NextFrame(() =>
        {
            if (!player.IsValid)
                return;

            // Удаляем P2000
            foreach (var weapon in player.PlayerPawn.Value!.WeaponServices!.MyWeapons)
            {
                if (weapon.Value != null &&
                    weapon.Value.DesignerName == "weapon_hkp2000")
                {
                    weapon.Value.Remove();
                }
            }

            // Выдаем USP-S
            player.GiveNamedItem("weapon_usp_silencer");
        });

        return HookResult.Continue;
    }
}
