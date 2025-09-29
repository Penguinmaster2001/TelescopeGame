
using Godot;



public partial class Computer : Node3D
{
    [Export]
    private ComputerSelectable _computerCollision;

    [Export]
    public string InfoText;



    public override void _Ready()
    {
        _computerCollision.InfoText = InfoText;
        _computerCollision.Node = this;
    }
}
