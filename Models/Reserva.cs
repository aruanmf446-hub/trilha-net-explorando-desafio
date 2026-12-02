namespace DesafioProjetoHospedagem.Models
{
    public class Reserva
    {
        public List<Pessoa> Hospedes { get; private set; } = new();
        public Suite Suite { get; private set; } = null!;
        public int DiasReservados { get; set; }

        public Reserva() { }

        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            if (Suite is null)
                throw new InvalidOperationException("Cadastre uma suíte antes de adicionar hóspedes.");

            if (hospedes.Count > Suite.Capacidade)
                throw new InvalidOperationException("A quantidade de hóspedes excede a capacidade da suíte.");

            Hospedes = new List<Pessoa>(hospedes);
        }

        public void CadastrarSuite(Suite suite)
        {
            if (Hospedes.Count > suite.Capacidade)
                throw new InvalidOperationException("A suíte não comporta os hóspedes já cadastrados.");

            Suite = suite;
        }

        public int ObterQuantidadeHospedes() => Hospedes.Count;

        public decimal CalcularValorDiaria()
        {
            if (Suite is null)
                throw new InvalidOperationException("Cadastre uma suíte antes de calcular o valor.");

            decimal valor = DiasReservados * Suite.ValorDiaria;
            return DiasReservados >= 10 ? valor * 0.9m : valor;
        }
    }
}
