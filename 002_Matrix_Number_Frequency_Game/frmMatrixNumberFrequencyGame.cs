using System;
using System.Drawing;
using System.Windows.Forms;

namespace RepetitionNumberInMatrix
{
    public partial class frmMatrixNumberFrequencyGame : Form
    {
        Random random = new Random();
        byte[,] matrix = new byte[6, 6];
        byte randomNumber = 0, counter = 0;

        public frmMatrixNumberFrequencyGame()
        {
            InitializeComponent(); 
        }

        void FillMatrixWithRandomNumbers()
        {
            randomNumber = Convert.ToByte(random.Next(1, 9));
            lab_RandomNumber.Text = Convert.ToString(randomNumber);

            for (byte i = 0; i < 6; i++)
            {
                for (byte j = 0; j < 6; j++)
                {
                    matrix[i, j] = Convert.ToByte(random.Next(1, 9));

                    if (matrix[i, j] == randomNumber)
                    {
                        counter++;
                    }
                }
            }
        }

        void FillButtonsWithRandomNumbers()
        {
            button1.Text = Convert.ToString(matrix[0, 0]);
            button2.Text = Convert.ToString(matrix[0, 1]);
            button3.Text = Convert.ToString(matrix[0, 2]);
            button4.Text = Convert.ToString(matrix[0, 3]);
            button5.Text = Convert.ToString(matrix[0, 4]);
            button6.Text = Convert.ToString(matrix[0, 5]);
            // >

            button7.Text = Convert.ToString(matrix[1, 0]);
            button8.Text = Convert.ToString(matrix[1, 1]);
            button9.Text = Convert.ToString(matrix[1, 2]);
            button10.Text = Convert.ToString(matrix[1, 3]);
            button11.Text = Convert.ToString(matrix[1, 4]);
            button12.Text = Convert.ToString(matrix[1, 5]);
            // >

            button13.Text = Convert.ToString(matrix[2, 0]);
            button14.Text = Convert.ToString(matrix[2, 1]);
            button15.Text = Convert.ToString(matrix[2, 2]);
            button16.Text = Convert.ToString(matrix[2, 3]);
            button17.Text = Convert.ToString(matrix[2, 4]);
            button18.Text = Convert.ToString(matrix[2, 5]);
            // >

            button19.Text = Convert.ToString(matrix[3, 0]);
            button20.Text = Convert.ToString(matrix[3, 1]);
            button21.Text = Convert.ToString(matrix[3, 2]);
            button22.Text = Convert.ToString(matrix[3, 3]);
            button23.Text = Convert.ToString(matrix[3, 4]);
            button24.Text = Convert.ToString(matrix[3, 5]);
            // >

            button25.Text = Convert.ToString(matrix[4, 0]);
            button26.Text = Convert.ToString(matrix[4, 1]);
            button27.Text = Convert.ToString(matrix[4, 2]);
            button28.Text = Convert.ToString(matrix[4, 3]);
            button29.Text = Convert.ToString(matrix[4, 4]);
            button30.Text = Convert.ToString(matrix[4, 5]);
            // >

            button31.Text = Convert.ToString(matrix[5, 0]);
            button32.Text = Convert.ToString(matrix[5, 1]);
            button33.Text = Convert.ToString(matrix[5, 2]);
            button34.Text = Convert.ToString(matrix[5, 3]);
            button35.Text = Convert.ToString(matrix[5, 4]);
            button36.Text = Convert.ToString(matrix[5, 5]);
        }

        private void _ResetButtonsBackColor()
        {
            button1.BackColor = Color.Black;
            button2.BackColor = Color.Black;
            button3.BackColor = Color.Black;
            button4.BackColor = Color.Black;
            button5.BackColor = Color.Black;
            button6.BackColor = Color.Black;

            button7.BackColor = Color.Black;
            button8.BackColor = Color.Black;
            button9.BackColor = Color.Black;
            button10.BackColor = Color.Black;
            button11.BackColor = Color.Black;
            button12.BackColor = Color.Black;

            button13.BackColor = Color.Black;
            button14.BackColor = Color.Black;
            button15.BackColor = Color.Black;
            button16.BackColor = Color.Black;
            button17.BackColor = Color.Black;
            button18.BackColor = Color.Black;

            button19.BackColor = Color.Black;
            button20.BackColor = Color.Black;
            button21.BackColor = Color.Black;
            button22.BackColor = Color.Black;
            button23.BackColor = Color.Black;
            button24.BackColor = Color.Black;

            button25.BackColor = Color.Black;
            button26.BackColor = Color.Black;
            button27.BackColor = Color.Black;
            button28.BackColor = Color.Black;
            button29.BackColor = Color.Black;
            button30.BackColor = Color.Black;

            button31.BackColor = Color.Black;
            button32.BackColor = Color.Black;
            button33.BackColor = Color.Black;
            button34.BackColor = Color.Black;
            button35.BackColor = Color.Black;
            button36.BackColor = Color.Black;
        }

