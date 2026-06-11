using System.Collections.Generic;

namespace PesquisarVitrineEvent
{
    public interface IPesquisarVitrineResponse
    {
        List<ItemVitrineResponse> Itens { get; }
    }

    public class ItemVitrineResponse
    {
        public string? RazaoSocial { get; set; }
        public string? DescricaoCategoria { get; set; }
        public string? UrlImagem { get; set; }
        public int IdLoja { get; set; }
    }

    public class PesquisarVitrinePublicadoEvent
    {
        public string Termo { get; set; } = string.Empty;
        public DateTime DataEvento { get; set; }
        public List<ItemVitrineResponse> Itens { get; set; } = new List<ItemVitrineResponse>();
    }
}
