using System;
using System.Collections.Generic;
using System.Text;

class prioritaria : entrega
{
    public prioritaria(string remetente, DateTime dataEnvio, double peso, double distancia)
        : base(remetente, dataEnvio, peso, distancia, 0.5)
    {
    }
}