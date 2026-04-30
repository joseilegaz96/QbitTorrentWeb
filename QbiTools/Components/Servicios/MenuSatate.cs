namespace QbiTools.Components;

public class MenuSatate
{
    public bool QbitActivo { get; private set; }

    public event Action? OnChange;

    public void SetQbitEstado(bool activo)
    {
        QbitActivo = activo;
        OnChange?.Invoke();
    }
}

