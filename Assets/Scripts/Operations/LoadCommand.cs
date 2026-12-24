using RuntimeModelImport;
using System.IO;
using UnityEngine;

public class LoadCommand
{
    private readonly ObjImportUi _objImport;
    public readonly ObjectsDatabase.ObjectData objectData;

    public LoadCommand(ObjImportUi objImportUi, ObjectsDatabase.ObjectData objectData)
    {
        _objImport = objImportUi;
        this.objectData = objectData;
    }

    public void Execute()
    {
        try
        {
            string extension = Path.GetExtension(objectData.ModelPath).ToLowerInvariant();
            if (extension != ".glb" && extension != ".gltf" && extension != ".obj")
            {
                return;
            }

            if (extension == ".obj")
            {
                _objImport.ObjFactory.Import(objectData.ModelPath, objectData.Name, null);
            }
            else
            {
                _objImport.GltfFactory.Import(objectData.ModelPath, objectData.Name, null);
            }
        }
        catch
        {
            LoadCommandsManager.IsBusy = false;
        }
    }
}
