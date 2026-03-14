using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WordGuessApplication
{
    public partial class frmGuessGame : Form
    {
        public frmGuessGame()
        {
            InitializeComponent();
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            String word = "computer";
            String guess = txtGuess.Text;

            StringBuilder hidden = new StringBuilder("c??????r");

            if (guess == word)
            {
                lblWord.Text = word;
                MessageBox.Show("Correct guess");
            }
            else
            {
                Wrong.Items.Add(guess);
                MessageBox.Show("Wrong guess");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblWord.Text = "c??????r";
        }
    }
}
