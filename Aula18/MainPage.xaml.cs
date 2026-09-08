using System.Diagnostics;

namespace Aula18
{
    public partial class MainPage : ContentPage
    {
        private readonly Random _rand = new();
        private readonly Stopwatch _tempoQuestao = new();
        private IDispatcherTimer _timer;

        // Estado da partida
        private int _pontuacaoTotal = 0;
        private int _questaoAtual = 0;
        private const int MaxQuestoes = 10;
        private const int TempoLimiteSegundos = 30;
        private int _tempoRestante = TempoLimiteSegundos;

        private int _acertos = 0;
        private int _erros = 0;
        private int _respostaCorreta = 0;

        // Limites por dificuldade
        private int _limiteMaximo = 10;
        private int _multiplicadorDificuldade = 100;

        public MainPage()
        {
            InitializeComponent();
            ConfigurarTimer();
        }

        private void ConfigurarTimer()
        {
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) =>
            {
                _tempoRestante--;
                AtualizarVisualTimer();

                if (_tempoRestante <= 0)
                {
                    _timer.Stop();
                    _tempoQuestao.Stop();
                    ProcessarResposta(tempoEsgotado: true);
                }
            };
        }

        private void AtualizarVisualTimer()
        {
            lbTimer.Text = $"Tempo: {_tempoRestante}s";
            pgTempo.Progress = (double)_tempoRestante / TempoLimiteSegundos;

            // Transição visual de alerta
            if (_tempoRestante <= 5)
            {
                lbTimer.TextColor = Colors.Red;
                pgTempo.ProgressColor = Colors.Red;
            }
            else if (_tempoRestante <= 10)
            {
                lbTimer.TextColor = Colors.Orange;
                pgTempo.ProgressColor = Colors.Orange;
            }
            else
            {
                lbTimer.TextColor = Color.FromArgb("#4287f5");
                pgTempo.ProgressColor = Color.FromArgb("#4287f5");
            }
        }

        private void OnIniciarPartidaClicked(object sender, EventArgs e)
        {
            // Define a escala com base no Picker
            switch (pkDificuldade.SelectedIndex)
            {
                case 1: // Médio
                    _limiteMaximo = 50;
                    _multiplicadorDificuldade = 250;
                    break;
                case 2: // Difícil
                    _limiteMaximo = 100;
                    _multiplicadorDificuldade = 500;
                    break;
                default: // Fácil (1-10)
                    _limiteMaximo = 10;
                    _multiplicadorDificuldade = 100;
                    break;
            }

            _pontuacaoTotal = 0;
            _questaoAtual = 0;
            _acertos = 0;
            _erros = 0;

            painelConfig.IsVisible = false;
            painelFimJogo.IsVisible = false;
            painelJogo.IsVisible = true;

            ProximaQuestao();
        }

        private void ProximaQuestao()
        {
            _questaoAtual++;

            if (_questaoAtual > MaxQuestoes)
            {
                FinalizarPartida();
                return;
            }

            // Atualiza barra de progresso (1 a 10)
            lbProgresso.Text = $"Questão {_questaoAtual} de {MaxQuestoes}";
            pgProgresso.Progress = (double)_questaoAtual / MaxQuestoes;

            GerarCalculoGarantido();

            txR.Text = string.Empty;
            imResposta.Source = "question.png";

            _tempoRestante = TempoLimiteSegundos;
            AtualizarVisualTimer();

            _tempoQuestao.Restart();
            _timer.Start();

            txR.Focus();
        }

        private void GerarCalculoGarantido()
        {
            int operacao = _rand.Next(1, 5); // 1: +, 2: -, 3: *, 4: /
            int n1 = 0, n2 = 0;

            switch (operacao)
            {
                case 1: // Adição
                    n1 = _rand.Next(1, _limiteMaximo + 1);
                    n2 = _rand.Next(1, _limiteMaximo + 1);
                    _respostaCorreta = n1 + n2;
                    lbOperador.Text = "+";
                    break;

                case 2: // Subtração (evita resultado negativo)
                    n1 = _rand.Next(1, _limiteMaximo + 1);
                    n2 = _rand.Next(1, _limiteMaximo + 1);
                    if (n1 < n2) (n1, n2) = (n2, n1);
                    _respostaCorreta = n1 - n2;
                    lbOperador.Text = "-";
                    break;

                case 3: // Multiplicação
                    // Escala moderada para contas manuais
                    int tetoMult = _limiteMaximo > 10 ? 12 : 10;
                    n1 = _rand.Next(1, _limiteMaximo + 1);
                    n2 = _rand.Next(1, tetoMult + 1);
                    _respostaCorreta = n1 * n2;
                    lbOperador.Text = "×";
                    break;

                case 4: // Divisão: lógica reversa garante que SEMPRE seja exata
                    n2 = _rand.Next(1, _limiteMaximo > 10 ? 12 : 10); // Divisor
                    _respostaCorreta = _rand.Next(1, _limiteMaximo + 1); // Quociente inteiro
                    n1 = n2 * _respostaCorreta; // Dividendo
                    lbOperador.Text = "÷";
                    break;
            }

            lbNum1.Text = n1.ToString();
            lbNum2.Text = n2.ToString();
        }

        private async void btOk_Clicked(object sender, EventArgs e)
        {
            if (!int.TryParse(txR.Text, out _))
            {
                await DisplayAlert("Formato Inválido", "Digite apenas números inteiros.", "OK");
                return;
            }

            _timer.Stop();
            _tempoQuestao.Stop();
            ProcessarResposta(tempoEsgotado: false);
        }

        private async void ProcessarResposta(bool tempoEsgotado)
        {
            int respostaDigitada = int.TryParse(txR.Text, out var val) ? val : int.MinValue;
            bool acertou = !tempoEsgotado && (respostaDigitada == _respostaCorreta);

            if (acertou)
            {
                _acertos++;
                imResposta.Source = "win.png";

                // Bônus: quanto mais rápido, mais pontos adicionais
                double segundosGastos = _tempoQuestao.Elapsed.TotalSeconds;
                int bonusVelocidade = Math.Max(0, (int)((TempoLimiteSegundos - segundosGastos) * 10));
                int pontosGanhos = _multiplicadorDificuldade + bonusVelocidade;

                _pontuacaoTotal += pontosGanhos;
            }
            else
            {
                _erros++;
                imResposta.Source = "loose.png";
            }

            lbPontuacao.Text = $"Pontos: {_pontuacaoTotal}";
            lbPlacar.Text = $"Acertos: {_acertos} | Erros: {_erros}";

            // Breve pausa para visualizar o feedback
            btOk.IsEnabled = false;
            await Task.Delay(900);
            btOk.IsEnabled = true;

            ProximaQuestao();
        }

        private void FinalizarPartida()
        {
            _timer.Stop();
            _tempoQuestao.Stop();

            painelJogo.IsVisible = false;
            painelFimJogo.IsVisible = true;

            // Classificação baseada no percentual de acertos
            double taxaAcerto = ((double)_acertos / MaxQuestoes) * 100;
            string classificacao = taxaAcerto switch
            {
                100 => "Mestre dos Cálculos (Perfeito!)",
                >= 80 => "Excelente Agilidade Mental",
                >= 60 => "Bom Desempenho",
                >= 40 => "Precisa Praticar Mais",
                _ => "Iniciante em Treinamento"
            };

            lbResultadoFinal.Text =
                $"Pontuação Final: {_pontuacaoTotal}\n" +
                $"Precisão: {taxaAcerto:F0}% ({_acertos}/{MaxQuestoes})\n" +
                $"Classificação: {classificacao}";
        }
    }
}