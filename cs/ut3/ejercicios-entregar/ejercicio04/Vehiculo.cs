public class Vehiculo
{
    private string _modelo;
    public string Modelo
    {
        get { return _modelo; }
        set { _modelo = value; }
    }

    private string _matricula;
    public string Matricula
    {
        get { return _matricula; }
        set { _matricula = value; }
    }

    private double _kilometraje;
    public double Kilometraje
    {
        get { return _kilometraje; }
        set { _kilometraje = value; }
    }

    private double _litrosCombustible;
    public double LitrosCombustible
    {
        get { return _litrosCombustible; }
        set { _litrosCombustible = value; }
    }

    private double _precioDia;
    public double PrecioDia
    {
        get { return _precioDia; }
        set { _precioDia = value; }
    }

    public void RegistrarViaje(double kmRecorridos, double litrosConsumidos)
    {
        _kilometraje += kmRecorridos;
        _litrosCombustible -= litrosConsumidos;
    }

    public void Repostar(double litros)
    {
        _litrosCombustible += litros;
    }

    public void ActualizarTarifa(double nuevoPrecio, double porcentajeDescuento)
    {
        _precioDia = nuevoPrecio * (1 - (porcentajeDescuento / 100));
    }

    public double CalcularCosteAlquiler(int dias)
    {
        return dias * _precioDia;
    }

    public string ObtenerFicha()
    {
        return $"Vehículo: {_modelo} [{_matricula}] | Km: {_kilometraje} | Depósito: {_litrosCombustible}L | Tarifa: {_precioDia}€/día";
    }
}