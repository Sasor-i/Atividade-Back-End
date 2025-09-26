namespace Atividade
{
    class Clientes
    {
        public string Nome { get; set; }
        public string Endereco { get; set; }
        public float Valor { get; set; }
        public float ValorImposto { get; set; }
        public float Total { get; set; }

        public virtual void PagarImposto(float Valor)
        {
            this.Valor = Valor;
           this.ValorImposto = this.Valor * 10/100;
            this.Total = this.Valor + this.ValorImposto;
        }
    }
}