using System;
using System.Windows.Forms;

namespace _MyProject
{
    public partial class frm_PrepareOrder : Form
    {
        public frm_PrepareOrder()
        {
            InitializeComponent();
        }

        private void frm_PrepareOrder_Load(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        float GetPriceFromWhereToEatSelected()
        {
            if (rdo_EatIn.Checked)
                return Convert.ToSingle(rdo_EatIn.Tag);
            else
                return 0;
        }

        float GetPriceFromCrustTypeSelected()
        {
            if (rdo_ThinkCrust.Checked)
                return Convert.ToSingle(rdo_ThinkCrust.Tag);
            else
                return 0;
        }

        float GetPriceFromToppingsSelected()
        {
            float toppingsPrice = 0;

            if (chk_ExtraChess.Checked)
                toppingsPrice += Convert.ToSingle(chk_ExtraChess.Tag);

            if (chk_Mushroom.Checked)
                toppingsPrice += Convert.ToSingle(chk_Mushroom.Tag);

            if (chk_Tomatoem.Checked)
                toppingsPrice += Convert.ToSingle(chk_Tomatoem.Tag);

            if (chk_Onion.Checked)
                toppingsPrice += Convert.ToSingle(chk_Onion.Tag);

            if (chk_Olives.Checked)
                toppingsPrice += Convert.ToSingle(chk_Olives.Tag);

            if (chk_GreenPepper.Checked)
                toppingsPrice += Convert.ToSingle(chk_GreenPepper.Tag);

            return toppingsPrice;
        }

        float GetPriceFromSizeSelected()
        {
            if (rdo_Small.Checked)
                return Convert.ToSingle(rdo_Small.Tag);

            else if (rdo_Meduim.Checked)
                return Convert.ToSingle(rdo_Meduim.Tag);

            else
                return Convert.ToSingle(rdo_Large.Tag);
        }

        float CalculateTotalPrice()
        {
            return GetPriceFromSizeSelected() + GetPriceFromToppingsSelected() +
                GetPriceFromCrustTypeSelected() + GetPriceFromWhereToEatSelected();
        }

        void UpdatePrice()
        {
            leb_PriceToText.Text = "$" + Convert.ToSingle(CalculateTotalPrice());
        }

        // >
        void UpdateSize()
        {
            UpdatePrice();

            if (rdo_Small.Checked)
                leb_SizeToText.Text = "Small";

            else if (rdo_Meduim.Checked)
                leb_SizeToText.Text = "Medium";

            else
                leb_SizeToText.Text = "Large";
        }

        private void rdo_Small_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdo_Meduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdo_Large_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        // >

        void UpdateToppings()
        {
            UpdatePrice();

            string toppings = "";

            if (chk_ExtraChess.Checked) toppings += "Extra Cheese";

            if (chk_Mushroom.Checked) toppings += ", Mushroom";

            if (chk_Tomatoem.Checked) toppings += ", Tomato";

            if (chk_Onion.Checked) toppings += ", Onion";

            if (chk_Olives.Checked) toppings += ", Olives";

            if (chk_GreenPepper.Checked) toppings += ", Green Pepper";

            if (toppings == "")
                toppings = "No Toppings";

            if (toppings.StartsWith(","))
                toppings = toppings.Substring(1).Trim();

            leb_ToppingsToText.Text = toppings;
        }

        private void chk_ExtraChess_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chk_Mushroom_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chk_Tomatoem_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chk_Onion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chk_Olives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chk_GreenPepper_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }
        // >

        void UpdateCrustType()
        {
            UpdatePrice();

            if (rdo_ThinCrust.Checked)
                leb_CrustTypeToText.Text = "Thin Crust";
            else
                leb_CrustTypeToText.Text = "Thick Crust";
        }

        private void rdo_ThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void rdo_ThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        // >

        void UpdateWhereToEat()
        {
            UpdatePrice();

            if (rdo_EatIn.Checked)
                leb_WhereToEatToText.Text = "Eat In";
            else
                leb_WhereToEatToText.Text = "Take Out";
        }

        private void rdo_EatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rdo_TakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void btn_OrderPizza_Click(object sender, EventArgs e)
        {
            string Title1 = "Conferm";
            string Message1 = "Conferm Order";
            MessageBoxButtons Button1 = MessageBoxButtons.OKCancel;
            MessageBoxIcon Icon1 = MessageBoxIcon.Question;

            DialogResult Result = MessageBox.Show(Message1, Title1, Button1, Icon1);

            if (Result == DialogResult.OK)
            {
                string Title2 = "Success";
                string Message2 = "Order Placed Successfully. ";
                MessageBoxButtons Button2 = MessageBoxButtons.OK;
                MessageBoxIcon Icon2 = MessageBoxIcon.Information;
                MessageBox.Show(Message2, Title2, Button2, Icon2);


                grb_SizeBox.Enabled = false;
                grb_ToppingsBox.Enabled = false;
                grb_OrderSummary.Enabled = false;
                grb_CrustTypeBox.Enabled = false;
                grb_WhereToEat.Enabled = false;
                btn_OrderPizza.Enabled = false;

            }
            else
            {
                string Title2 = "Update. ";
                string Message2 = "Update Your Order. ";
                MessageBoxButtons Button2 = MessageBoxButtons.OK;
                MessageBoxIcon Icon2 = MessageBoxIcon.Exclamation;
                MessageBox.Show(Message2, Title2, Button2, Icon2);
            }
        }

        private void btn_ResetForm_Click(object sender, EventArgs e)
        {
            if (btn_ResetForm.Created)
            {
                grb_SizeBox.Enabled = true;
                grb_ToppingsBox.Enabled = true;
                grb_OrderSummary.Enabled = true;
                grb_CrustTypeBox.Enabled = true;
                grb_WhereToEat.Enabled = true;
                btn_OrderPizza.Enabled = true;

                rdo_Small.Checked = true;
                rdo_ThinCrust.Checked = true;
                rdo_TakeOut.Checked = true;

                chk_ExtraChess.Checked = false;
                chk_Mushroom.Checked = false;
                chk_Tomatoem.Checked = false;
                chk_Onion.Checked = false;
                chk_Olives.Checked = false;
                chk_GreenPepper.Checked = false;
            }
        }
    }
}