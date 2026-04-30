namespace QbiTools.Components;
using System;
using System.IO;
    
public  class FileCheck
{
    private readonly  string pathUser = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    private readonly string nameFile = ".QbitTool.json";
    
    public bool createFileConf()
    {
        string rutaCompleta = CombinarRutaYArchivo();
        
        if (File.Exists(rutaCompleta))
        {
            return false;
        } else
        {
            using (File.Create(rutaCompleta));
            return true;
        }
    }

    public bool checkFileExist()
    {
        string rutaCompleta = CombinarRutaYArchivo();

        if (File.Exists(rutaCompleta))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
    
    public String  CombinarRutaYArchivo()
    {
        string rutaCompleta = Path.Combine(pathUser, nameFile);
        return rutaCompleta;
    }
}