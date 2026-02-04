using TimerPro1.Custom;

namespace TimerPro1;

public partial class MainPage : ContentPage
{
    TimerLogic otimer = new TimerLogic();
    private bool isRunning = false;
    
    public MainPage()
    {
        InitializeComponent();
        Title = "Timer Pro";
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        btnStart.IsEnabled = true;
        btnStop.IsEnabled = false;
    }

    private void BtnStart_OnClicked(object sender, EventArgs e)
    {
        btnStart.IsEnabled = false;
        btnStop.IsEnabled = true;
        isRunning = true;

        Application.Current.Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            if (isRunning)
            {
                otimer.SetTicCount();
                lblDisplay.Text = otimer.GetFormattedString();
            }
            return isRunning;
        });
    }

    private void BtnStop_OnClicked(object sender, EventArgs e)
    {
        btnStop.IsEnabled = false;
        btnStart.IsEnabled = true;
        isRunning = false;
    }

    private void BtnReset_OnClicked(object sender, EventArgs e)
    {
        otimer.Reset();
        lblDisplay.Text = otimer.GetFormattedString();
    }
}