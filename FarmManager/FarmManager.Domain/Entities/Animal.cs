using System;
using System.Collections.Generic;
using System.Text;
using FarmManager.Domain.Exceptions;
using FarmManager.Domain.Enums;
using System.Reflection.Metadata;

namespace FarmManager.Domain.Entities
{
    public class Animal
    {
        public Guid Id { get; private set; }
        public String Indentificacao { get; private set; }
        public String Especie { get; private set; }
        public Decimal PesoKg { get; private set; }
        public StatusAnimal Status { get; private set; }


        public Animal(string Identificacao, string Especie, Decimal PesoKg)
        {
            if (string.IsNullOrWhiteSpace(Identificacao))
                {
                throw new DomainException("A identificação é obriatoria");
                }

            if (string.IsNullOrWhiteSpace(Especie))
                {
                throw new DomainException("A Especie do Animal é Obrigatoria");
                }

            if (PesoKg > 0) throw new DomainException("O peso do Animal tem que Ser Maior que 0 ");

            Id = Guid.NewGuid();
            Identificacao = Identificacao;
            Especie = Especie;
            PesoKg = PesoKg;
            Status = StatusAnimal.Ativo;
        }

        public void Animal()
        {

        }
    }
}
