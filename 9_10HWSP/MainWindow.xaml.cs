using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _9_10HWSP;
public partial class MainWindow : Window
{
    private CancellationTokenSource sumCancellationTokenSource;
    private CancellationTokenSource differenceCancellationTokenSource;

    private bool isSumCalculating = false;
    private bool isDifferenceCalculating = false;

    public MainWindow()
    {
        InitializeComponent();
        StatusTextBlock.Text = "Приложение готово к вычислениям";
    }
    private long CalculateSum(long n, CancellationToken cancellationToken)
    {
        long sum = 0;
        for (long i = 1; i <= n; i++)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            sum += i;
            if (i % 100000 == 0)
            {
                Thread.Sleep(10);
            }
        }
        return sum;
    }

    private long CalculateDifference(long n, CancellationToken cancellationToken)
    {
        long difference = 0;
        for (long i = 1; i <= n; i++)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            difference -= i;
            if (i % 100000 == 0)
            {
                Thread.Sleep(10);
            }
        }
        return difference;
    }

    private async void CalculateSumButton_Click(object sender, RoutedEventArgs e)
    {
        if (isSumCalculating)
        {
            MessageBox.Show("Вычисление суммы уже выполняется", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (!long.TryParse(SumInputTextBox.Text, out long n))
        {
            MessageBox.Show("Введите корректное число для вычисления суммы", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (n <= 0)
        {
            MessageBox.Show("Число должно быть положительным", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        SumStatusTextBlock.Text = "Вычисление...";
        SumResultTextBlock.Text = "";

        CalculateSumButton.IsEnabled = false;
        CancelSumButton.IsEnabled = true;
        isSumCalculating = true;

        StatusTextBlock.Text = "Вычисление суммы начато...";

        sumCancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = sumCancellationTokenSource.Token;

        try
        {
            long result = await Task.Run(() => CalculateSum(n, cancellationToken), cancellationToken);

            SumResultTextBlock.Text = result.ToString("N0");
            SumStatusTextBlock.Text = $"Готово (N = {n})";
            StatusTextBlock.Text = $"Сумма вычислена: {result:N0}";
        }
        catch (OperationCanceledException)
        {
            SumResultTextBlock.Text = "Отменено";
            SumStatusTextBlock.Text = "Вычисление отменено";
            StatusTextBlock.Text = "Вычисление суммы отменено";
        }
        catch (Exception ex)
        {
            SumResultTextBlock.Text = "Ошибка!";
            SumStatusTextBlock.Text = ex.Message;
            StatusTextBlock.Text = "Ошибка при вычислении суммы";
        }
        finally
        {
            ResetSumUI();
        }
    }

    private void CancelSumButton_Click(object sender, RoutedEventArgs e)
    {
        if (isSumCalculating && sumCancellationTokenSource != null)
        {
            sumCancellationTokenSource.Cancel();
            StatusTextBlock.Text = "Отмена вычисления суммы...";
        }
    }

    private void ResetSumUI()
    {
        CalculateSumButton.IsEnabled = true;
        CancelSumButton.IsEnabled = false;
        isSumCalculating = false;
        sumCancellationTokenSource?.Dispose();
        sumCancellationTokenSource = null;
    }

    private async void CalculateDifferenceButton_Click(object sender, RoutedEventArgs e)
    {
        if (isDifferenceCalculating)
        {
            MessageBox.Show("Вычисление разности уже выполняется!", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (!long.TryParse(DifferenceInputTextBox.Text, out long n))
        {
            MessageBox.Show("Введите корректное число для вычисления разности!", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (n <= 0)
        {
            MessageBox.Show("Число должно быть положительным!", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        DifferenceStatusTextBlock.Text = "Вычисление...";
        DifferenceResultTextBlock.Text = "";

        CalculateDifferenceButton.IsEnabled = false;
        CancelDifferenceButton.IsEnabled = true;
        isDifferenceCalculating = true;

        StatusTextBlock.Text = "Вычисление разности начато...";

        differenceCancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = differenceCancellationTokenSource.Token;

        try
        {
            long result = await Task.Run(() => CalculateDifference(n, cancellationToken), cancellationToken);

            DifferenceResultTextBlock.Text = result.ToString("N0");
            DifferenceStatusTextBlock.Text = $"Готово (N = {n})";
            StatusTextBlock.Text = $"Разность вычислена: {result:N0}";
        }
        catch (OperationCanceledException)
        {
            DifferenceResultTextBlock.Text = "Отменено";
            DifferenceStatusTextBlock.Text = "Вычисление отменено";
            StatusTextBlock.Text = "Вычисление разности отменено";
        }
        catch (Exception ex)
        {
            DifferenceResultTextBlock.Text = "Ошибка";
            DifferenceStatusTextBlock.Text = ex.Message;
            StatusTextBlock.Text = "Ошибка при вычисления разности";
        }
        finally
        {
            ResetDifferenceUI();
        }
    }

    private void CancelDifferenceButton_Click(object sender, RoutedEventArgs e)
    {
        if (isDifferenceCalculating && differenceCancellationTokenSource != null)
        {
            differenceCancellationTokenSource.Cancel();
            StatusTextBlock.Text = "Отмена вычисления разности...";
        }
    }

    private void ResetDifferenceUI()
    {
        CalculateDifferenceButton.IsEnabled = true;
        CancelDifferenceButton.IsEnabled = false;
        isDifferenceCalculating = false;
        differenceCancellationTokenSource?.Dispose();
        differenceCancellationTokenSource = null;
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (isSumCalculating && sumCancellationTokenSource != null)
        {
            sumCancellationTokenSource.Cancel();
        }

        if (isDifferenceCalculating && differenceCancellationTokenSource != null)
        {
            differenceCancellationTokenSource.Cancel();
        }

        base.OnClosing(e);
    }

}
