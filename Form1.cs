
/*
 * 
 *    Number to Words Converter
 * 
 */


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NumberToWordsConverter
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            
        }

        string NumberToText(long Number)
        {
            if (Number == 0)
            {
                return "";
            }
            if (Number >= 1 && Number <= 19)
            {
                string[] arr = new string[] { "",
                                              "One","Two","Three","Four","Five","Six","Seven",
                                              "Eight","Nine","Ten","Eleven","Twelve","Thirteen","Fourteen",
                                              "Fifteen","Sixteen","Seventeen","Eighteen","Nineteen"  };
                
                return arr[Number] + " ";
            }
            if (Number >= 20 && Number <= 99)
            {
                string[] arr = new string[] {
                                              "","","Twenty","Thirty","Forty","Fifty","Sixty","Seventy","Eighty"
                                              ,"Ninety" };

                return arr[Number / 10] + " " + NumberToText(Number % 10);
            }
            if (Number >= 100 && Number <= 199)
            {
                return "One Hundred " + NumberToText(Number % 100);
            }
            if (Number >= 200 && Number <= 999)
            {
                return NumberToText(Number / 100) + "Hundred " +
                    NumberToText(Number % 100);
            }
            if (Number >= 1000 && Number <= 1999)
            {
                return "One Thousand " + NumberToText(Number % 1000);
            }
            if (Number >= 2000 && Number <= 999999)
            {
                return NumberToText(Number / 1000) + "Thousand " +
                    NumberToText(Number % 1000);
            }
            if (Number >= 1000000 && Number <= 1999999)
            {
                return "One Million " + NumberToText(Number % 1000000);
            }
            if (Number >= 2000000 && Number <= 999999999)
            {
                return NumberToText(Number / 1000000) + "Million " +
                    NumberToText(Number % 1000000);
            }
            if (Number >= 1000000000 && Number <= 1999999999)
            {
                return "One Billion " + NumberToText(Number %
                    1000000000);
            }
            else
            {
                return NumberToText(Number / 1000000000) + "Billion " +
                    NumberToText(Number % 1000000000);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            if (input.Length == 0)
                lblTextValue.Text = "Zero";
            else if (input.Length > 10 || !long.TryParse(input, System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out long result))
                lblTextValue.Text = "Enter up to 10 digits (0-9).";
            else
                lblTextValue.Text = result == 0 ? "Zero" : NumberToText(result).TrimEnd();
        }
    }
}
