using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq; // Necessário para a IA procurar células vazias
using System.Threading.Tasks; // Necessário para criar pausas dramáticas
using Microsoft.Maui.Controls;

namespace BatalhaNaval;

public partial class MainPage : ContentPage
{
    // Agora temos duas listas, uma para cada jogador
    public ObservableCollection<Celula> TabuleiroIA { get; set; }
    public ObservableCollection<Celula> TabuleiroJogador { get; set; }

    // Variáveis de controlo do jogo
    private int naviosColocados = 0;
    private const int TotalNavios = 5;
    private bool jogoComecou = false;
    private bool turnoDoJogador = false;

    public MainPage()
    {
        InitializeComponent();
        TabuleiroIA = new ObservableCollection<Celula>();
        TabuleiroJogador = new ObservableCollection<Celula>();

        GerarTabuleiros();
        BindingContext = this;
    }

    // Helper para obter a Label de status definida no XAML sem depender de um campo gerado
    private Label GetStatusLabel() => (Label)FindByName("LblStatus");

    private void GerarTabuleiros()
    {
        TabuleiroIA.Clear();
        TabuleiroJogador.Clear();
        naviosColocados = 0;
        jogoComecou = false;
        turnoDoJogador = false;

        GetStatusLabel().Text = $"Fase 1: Esconde {TotalNavios} navios no teu tabuleiro (em baixo).";

        Random random = new Random();

        // 1. Criar os dois tabuleiros em branco
        for (int i = 0; i < 25; i++)
        {
            TabuleiroJogador.Add(new Celula { TemNavio = false, CorFundo = Color.FromArgb("#34495e"), Conteudo = "" });
            TabuleiroIA.Add(new Celula { TemNavio = false, CorFundo = Color.FromArgb("#34495e"), Conteudo = "" });
        }

        // 2. Colocar 5 navios aleatórios no tabuleiro da IA
        int naviosIA = 0;
        while (naviosIA < TotalNavios)
        {
            int indexAleatorio = random.Next(0, 25);
            if (!TabuleiroIA[indexAleatorio].TemNavio) // Se não tem navio lá...
            {
                TabuleiroIA[indexAleatorio].TemNavio = true;
                naviosIA++;
            }
        }
    }

    // Método ativado quando clicas no TEU tabuleiro (Grelha de baixo)
    private void AoClicarNoMeuTabuleiro(object sender, EventArgs e)
    {
        if (jogoComecou) return; // Se o jogo já começou, ignorar cliques no teu próprio tabuleiro

        var botao = (Button)sender;
        var celula = (Celula)botao.BindingContext;

        if (celula.TemNavio) return; // Não podes colocar dois navios no mesmo sítio

        // Marca a célula como tendo um navio teu
        celula.TemNavio = true;
        celula.Conteudo = "🚢";
        celula.CorFundo = Colors.ForestGreen; // Verde para os teus barcos saudáveis
        naviosColocados++;

        if (naviosColocados == TotalNavios)
        {
            jogoComecou = true;
            turnoDoJogador = true;
            GetStatusLabel().Text = "Fase 2: A Batalha Começou! Ataca o território inimigo (em cima).";
        }
        else
        {
            GetStatusLabel().Text = $"Fase 1: Faltam esconder {TotalNavios - naviosColocados} navios.";
        }
    }

    // Método ativado quando clicas no tabuleiro da IA (Grelha de cima)
    private async void AoAtacarIA(object sender, EventArgs e)
    {
        // Só permite atacar se for a tua vez e o jogo já tiver começado
        if (!jogoComecou || !turnoDoJogador) return;

        var botao = (Button)sender;
        var celula = (Celula)botao.BindingContext;

        if (celula.FoiRevelada) return; // Não podes atacar onde já atacaste

        celula.FoiRevelada = true;
        turnoDoJogador = false; // Passa o turno para a IA

        if (celula.TemNavio)
        {
            celula.Conteudo = "💥"; // Barco destruído!
            celula.CorFundo = Colors.Red;
            GetStatusLabel().Text = "Acertaste em cheio! A IA está a processar o contra-ataque...";
        }
        else
        {
            celula.Conteudo = "🌊";
            celula.CorFundo = Colors.DeepSkyBlue;
            GetStatusLabel().Text = "Foi à água... A IA está a preparar o seu tiro...";
        }

        // Uma pequena pausa de 1 segundo para dar a sensação que a IA está a "pensar"
        await Task.Delay(1500);
        JogadaDaIA();
    }

    // Lógica para a IA jogar
    private void JogadaDaIA()
    {
        if (!jogoComecou) return;

        // A IA procura todas as tuas células que ainda não foram atacadas
        var celulasLivres = TabuleiroJogador.Where(c => !c.FoiRevelada).ToList();

        if (celulasLivres.Count == 0) return; // Se não houver sítio para atacar, acaba

        Random random = new Random();
        // A IA escolhe uma posição à sorte dentro das células disponíveis
        var celulaEscolhida = celulasLivres[random.Next(celulasLivres.Count)];

        celulaEscolhida.FoiRevelada = true;

        if (celulaEscolhida.TemNavio)
        {
            celulaEscolhida.Conteudo = "💥"; // Fogo, o teu navio foi atingido
            celulaEscolhida.CorFundo = Colors.Red;
            GetStatusLabel().Text = "A IA destruiu um dos teus navios! É a tua vez, vinga-te!";
        }
        else
        {
            celulaEscolhida.Conteudo = "🌊";
            celulaEscolhida.CorFundo = Colors.DeepSkyBlue;
            GetStatusLabel().Text = "A IA atirou na água! Tua vez de atacar.";
        }

        turnoDoJogador = true; // Devolve o turno para ti
    }

    private void AoReiniciarJogo(object sender, EventArgs e)
    {
        GerarTabuleiros();
    }
}

// === NÃO ESQUECER: Manter a tua classe Celula aqui ===
public class Celula : INotifyPropertyChanged
{
    private string _conteudo;
    private Color _corFundo;

    public bool TemNavio { get; set; }
    public bool FoiRevelada { get; set; }

    public string Conteudo
    {
        get => _conteudo;
        set { _conteudo = value; OnPropertyChanged(nameof(Conteudo)); }
    }

    public Color CorFundo
    {
        get => _corFundo;
        set { _corFundo = value; OnPropertyChanged(nameof(CorFundo)); }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}