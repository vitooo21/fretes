using System;
using System.Collections.Generic;
using System.Text;

class expresso : entrega
{
    public expresso(string remetente, DateTime dataEnvio, double peso, double distancia)
        : base(remetente, dataEnvio, peso, distancia, 1)
    {
    }
}