        private void btn_SetMatrix_Click(object sender, EventArgs e)
        {
            counter = 0;

            lab_Message.Visible = true;
            lab_RandomNumber.Visible = true;

            lab_RightAnswer.Visible = false;
            lab_NumberOfCorrectAnswer.Visible = false;
            lab_ResultAnswerToText.Visible = false;
            
            FillMatrixWithRandomNumbers();
            FillButtonsWithRandomNumbers();

            btn_CheckAnswer.Visible = true;
            lab_EnterAnswer.Visible = true;
            txt_CheckAnswer.Visible = true;
            txt_CheckAnswer.Text  = "";
            txt_CheckAnswer.Select();

            _ResetButtonsBackColor();
        }

        // >>

        private void _ChangeBackColorForCorreactAnswer()
        {
            string randNum = Convert.ToString(randomNumber);

            if (button1.Text == randNum) button1.BackColor = Color.OrangeRed;
            if (button2.Text == randNum) button2.BackColor = Color.OrangeRed;
            if (button3.Text == randNum) button3.BackColor = Color.OrangeRed;
            if (button4.Text == randNum) button4.BackColor = Color.OrangeRed;
            if (button5.Text == randNum) button5.BackColor = Color.OrangeRed;
            if (button6.Text == randNum) button6.BackColor = Color.OrangeRed;

            if (button7.Text == randNum) button7.BackColor = Color.OrangeRed;
            if (button8.Text == randNum) button8.BackColor = Color.OrangeRed;
            if (button9.Text == randNum) button9.BackColor = Color.OrangeRed;
            if (button10.Text == randNum) button10.BackColor = Color.OrangeRed;
            if (button11.Text == randNum) button11.BackColor = Color.OrangeRed;
            if (button12.Text == randNum) button12.BackColor = Color.OrangeRed;

            if (button13.Text == randNum) button13.BackColor = Color.OrangeRed;
            if (button14.Text == randNum) button14.BackColor = Color.OrangeRed;
            if (button15.Text == randNum) button15.BackColor = Color.OrangeRed;
            if (button16.Text == randNum) button16.BackColor = Color.OrangeRed;
            if (button17.Text == randNum) button17.BackColor = Color.OrangeRed;
            if (button18.Text == randNum) button18.BackColor = Color.OrangeRed;

            if (button19.Text == randNum) button19.BackColor = Color.OrangeRed;
            if (button20.Text == randNum) button20.BackColor = Color.OrangeRed;
            if (button21.Text == randNum) button21.BackColor = Color.OrangeRed;
            if (button22.Text == randNum) button22.BackColor = Color.OrangeRed;
            if (button23.Text == randNum) button23.BackColor = Color.OrangeRed;
            if (button24.Text == randNum) button24.BackColor = Color.OrangeRed;

            if (button25.Text == randNum) button25.BackColor = Color.OrangeRed;
            if (button26.Text == randNum) button26.BackColor = Color.OrangeRed;
            if (button27.Text == randNum) button27.BackColor = Color.OrangeRed;
            if (button28.Text == randNum) button28.BackColor = Color.OrangeRed;
            if (button29.Text == randNum) button29.BackColor = Color.OrangeRed;
            if (button30.Text == randNum) button30.BackColor = Color.OrangeRed;

            if (button31.Text == randNum) button31.BackColor = Color.OrangeRed;
            if (button32.Text == randNum) button32.BackColor = Color.OrangeRed;
            if (button33.Text == randNum) button33.BackColor = Color.OrangeRed;
            if (button34.Text == randNum) button34.BackColor = Color.OrangeRed;
            if (button35.Text == randNum) button35.BackColor = Color.OrangeRed;
            if (button36.Text == randNum) button36.BackColor = Color.OrangeRed;
        }

        private void btn_CheckAnswer_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txt_CheckAnswer.Text))
            {
                MessageBox.Show(">> Please Enter Answer To Check!", "Enter The Answer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_CheckAnswer.Select();
                return;
            }

            lab_RightAnswer.Visible = true;
            lab_NumberOfCorrectAnswer.Visible = true;
            lab_ResultAnswerToText.Visible = true;
            lab_NumberOfCorrectAnswer.Text = Convert.ToString(counter);

            if (txt_CheckAnswer.Text == Convert.ToString(counter))
            {
                lab_ResultAnswerToText.Text = "Correct :-)";
                lab_ResultAnswerToText.ForeColor = Color.Lime;
            }

            if (txt_CheckAnswer.Text != Convert.ToString(counter))
            {
                lab_ResultAnswerToText.Text = "Wrong :-(";
                lab_ResultAnswerToText.ForeColor = Color.Red;
            }

            _ChangeBackColorForCorreactAnswer();
        }
    }
}