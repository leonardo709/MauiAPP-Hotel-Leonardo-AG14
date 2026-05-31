using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
using MauiAppHotel.Models;

namespace MauiAppHotel.ViewModels;

public sealed class HospedagemViewModel : INotifyPropertyChanged
{
    public HospedagemViewModel()
    {
        var hoje = DateTime.Today;
        checkIn = hoje;
        checkOut = hoje.AddDays(1);

        Suites = new ObservableCollection<Suite>
        {
            new("Suíte Standart", 80m, 35m),
            new("Suíte Premium", 150m, 80m),
            new("Suíte Presidencial", 220m, 115m),
        };

        suiteSelecionada = Suites.FirstOrDefault();
        Recalcular();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Suite> Suites { get; }

    private Suite? suiteSelecionada;
    public Suite? SuiteSelecionada
    {
        get => suiteSelecionada;
        set
        {
            if (!SetProperty(ref suiteSelecionada, value))
                return;
            OnPropertyChanged(nameof(SuiteNome));
            Recalcular();
        }
    }

    public string SuiteNome => SuiteSelecionada?.Nome ?? "—";

    private int adultos;
    public int Adultos
    {
        get => adultos;
        set
        {
            if (!SetProperty(ref adultos, Math.Max(0, value)))
                return;
            Recalcular();
        }
    }

    private int criancas;
    public int Criancas
    {
        get => criancas;
        set
        {
            if (!SetProperty(ref criancas, Math.Max(0, value)))
                return;
            Recalcular();
        }
    }

    private DateTime checkIn;
    public DateTime CheckIn
    {
        get => checkIn;
        set
        {
            var novoValor = value.Date;
            if (!SetProperty(ref checkIn, novoValor))
                return;

            if (CheckOut <= CheckIn)
                CheckOut = CheckIn.AddDays(1);

            OnPropertyChanged(nameof(Periodo));
            Recalcular();
        }
    }

    private DateTime checkOut;
    public DateTime CheckOut
    {
        get => checkOut;
        set
        {
            var novoValor = value.Date;
            if (novoValor <= CheckIn)
                novoValor = CheckIn.AddDays(1);

            if (!SetProperty(ref checkOut, novoValor))
                return;

            OnPropertyChanged(nameof(Periodo));
            Recalcular();
        }
    }

    public string Periodo => $"{CheckIn:dd/MM/yyyy} - {CheckOut:dd/MM/yyyy}";

    private decimal valorTotal;
    public decimal ValorTotal
    {
        get => valorTotal;
        private set => SetProperty(ref valorTotal, value);
    }

    public string ValorTotalFormatado => ValorTotal.ToString("C");

    private int Dias => Math.Max(1, (CheckOut - CheckIn).Days);

    private void Recalcular()
    {
        var suite = SuiteSelecionada;
        if (suite is null)
        {
            ValorTotal = 0m;
        }
        else
        {
            var diaria = (Adultos * suite.ValorDiariaAdulto) + (Criancas * suite.ValorDiariaCrianca);
            ValorTotal = diaria * Dias;
        }

        OnPropertyChanged(nameof(ValorTotalFormatado));
    }

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
