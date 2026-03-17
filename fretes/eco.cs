using System;
using System.Collections.Generic;
using System.Text;

class eco : entrega
{
    public eco(string remetente, DateTime dataEnvio, double peso, double distancia)
        : base(remetente, dataEnvio, peso, distancia, 3)
    {
    }
}