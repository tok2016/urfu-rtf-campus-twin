using UnityEngine;

public class NameCommand : Command
{
    private IAssetInstance _object;
    private string _prevName, _newName;

    public NameCommand(IAssetInstance objectToRename, string newName)
    {
        _object = objectToRename;
        _newName = newName;
        _prevName = objectToRename.Name;
    }

    public override void Execute()
    {
        _object.Name = _newName;
        base.Execute();
    }

    public override void Undo()
    {
        _object.Name = _prevName;
        base.Undo();
    }
}
