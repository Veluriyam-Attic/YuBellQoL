using Microsoft.Xna.Framework.Input;

namespace YuBellQoL.Features.SelectAmmo;

public class UISystem : ModSystem
{

    public static UserInterface Interface;

    public static SelectUI UI;

    public override void Load()
    {
        Interface = new UserInterface();

        UI = new SelectUI();

        UI.Activate();
    }

    public override void UpdateUI(GameTime gameTime)
    {

        if (Main.keyState.IsKeyDown(Keys.RightAlt) && !Main.oldKeyState.IsKeyDown(Keys.RightAlt))
        {
            if (Interface.CurrentState == null)
                Interface.SetState(UI);
            else
                Interface.SetState(null);
        }

        //Interface.Draw(Main.spriteBatch, gameTime);

        Interface.Update(gameTime);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

        if (mouseTextIndex != -1)
        {
            layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer(
            "YuBellQoL: SelectUI",
            delegate
            {
                Interface.Draw(Main.spriteBatch, new GameTime());
                return true;
            },
            InterfaceScaleType.UI
            ));
        }
    }
}