using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Tic_Tac_Toe_Game
{
    public partial class Form1 : Form
    {
        private readonly Image imageX;
        private readonly Image imageO;
        private readonly Image imageQuestion;

        public Form1()
        {
            InitializeComponent();
            imageX = LoadBoardImage("X.png");
            imageO = LoadBoardImage("O.png");
            imageQuestion = LoadBoardImage("question-mark-96.png");
        }

        private static Image LoadBoardImage(string fileName)
        {
            string imagePath = Path.Combine(AppContext.BaseDirectory, "Resources", fileName);
            return Image.FromFile(imagePath);
        }
        stGameStatus GameStatus;
        enPlayer PlayerTurn = enPlayer.Player1;//نبدأ بدور اللاعب الاول وهو اليوزر
        enum enPlayer
        {
            Player1,
            Player2
        }

        enum enWinner
        {
            Player1,
            Player2,
            Draw,
            GameInProgress
        }

        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;

        }




        public bool CheckValues(Button btn1, Button btn2, Button btn3)
        {
            //يتاكد من ان الاكس او الاوه على هط واحد لتحددي انه فوز ام لا 

            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())


            {//1,4,7 : column 1

                btn1.BackColor = Color.GreenYellow;
                btn2.BackColor = Color.GreenYellow;
                btn3.BackColor = Color.GreenYellow;
                // X is the winner 
                if (btn1.Tag.ToString() == "X")
                {
                    GameStatus.Winner = enWinner.Player1;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }

                // O is the winner
                else
                {
                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }

            }

            GameStatus.GameOver = false;
            return false;


        }

        
        public void CheckWinner()
        {


            //checked rows
            //check Row1
            if (CheckValues(button1, button2, button3))
                return;

            //check Row2
            if (CheckValues(button4, button5, button6))
                return;

            //check Row3
            if (CheckValues(button7, button8, button9))
                return;

            //checked cols
            //check col1
            if (CheckValues(button1, button4, button7))
                return;

            //check col2
            if (CheckValues(button2, button5, button8))
                return;

            //check col3
            if (CheckValues(button3, button6, button9))
                return;

            //check Diagonal

            //check Diagonal1
            if (CheckValues(button1, button5, button9))
                return;

            //check Diagonal2
            if (CheckValues(button3, button5, button7))
                return;


        }

        void EndGame()
        {

            lblTurn.Text = "Game Over";
            switch (GameStatus.Winner)
            {

                case enWinner.Player1:

                    lblWinner.Text = "Player1";
                    break;

                case enWinner.Player2:

                    lblWinner.Text = "Player2";
                    break;

                default:

                    lblWinner.Text = "Draw";
                    break;

            }

            MessageBox.Show("GameOver", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        public void ChangeImage(Button btn)
        {
            if (btn.Tag.ToString() == "?")//الزر لم يتم اختياره بعد 
            {
                switch (PlayerTurn)
                {
                    case enPlayer.Player1:
                        btn.Text = "X";                  
                        btn.Tag = "X";
                        //player 1 chose a button and changed it to " X "  
                        GameStatus.PlayCount++;
                        CheckWinner();
                        PlayerTurn = enPlayer.Player2;//تحويل الدور الى اللاعب الثاني 
                        lblTurn.Text = "Player 2";
                        break;

                    case enPlayer.Player2:
                        btn.Text = "O";
                        PlayerTurn = enPlayer.Player1;
                        lblTurn.Text = "Player 1";
                        GameStatus.PlayCount++;
                        btn.Tag = "O";
                        CheckWinner();
                        break;
                        //نفس تعليقات البلوك الاول  case (enPlayer.player1)
                }
            }

            else

            {
                MessageBox.Show("Wrong Choice", "Worng"
                    , MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            if (GameStatus.PlayCount == 9)
            {
                GameStatus.GameOver = true;
                GameStatus.Winner = enWinner.Draw;
                EndGame();
            }

        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {

            Color White = Color.FromArgb(255, 255, 255, 255);
            Pen whitePen = new Pen(White);
            whitePen.Width = 10;

            whitePen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            whitePen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            // مواقع الخطوط = منتصف الفراغ بين الأزرار
            int x1 = (button1.Right + button2.Left) / 2;   // عمودي 1
            int x2 = (button2.Right + button3.Left) / 2;   // عمودي 2
            int y1 = (button1.Bottom + button4.Top) / 2;   // أفقي 1
            int y2 = (button4.Bottom + button7.Top) / 2;   // أفقي 2

            // حدود الشبكة (مع بروز بسيط 20 بكسل)
            int left = button1.Left - 20;
            int right = button3.Right + 20;
            int top = button1.Top - 20;
            int bottom = button7.Bottom + 20;

            // خطوط أفقية
            e.Graphics.DrawLine(whitePen, left, y1, right, y1);
            e.Graphics.DrawLine(whitePen, left, y2, right, y2);

            // خطوط عمودية
            e.Graphics.DrawLine(whitePen, x1, top, x1, bottom);
            e.Graphics.DrawLine(whitePen, x2, top, x2, bottom);
        }
        
        

        private void button_Click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);

            //  sender is the button that i have passing it 
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (Button button in new[] { button1, button2, button3, button4, button5, button6, button7, button8, button9 })
            {
                button.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
                button.ForeColor = Color.White;
            }

            RestartGame();
        }
        private void RestButton(Button btn)
        {
            btn.Image = imageQuestion;
            btn.Text = string.Empty;
            btn.Tag = "?";
            btn.BackColor = Color.Transparent;

        }
        private void RestartGame()
        {

            RestButton(button1);
            RestButton(button2);
            RestButton(button3);
            RestButton(button4);
            RestButton(button5);
            RestButton(button6);
            RestButton(button7);
            RestButton(button8);
            RestButton(button9);

            PlayerTurn = enPlayer.Player1;
            lblTurn.Text = "Player 1";
            GameStatus.PlayCount = 0;
            GameStatus.GameOver = false;
            GameStatus.Winner = enWinner.GameInProgress;
            lblWinner.Text = "In Progress";



        }
        private void btnRestart_Click(object sender, EventArgs e)
        {
            RestartGame();
        }
    }
}
