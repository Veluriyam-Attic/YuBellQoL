using Terraria.GameContent;
using Terraria.ID;
using static Terraria.GameContent.Animations.IL_Actions.Sprites;

namespace YuBellQoL.Features.SelectAmmo;

public class SelectUI : UIState
{
    UIText title = new UIText("选择弹药");
    UIText weaponName = new UIText("选择弹药");
    UIText ammoName = new UIText("选择弹药");
    UIText ammoTypeName = new UIText("");

    UIPanel panel = new UIPanel();
    public DragBar dragBar = new DragBar();
    public static TargetSlot targetWeapon = new(true);
    public static TargetSlot targetAmmo = new(false);

    public class DragBar : UIElement
    {
        private Vector2 offset = Vector2.Zero; // 按下时，鼠标相对面板左上角的偏移
        private bool moving;

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            if (evt.Target != this)
                return;

            moving = true;
            offset = evt.MousePosition - Parent.GetOuterDimensions().Position();
        }

        public override void LeftMouseUp(UIMouseEvent evt)
        {
            moving = false;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime); // 必须调用，否则鼠标事件不会触发

            if (moving)
            {
                Parent.Left.Set(Main.MouseScreen.X - offset.X, 0f);
                Parent.Top.Set(Main.MouseScreen.Y - offset.Y, 0f);
                Parent.HAlign = 0f;
                Parent.VAlign = 0f;
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
    }

    public class TargetSlot : UIElement
    {
        private bool _isWeapon = new bool();

        public TargetSlot(bool IsWeapon) => _isWeapon = IsWeapon;

        internal Item _item = new Item();

        public override void Update(GameTime gameTime)
        {
            Main.LocalPlayer.mouseInterface = true;
            base.Update(gameTime);
        }

        public override void LeftClick(UIMouseEvent evt)
        {

            if (!targetWeapon._item.IsAir)
            {
                int ammotype = targetWeapon._item.GetGlobalItem<SelectAmmoGlobalItem>().AmmoType;
                if (ammotype != 0)
                    targetAmmo._item = new Item(ammotype);
            }

            if (_isWeapon)
            {
                if (!Main.mouseItem.IsAir)
                    if (Main.mouseItem.useAmmo == AmmoID.None)
                        return;

                Item mouseitem = Main.mouseItem.Clone();
                Item currentitem = _item.Clone();
                if (_item.IsAir)
                    Main.mouseItem.TurnToAir();
                else

                    Main.mouseItem = currentitem.Clone();

                _item = mouseitem.Clone();
            }
            else
            {
                _item = Main.mouseItem.Clone();
            }
            if (_item.IsAir)
                _item = new Item();
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(
                TextureAssets.InventoryBack9.Value,
                GetInnerDimensions().Position(),
                null,
                Color.White,
                0f,
                Vector2.Zero,
                1,
                SpriteEffects.None,
                0f
            );

            Texture2D texture = TextureAssets.Item[_item.type].Value;
            Rectangle frame = Main.itemAnimations[_item.type]?.GetFrame(texture) ?? texture.Frame();

            float m = (TextureAssets.InventoryBack9.Value.Height - 10f) / (float)Math.Max(frame.Width, frame.Height);

            float newWidth = (frame.Width * m);
            float newHeight = (frame.Height * m);

            Vector2 position = GetInnerDimensions().Center() - new Vector2(newWidth / 2, newHeight / 2);

            spriteBatch.Draw(
                texture,
                new Rectangle((int)position.X, (int)position.Y, (int)newWidth, (int)newHeight),
                frame,
                Color.White
            );
        }
    }

    public override void OnInitialize()
    {
        panel.Width.Set(300, 0f);
        panel.Height.Set(300, 0f);
        panel.HAlign = 0.5f;
        panel.VAlign = 0.5f;
        Append(panel);

        title.Top.Set(5, 0f);
        title.HAlign = 0.5f;
        title.SetText(Language.GetTextValue("选择弹药"));
        panel.Append(title);

        dragBar.Width.Set(0, 1f);
        dragBar.Height.Set(25, 0f);
        panel.Append(dragBar);

        targetWeapon.Height.Set(TextureAssets.InventoryBack9.Value.Height, 0f);
        targetWeapon.Width.Set(TextureAssets.InventoryBack9.Value.Width, 0f);
        targetWeapon.Top.Set(25, 0f);
        targetAmmo.HAlign = 0f;
        panel.Append(targetWeapon);

        targetAmmo.Height.Set(TextureAssets.InventoryBack9.Value.Height, 0f);
        targetAmmo.Width.Set(TextureAssets.InventoryBack9.Value.Width, 0f);
        targetAmmo.Top.Set(25, 0f);
        targetAmmo.HAlign = 1f;
        panel.Append(targetAmmo);

        weaponName.Height.Set(25, 0f);
        weaponName.HAlign = 0.5f;
        weaponName.Top.Set(25 + TextureAssets.InventoryBack9.Value.Height, 0f);
        panel.Append(weaponName);

        ammoName.Height.Set(25, 0f);
        ammoName.HAlign = 0.5f;
        ammoName.Top.Set(50 + TextureAssets.InventoryBack9.Value.Height, 0f);
        panel.Append(ammoName);

        ammoTypeName.Height.Set(25, 0f);
        ammoTypeName.HAlign = 0.5f;
        ammoTypeName.Top.Set(75 + TextureAssets.InventoryBack9.Value.Height, 0f);
        panel.Append(ammoTypeName);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (targetWeapon._item.IsAir)
            return;

        targetWeapon._item.GetGlobalItem<SelectAmmoGlobalItem>().AmmoType = targetAmmo._item.type;
        targetWeapon._item.GetGlobalItem<SelectAmmoGlobalItem>().Modified = true ;

        if (targetAmmo._item.type == 0)
            if (targetWeapon._item.GetGlobalItem<SelectAmmoGlobalItem>().Modified)
                targetWeapon._item.GetGlobalItem<SelectAmmoGlobalItem>().Modified = false;

        weaponName.SetText(Language.GetTextValue($"武器名字:{targetWeapon._item.Name}"));
        ammoName.SetText(Language.GetTextValue($"弹药:{targetAmmo._item.Name}"));
        ammoTypeName.SetText(Language.GetTextValue($"武器使用弹药类型:{Lang.GetItemName(targetWeapon._item.useAmmo)}"));
    }
}
