
using Godot;



public partial class SelectableLabel : Label
{
    public override void _Ready()
    {
        Selector.SubscribeNewSelection(OnNewSelection);
        Selector.SubscribeCurrentSelection(OnSelection);
        Selector.SubscribeDeselection(OnDeselection);
    }



    private void OnNewSelection(SelectionInfo info)
    {
        Show();
    }



    private void OnSelection(SelectionInfo selectionInfo)
    {
        if (!string.IsNullOrWhiteSpace(selectionInfo.Selectable.InfoText))
        {
            Text = $"{selectionInfo.Selectable.InfoText}\nDist: {selectionInfo.Distance:0.00}m";
        }
    }



    private void OnDeselection()
    {
        Hide();
    }
}
