using System;
using System.Collections.Generic;
using System.Text;

namespace FinancasApp.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime DataUltimaAlteracao { get; set; }
        public DateTime DataExclusao { get; set; }
        public bool Ativo { get; set; }
        public Guid UsuarioCriacao { get; set; }
    }
}
