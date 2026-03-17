using System;
using System.Collections.Generic;
using System.Text;

class entrega
{
    public string Remetente { get; set; }
    public DateTime DataEnvio { get; set; }
    public double Peso { get; set; }
    public double Distancia { get; set; }

    protected double Coeficiente;

    public entrega(string remetente, DateTime dataEnvio, double peso, double distancia, double coeficiente)
    {
        Remetente = remetente;
        DataEnvio = dataEnvio;
        Peso = peso;
        Distancia = distancia;
        Coeficiente = coeficiente;
    }

    public double CalcularPreco()
    {
        return (Distancia * 10 + Peso / 10) / Coeficiente;
    }

    public string GerarCodigo()
    {
        return Remetente + DataEnvio.ToString("yyyyMMdd") + Peso;
    }
}
