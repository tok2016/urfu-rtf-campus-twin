using UnityEngine;

public class SurfaceCommand : Command
{
    private IDraggable _draggable;
    private LayerMask _prevLayers, _newLayers;

    public SurfaceCommand(IDraggable draggable, LayerMask newLayers)
    {
        _draggable = draggable;
        _newLayers = newLayers;
        _prevLayers = draggable.SurfaceLayers;
    }

    public override void Execute()
    {
        _draggable.SurfaceLayers = _newLayers;
        base.Execute();
    }

    public override void Undo()
    {
        _draggable.SurfaceLayers = _prevLayers;
        base.Undo();
    }
}
