namespace Aula18
{
    public partial class MainPage : ContentPage
    {
        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;

        float fR = 0.0f;

        int iAcertouCont= 0;

        int iErrouCont = 0;

        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();
        }

        private async void btOk_Clicked(object sender, EventArgs e)
        {
            float fResult = 0.0f;

            try
            {
                fResult = Convert.ToSingle(txR.Text);

            } catch(Exception rx)
            {
                await DisplayAlertAsync("ERRO", "Digite um valor válido!", "OK");
            }

            if (fResult == fR) {
                iAcertouCont++;
                lbAcertou.Text = "Acertos: " + Convert.ToString(iAcertouCont);
                imResposta.Source = "win.png";
            } else {
                iErrouCont++;
                lbErrou.Text = $"Errou: {iErrouCont}";
                imResposta.Source = "loose.png";
            }

            GerarJogo();
        }

        private void GerarJogo()
        {
            iLB1 = rand.Next(1, 10);
            iLB2 = rand.Next(1, 5);
            iLB3 = rand.Next(1, 10);

            lb1.Text= Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            switch (iLB2)
            {
                case 1:
                    fR = (iLB1 + iLB3);
                    lb2.Text = "+";
                    break;
                case 2:
                    fR = (iLB1 - iLB3);
                    lb2.Text= "-";
                    break;
                case 3:
                    fR= (iLB1 * iLB3);
                    lb2.Text = "x";
                    break;
                case 4:
                    fR = (iLB1 / iLB3);
                    lb2.Text = "÷";
                    break;
            }

            txR.Text = "";
        }
    }
}
