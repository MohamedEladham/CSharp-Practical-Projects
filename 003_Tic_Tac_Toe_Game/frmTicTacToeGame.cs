using System;
using System.Drawing;
using System.Windows.Forms;
using _003_Tic_Tac_Toe_Game.Properties;

namespace TicTacToeGame
{
    public partial class frmTicTacToeGame : Form
    {
        int Counter = 0;
        int ScorePlayer1 = 0;
        int ScorePlayer2 = 0;
        Image X = Resources.X;
        Image O = Resources.O;

        public frmTicTacToeGame()
        {
            InitializeComponent();
        }

        private void FixFormSizeInMiddle()
        {
            this.Size = new Size(1110, 850);

            //int Width = (Screen.PrimaryScreen.Bounds.Width - this.Width) / 2;
            //int Height = (Screen.PrimaryScreen.Bounds.Height - this.Height) / 2;
            //this.Location = new Point(Width, Height);
        }

        private void frmTicTacToeGameExam1_Move(object sender, EventArgs e)
        {
            FixFormSizeInMiddle();
        }

        private void frmTicTacToeGameExam1_Resize(object sender, EventArgs e)
        {
            FixFormSizeInMiddle();
        }

        private void frmTicTacToeGameExam1_Paint(object sender, PaintEventArgs e)
        {
            Pen pen = new Pen(Color.White);
            pen.Width = 10;
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(pen, 700, 250, 700, 700);
            e.Graphics.DrawLine(pen, 850, 250, 850, 700);
            e.Graphics.DrawLine(pen, 550, 400, 1000, 400);
            e.Graphics.DrawLine(pen, 550, 550, 1000, 550);
        }

        // >>

        private void ChangeBackGroundColor(PictureBox picture1, PictureBox picture2, PictureBox picture3)
        {
            picture1.BackColor = Color.Lime;
            picture2.BackColor = Color.Lime;
            picture3.BackColor = Color.Lime;
        }

        private void EnableDisablePictures(bool Mode)
        {
            pic1.Enabled = Mode;
            pic2.Enabled = Mode;
            pic3.Enabled = Mode;
            pic4.Enabled = Mode;
            pic5.Enabled = Mode;
            pic6.Enabled = Mode;
            pic7.Enabled = Mode;
            pic8.Enabled = Mode;
            pic9.Enabled = Mode;
        }

        private bool IsWinner(string T)
        {
            if (pic1.Tag.ToString() == T && pic2.Tag.ToString() == T && pic3.Tag.ToString() == T)
            {
                ChangeBackGroundColor(pic1, pic2, pic3);
                return true;
            }

            if (pic4.Tag.ToString() == T && pic5.Tag.ToString() == T && pic6.Tag.ToString() == T)
            {
                ChangeBackGroundColor(pic4, pic5, pic6);
                return true;
            }

            if (pic7.Tag.ToString() == T && pic8.Tag.ToString() == T && pic9.Tag.ToString() == T)
            {
                ChangeBackGroundColor(pic7, pic8, pic9);
                return true;
            }

            if (pic1.Tag.ToString() == T && pic4.Tag.ToString() == T && pic7.Tag.ToString() == T)
            {
                ChangeBackGroundColor(pic1, pic4, pic7);
                return true;
            }

            if (pic2.Tag.ToString() == T && pic5.Tag.ToString() == T && pic8.Tag.ToString() == T)
            {
                ChangeBackGroundColor(pic2, pic5, pic8);
                return true;
            }

            if (pic3.Tag.ToString() == T && pic6.Tag.ToString() == T && pic9.Tag.ToString() == T)
            {
                ChangeBackGroundColor(pic3, pic6, pic9);
                return true;
            }

            if (pic1.Tag.ToString() == T && pic5.Tag.ToString() == T && pic9.Tag.ToString() == T)
            {
                ChangeBackGroundColor(pic1, pic5, pic9);
                return true;
            }

            if (pic3.Tag.ToString() == T && pic5.Tag.ToString() == T && pic7.Tag.ToString() == T)
            {
                ChangeBackGroundColor(pic3, pic5, pic7);
                return true;
            }

            return false;
        }

