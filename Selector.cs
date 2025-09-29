
using System;
using System.Collections.Generic;
using Godot;



public partial class Selector : RayCast3D
{
    private static readonly List<Action<SelectionInfo>> _currentSelectionHandlers = [];
    private static readonly List<Action<SelectionInfo>> _newSelectionHandlers = [];
    private static readonly List<Action> _deselectionHandlers = [];



    public static void SubscribeCurrentSelection(Action<SelectionInfo> currentSelectionHandler)
    {
        _currentSelectionHandlers.Add(currentSelectionHandler);
    }



    public static void SubscribeNewSelection(Action<SelectionInfo> newSelectionHandler)
    {
        _newSelectionHandlers.Add(newSelectionHandler);
    }



    public static void SubscribeDeselection(Action deselectionHandler)
    {
        _deselectionHandlers.Add(deselectionHandler);
    }



    private static void PublishCurrentSelection(SelectionInfo selectable)
    {
        foreach (var handler in _currentSelectionHandlers)
        {
            handler.Invoke(selectable);
        }
    }



    private static void PublishNewSelection(SelectionInfo selectable)
    {
        foreach (var handler in _newSelectionHandlers)
        {
            handler.Invoke(selectable);
        }
    }



    private static void PublishDeselection()
    {
        foreach (var handler in _deselectionHandlers)
        {
            handler.Invoke();
        }
    }



    public static SelectionInfo LastSelection { get; private set; }
    public static bool Selecting { get; private set; }



    public override void _PhysicsProcess(double delta)
    {
        if (GetCollider() is ISelectable selectable)
        {
            var point = GetCollisionPoint();
            LastSelection = new(selectable, GlobalPosition.DistanceTo(point), point);
            PublishCurrentSelection(LastSelection);

            if (!Selecting)
            {
                Selecting = true;
                PublishNewSelection(LastSelection);
            }
        }
        else
        {
            if (Selecting)
            {
                Selecting = false;
                PublishDeselection();
            }
        }
    }
}
