using System;
using System.Collections.Generic;
using System.Text;

namespace FarmManager.Domain.Enums
{
    public enum StatusMaquina
    {
        Disponivel = 1,
        EmUso = 2,
        EmManutencao = 3,
        RevisaoPendente = 4,
        NaoOperante = 5
    }
}
