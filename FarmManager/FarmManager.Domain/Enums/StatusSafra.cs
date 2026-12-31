using System;
using System.Collections.Generic;
using System.Text;

namespace FarmManager.Domain.Enums
{
    public enum StatusSafra
    { 
        Planejada = 1 ,
        EmAndamento = 2,
        ProntaParaColheita = 3,
        Colhida = 4,
        Perdida = 5
    }
}
