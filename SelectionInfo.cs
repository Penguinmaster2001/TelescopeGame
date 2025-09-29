
using Godot;



public class SelectionInfo
{
    public ISelectable Selectable { get; }
    public float Distance { get; }
    public Vector3 Point { get; }



    public SelectionInfo(ISelectable selectable, float distance, Vector3 point)
    {
        Selectable = selectable;
        Distance = distance;
        Point = point;
    }
}
