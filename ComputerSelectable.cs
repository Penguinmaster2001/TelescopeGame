
using Godot;


public partial class ComputerSelectable : Area3D, ISelectable
{
    public Node Node { get; set;}

    public string InfoText { get; set; }
}
