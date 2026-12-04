namespace Chapter.WebApi.Models
{
    public class AtualizarLivroParcialRequest
    {
        public string? Titulo { get; set; }
        public int? QuantidadePaginas { get; set; }
        public bool? Disponivel { get; set; }
    }
}