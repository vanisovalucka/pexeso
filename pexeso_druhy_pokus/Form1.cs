
namespace pexeso_druhy_pokus
{
    public partial class PEXESO : Form
    {
        public PEXESO()
        {
            InitializeComponent();
            NastavStav(STAV.START);
        }
        enum STAV { START, HRA, JEDNA, DVE, VYHRA }
        STAV stav;
        List<Button> SeznamKarticek = new List<Button>();
        int PocetTahu;
        void NastavStav(STAV novyStav)
        {
            switch (novyStav)
            {
                case STAV.START:
                    LPravidla.Visible = true;
                    LPravidlaText.Visible = true;
                    LPocetTahu.Visible = false;
                    LVysledek.Visible = false;
                    BStart.Visible = true;
                    BExit.Visible = false;
                    BDalsiHra.Visible = false;
                    foreach (Button b in SeznamKarticek)
                        b.Visible = false;
                    break;
                case STAV.HRA:
                    if (stav == STAV.START || stav == STAV.VYHRA)
                    {
                        VytvorKarticky();
                        LPocetTahu.Text = "0";
                        PocetTahu = 0;
                    }

                    foreach (Button b in SeznamKarticek)
                        b.Visible = true;
                    LPravidla.Visible = false;
                    LPravidlaText.Visible = false;
                    LPocetTahu.Visible = true;
                    LVysledek.Visible = false;
                    BStart.Visible = false;
                    BExit.Visible = true;
                    BDalsiHra.Visible = false;
                    break;
                case STAV.JEDNA:
                case STAV.DVE:
                    break;
                case STAV.VYHRA:
                    LPravidla.Visible = false;
                    LPravidlaText.Visible = false;
                    LPocetTahu.Visible = true;
                    LVysledek.Visible = true;
                    BStart.Visible = false;
                    BExit.Visible = false;
                    BDalsiHra.Visible = true;
                    break;
                default:
                    break;
            }
            stav = novyStav;
        }



        void VytvorKarticky()
        {
            int N = 6;
            int HORNI_OKRAJ = 100;
            int sx = ClientRectangle.Width / N;
            int sy = (ClientRectangle.Height - HORNI_OKRAJ) / N;


            Random rnd = new Random();
            int[] pole = new int[N * N];


            for (int i = 0; i < (N * N) / 2; i++)
            {
                pole[2 * i] = i + 1;
                pole[2 * i + 1] = i + 1;
            }

            //míchání
            int index1;
            int index2;
            for (int i = 0; i < N * N; i++)
            {
                index1 = rnd.Next(N * N);
                int tmp = pole[index1];
                index2 = rnd.Next(N * N);
                pole[index1] = pole[index2];
                pole[index2] = tmp;
            }

            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    Button b = new Button();
                    b.Width = sx;
                    b.Height = sy;
                    b.Left = i * sx;
                    b.Top = j * sy + HORNI_OKRAJ;
                    b.Text = "PEXESO";

                    b.Parent = this;

                    b.Tag = pole[i * N + j];
                    b.Click += KLIK;
                    SeznamKarticek.Add(b);
                }
            }
        }

        Button b;
        Button PrvniKarticka;
        Button DruhaKarticka;
        bool dvojice = false;
        void KLIK(object sender, EventArgs e)
        {
            if (b == (Button)sender && stav == STAV.JEDNA) return;
            b = (Button)sender;

            if (stav == STAV.HRA)
            {
                PrvniKarticka = b;
                PrvniKarticka.Text = PrvniKarticka.Tag.ToString();
                NastavStav(STAV.JEDNA);
                return;

            }
            if (stav == STAV.JEDNA)
            {
                DruhaKarticka = b;
                b.Text = b.Tag.ToString();
                PocetTahu++;
                LPocetTahu.Text = PocetTahu.ToString();
                if (PrvniKarticka.Tag.ToString() == DruhaKarticka.Tag.ToString())
                {
                    SeznamKarticek.Remove(PrvniKarticka);
                    SeznamKarticek.Remove(DruhaKarticka);
                    dvojice = true;
                }
                NastavStav(STAV.DVE);
                return;
            }
            if (stav == STAV.DVE)
            {
                if (!dvojice)
                {
                    PrvniKarticka.Text = "PEXESO";
                    DruhaKarticka.Text = "PEXESO";
                }
                else
                {
                    PrvniKarticka.Visible = false;
                    DruhaKarticka.Visible = false;
                    dvojice = false;
                    if (SeznamKarticek.Count == 0)
                    {
                        NastavStav(STAV.VYHRA);
                        return;
                    }
                }
                NastavStav(STAV.HRA);
            }

        }

        void START_Click(object sender, EventArgs e)
        {
            NastavStav(STAV.HRA);

        }

        private void BExit_Click(object sender, EventArgs e)
        {
            NastavStav(STAV.START);
        }

        private void LPravidla_Click(object sender, EventArgs e)
        {

        }

        private void PEXESO_Load(object sender, EventArgs e)
        {

        }
    }
}
