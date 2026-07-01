using Vintagestory.API.Client;

namespace VSParty.Client.UI
{
    // Concrete dialog implementation for VSParty guild list
    public class VsPartyGuildsDialog : GuiDialogGeneric
    {
        public VsPartyGuildsDialog(ICoreClientAPI capi, string title, string body) : base(title, capi)
        {
            ComposeDialog(body);
        }

        private void ComposeDialog(string body)
        {
            ElementBounds textBounds = ElementBounds.Fixed(0, 0, 400, 300);

            ElementBounds bgBounds = ElementBounds.Fill.WithFixedPadding(GuiStyle.ElementToDialogPadding);
            bgBounds.BothSizing = ElementSizing.FitToChildren;
            bgBounds.WithChildren(textBounds);

            ElementBounds dialogBounds = ElementStdBounds.AutosizedMainDialog
                .WithAlignment(EnumDialogArea.CenterMiddle);

            SingleComposer = capi.Gui.CreateCompo("vspartyguilds", dialogBounds)
                .AddShadedDialogBG(bgBounds)
                .AddDialogTitleBar(DialogTitle, OnTitleBarCloseClicked)
                .BeginChildElements(bgBounds)
                    .AddStaticText(body, CairoFont.WhiteDetailText(), textBounds)
                .EndChildElements()
                .Compose();
        }

        // Update the text if we already have a dialog and just want to refresh its contents
        public void UpdateBody(string body)
        {
            ComposeDialog(body);
        }

        private void OnTitleBarCloseClicked()
        {
            TryClose();
        }

        public override void OnGuiClosed()
        {
            base.OnGuiClosed();
        }

        // Let ESC close it, and keep this dialog non-modal to gameplay
        public override bool PrefersUngrabbedMouse => true;
    }
}
