using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace MemoryGame
{
   //clase player
   public class Player
    {
        public string Name { get; set; }
        public int BestTime { get; set; }

        public Player (string name)
            {
            Name = name;
            BestTime = int.MaxValue;
        }
    }

    public partial class Form1 : Form
    {
        Random random = new Random();

        //Lista de iconos para el juego 

        List<string> icons = new List<string>()
        {
            "7", "7", "l", "l", ",", ",", "k", "k",
            "b", "b", "v", "v", "w", "w", "z", "z"
        };


        Label firstClicked, secondClicked;

        //player y variable
        Player player = new Player("Player");
        int timeElapsed = 0;


        public Form1()
        {
            InitializeComponent();
            AssingIconsToSquares();

            //iniciar contador del tiempo real
            gameTimer.Interval = 1000;
            gameTimer.Start();

        }
        
        //asignar iconos aleatorios
        private void AssingIconsToSquares()
        {

            Label label;
            int randomNumber;

            // recorrer todos los labels del tablero
            for (int i = tableLayoutPanel1.Controls.Count - 1; i >= 0; i--)
            {
                if (tableLayoutPanel1.Controls[i] is Label)
                    label = (Label)tableLayoutPanel1.Controls[i];
                else
                    continue;

                randomNumber = random.Next(0, icons.Count);
                label.Text = icons[randomNumber];

                //ocultar el icono
                label.ForeColor = label.BackColor;

                icons.RemoveAt(randomNumber);

            }

        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            gameTimer.Stop();

            if (firstClicked == null || secondClicked == null)
                return;

            // voltear de nuevo las cartas

            firstClicked.ForeColor = firstClicked.BackColor;
            secondClicked.ForeColor = secondClicked.BackColor;

            firstClicked = null;
            secondClicked = null;
        }

        //timer del juego
        private void gameTimer_Tick(object sender , EventArgs e)
        {
            timeElapsed++;
        }

        //click en un label
        private void label1_Click(object sender, EventArgs e)
        {

            if (firstClicked != null && secondClicked != null)
                return;

            Label clickedLabel = sender as Label;

            if (clickedLabel == null)
                return;

            if (clickedLabel.ForeColor == Color.Black)
                return;


            // primera carta

            if (firstClicked == null)
            {
                firstClicked = clickedLabel;
                firstClicked.ForeColor = Color.Black;
                return;
            }

            // segunda carta
            secondClicked = clickedLabel;
            secondClicked.ForeColor = Color.Black;

            CheckForWinner();

            // si coinciden
            if (firstClicked.Text == secondClicked.Text)
            {
                firstClicked = null;
                secondClicked = null;
            }
            else
                gameTimer.Start();
        }


        // verifica si todas las cartas fueron encontradas
        private void CheckForWinner()
        {
            Label label;
            for (int i = 0; i < tableLayoutPanel1.Controls.Count; i++)
            {
                label = tableLayoutPanel1.Controls[i] as Label;

                if (label != null && label.ForeColor == label.BackColor)
                    return;
            }
            //detiene el tiempo
            gameTimer.Stop();

            //guardar el record
            SaveScore(timeElapsed);

          
            MessageBox.Show("You matched all the icons! Congrats!");
            Close();
           
        }
        private void  SaveScore(int seconds)
        {
            string path = "score.txt";

            try
            {
                if (seconds < player.BestTime)
                {
                    player.BestTime = seconds;

                    File.WriteAllText(path, $"Best time: {player.BestTime} seconds");
                }
            }

            catch(Exception ex)
            {
                MessageBox.Show("Error al guardar récord: " + ex.Message);
            }
        }
        

    }
}    
      
