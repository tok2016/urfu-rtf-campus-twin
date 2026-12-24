using UnityEngine;

public class SurfaceCommand : Command
{
    private readonly Binding _binding;
    private LayerMask _prevLayers, _newLayers;

    public SurfaceCommand(Binding binding, LayerMask newLayers)
    {
        _binding = binding;
        _newLayers = newLayers;
        _prevLayers = binding.SurfaceLayers;
    }

    public override void Execute()
    {
        _binding.SurfaceLayers = _newLayers;
        base.Execute();
    }

    public override void Undo()
    {
        _binding.SurfaceLayers = _prevLayers;
        base.Undo();
    }
}
