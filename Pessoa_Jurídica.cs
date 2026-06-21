namespace atividade1
{
    class Pessoa_Juridica : Cliente
    {
        public string cnpj { get; set; } = "";
        public string ie { get; set; } = "";

        public override void Pagar_Imposto(float v)
        {
            this.valor = v;
            this.Valor_Imposto = this.valor * 20 / 100;
            this.total = this.valor + this.Valor_Imposto;
        }
    }
}