
namespace atividade1
{
    class Cliente
    {
        public string nome { get; set; } = "";
        public string endereço { get; set; } = "";

        public float valor { get; protected set; }
        public float Valor_Imposto { get; protected set; }
        public float total { get; protected set; }

        public virtual void Pagar_Imposto(float v)
        {
            this.valor = v;
            this.Valor_Imposto = this.valor * 10 / 100;
            this.total = this.valor + this.Valor_Imposto;
        }
    }
}