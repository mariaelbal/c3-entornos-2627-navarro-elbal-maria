namespace refactorizacion4;

public class Personaje
{
    private string _nombre;
    public string Nombre
    {
        get { return _nombre; }
        set { _nombre = value; }
    }

    private string _clase;
    public string Clase
    {
        get { return _clase; }
        set { _clase = value; }
    }

    private int _puntosVida;
    public int PuntosVida
    {
        get { return _puntosVida; }
        set { _puntosVida = value; }
    }

    private int _experiencia;
    public int Experiencia
    {
        get { return _experiencia; }
        set { _experiencia = value; }
    }

    private int _nivel;
    public int Nivel
    {
        get { return _nivel; }
        set { _nivel = value; }
    }

    public void Inicializar()
    {
        _puntosVida = 100;
        _experiencia = 0;
        _nivel = 1;
    }

    public void RecibirDanio(int danio)
    {
        _puntosVida -= danio;
    }

    public void Curar(int puntos)
    {
        _puntosVida += puntos;
    }

    public void GanarExperiencia(int puntos)
    {
        _experiencia += puntos;
        if (_experiencia >= 100)
        {
            _nivel++;
            _experiencia -= 100;
        }
    }

    public string ObtenerEstado()
    {
        return $"{_nombre} ({_clase}) - Nivel {_nivel} | Vida: {_puntosVida} HP | XP: {_experiencia}/100";
    }
}