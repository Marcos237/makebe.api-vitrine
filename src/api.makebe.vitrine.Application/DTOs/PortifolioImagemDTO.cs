using System;
using System.Collections.Generic;
using System.Text;

namespace api.makebe.vitrine.Application.DTOs
{
    public sealed class PortifolioImagemDTO
    {
        public string? Id { get; set; }
        public int LojaPortifolioImagemId { get; set; }
        public int LojaPortifolioId { get; set; }
        public string? UrlImagem { get; set; }
        public string? NomeImagem { get; set; }
        public string? TituloImagem { get; set; }
    }
}
