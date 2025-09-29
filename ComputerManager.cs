
using System.Collections.Generic;
using Godot;



public partial class ComputerManager : Node3D
{
    private readonly List<Computer> _computers = [];



    public override void _Ready()
    {
        foreach (var child in GetChildren())
        {
            if (child is Computer computer)
            {
                _computers.Add(computer);
            }
        }
    }
}