        private void StatrGame(PictureBox pic)
        {
            if (pic.Tag.ToString() == "?")
            {
                if (lab_WhoNextPlayer.Text == "Player1")
                {
                    pic.Image = X;
                    pic.Tag = "X";
                    lab_WhoNextPlayer.Text = "Player2";
                    Counter++;

                    if (IsWinner("X"))
                    {
                        ScorePlayer1++;
                        lab_ScorePlayer1ToText.Text = ScorePlayer1.ToString();
                        lab_WhoNextPlayer.Text = "Game Over";
                        lab_WhoNextPlayer.ForeColor = Color.OrangeRed;
                        lab_WhoWinner.Text = "Player 1";
                        lab_WhoWinner.ForeColor = Color.Lime;
                        EnableDisablePictures(false);
                        return;
                    }
                }
                else
                {
                    pic.Image = O;
                    pic.Tag = "O";
                    lab_WhoNextPlayer.Text = "Player1";
                    Counter++;

                    if (IsWinner("O"))
                    {
                        ScorePlayer2++;
                        lab_ScorePlayer2ToText.Text = ScorePlayer2.ToString();
                        lab_WhoNextPlayer.Text = "Game Over";
                        lab_WhoNextPlayer.ForeColor = Color.OrangeRed;
                        lab_WhoWinner.Text = "Player 2";
                        lab_WhoWinner.ForeColor = Color.Lime;
                        EnableDisablePictures(false);
                        return;
                    }
                }

                if (Counter == 9)
                {
                    MessageBox.Show("GameOver !", "Title", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
            }
        }

        private void pic_Click(object sender, EventArgs e)
        {
            StatrGame((PictureBox)sender);
        }

        private void RestartPicturesTag()
        {
            pic1.Tag = "?";
            pic2.Tag = "?";
            pic3.Tag = "?";
            pic4.Tag = "?";
            pic5.Tag = "?";
            pic6.Tag = "?";
            pic7.Tag = "?";
            pic8.Tag = "?";
            pic9.Tag = "?";
        }

        private void RestartPictursImage()
        {
            pic1.Image = Resources.QuestionMark;
            pic2.Image = Resources.QuestionMark;
            pic3.Image = Resources.QuestionMark;
            pic4.Image = Resources.QuestionMark;
            pic5.Image = Resources.QuestionMark;
            pic6.Image = Resources.QuestionMark;
            pic7.Image = Resources.QuestionMark;
            pic8.Image = Resources.QuestionMark;
            pic9.Image = Resources.QuestionMark;
        }

        private void RestartPicturesBackGroudColor()
        {
            pic1.BackColor = Color.Transparent;
            pic2.BackColor = Color.Transparent;
            pic3.BackColor = Color.Transparent;
            pic4.BackColor = Color.Transparent;
            pic5.BackColor = Color.Transparent;
            pic6.BackColor = Color.Transparent;
            pic7.BackColor = Color.Transparent;
            pic8.BackColor = Color.Transparent;
            pic9.BackColor = Color.Transparent;
        }

        private void btn_RestartGame_Click(object sender, EventArgs e)
        {
            Counter = 0;
            RestartPicturesTag();
            RestartPictursImage();
            RestartPicturesBackGroudColor();
            EnableDisablePictures(true);
            lab_WhoNextPlayer.Text = "Player1";
            lab_WhoNextPlayer.ForeColor = Color.WhiteSmoke;

            lab_WhoWinner.Text = "In Progress";
            lab_WhoWinner.ForeColor = Color.OrangeRed;
        }

        private void btn_CloseGame_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Are You Sure Do You Want Close The Gagme! ", "Close The Game", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (DialogResult == DialogResult.OK)
                this.Close();
        }
    }
}
