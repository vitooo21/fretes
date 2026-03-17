using System;
using System.Collections.Generic;
using System.Text;

class normal : entrega
{
    public normal(string remetente, DateTime dataEnvio, double peso, double distancia)
        : base(remetente, dataEnvio, peso, distancia, 2)
    {
    }
}
